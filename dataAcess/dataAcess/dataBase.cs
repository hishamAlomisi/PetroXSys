using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using dataAcess.Properties;
using dataAcess.classes;

namespace dataAcess
{
	public class dataBase
	{
		public static Dictionary<string, string> tables = new Dictionary<string, string>();

		public static Dictionary<string, string> views = new Dictionary<string, string>();

		private static string fileName;

		private static string result;

		private static void addAnotherAccounts()
		{
			if (!tables.Keys.Contains("tblUserGroup"))
			{
				tables.Add("tblUserGroup", "CREATE TABLE tblUserGroup(\r\n\t[id] [bigint] PRIMARY KEY IDENTITY(1,1) NOT FOR REPLICATION NOT NULL,\r\n    [userGroupName] [varchar](50) NULL,\r\n\t[note] [varchar](255) NULL,\r\n\t[userID] [bigint] NULL,\r\n\t[enterTime] [varchar](50) NULL) ON [PRIMARY];\r\ninsert into tblUserGroup(userGroupName,note,enterTime) values('مدراء النظام','','" + BusinessDate.SqlTimestamp(DateTime.Now) + "');");
			}
			// Existing schemas still use this table for nullable legacy foreign keys.
			if (!tables.Keys.Contains("tblBranches"))
			{
				tables.Add("tblBranches", "\r\n    CREATE TABLE tblBranches\r\n\t([id] [bigint] PRIMARY KEY IDENTITY(1,1) NOT FOR REPLICATION NOT NULL,\r\n\t[branchName] [varchar](1500) NULL,\r\n    [note] [varchar](255) NULL,\r\n\t[userID] [bigint] NULL,\r\n\t[enterTime] [varchar](50) NULL\r\n\t) ON [PRIMARY];");
			}
			if (!tables.Keys.Contains("tblUsers"))
			{
				tables.Add("tblUsers", "CREATE TABLE tblUsers\r\n\t([id][bigint] PRIMARY KEY IDENTITY(1, 1) NOT FOR REPLICATION NOT NULL,\r\n\t[userName][varchar](150) NULL,\r\n\t[userGroupID][bigint] NULL,\r\n\t[userState][varchar](5) NULL,\r\n\t[note][varchar](255) NULL,\r\n\t[userPassword][varchar](50) NULL,\r\n\t[branchID][bigint] NULL,\r\n\t[userID][bigint] NULL,\r\n\t[enterTime][varchar](50) NULL,\r\n\tconstraint user_branch2 FOREIGN KEY(branchID) references tblBranches(id),\r\n\tconstraint user_UserGroup2 FOREIGN KEY([userGroupID]) references tblUserGroup(id)\r\n\t) ON[PRIMARY];\r\ninsert into tblUsers(userName,userGroupID,userState,note,userPassword,enterTime,userID) values('مدير النظام',1,1,'','0','" + BusinessDate.SqlTimestamp(DateTime.Now) + "',1);\r\nupdate tblUserGroup set userID=1 where id=1;");
			}
			if (!tables.Keys.Contains("tblAccounts"))
			{
				tables.Add("tblAccounts", "CREATE TABLE tblAccounts\r\n\t([id][bigint] PRIMARY KEY IDENTITY(1, 1) NOT FOR REPLICATION NOT NULL,\r\n\t[fatherNumber][varchar](150) NULL,\r\n\t[accountName][varchar](max) NULL,\r\n\t[accountNumber][varchar](150) NULL,\r\n\t[tradingName][varchar](max) NULL,\r\n\t[accountType][varchar](150) NULL,\r\n    [AccountReference][varchar](150) NULL,\r\n    [phone][varchar](150) NULL,\r\n\t[branchID][bigint] NULL,\r\n    [note][varchar](max) NULL,\r\n\t[userID][bigint] NULL,\r\n\t[enterTime][varchar](50) NULL,\r\n    [isSystem][bigint] NULL,\r\n\tconstraint tblAccounts_branch FOREIGN KEY(branchID) references tblBranches(id),\r\n\tconstraint user_tblAccounts FOREIGN KEY([userID]) references tblUsers(id) \r\n\t) ON[PRIMARY];\r\ninsert into tblAccounts values('0','شجرة الحسابات','0','','رئيسي','الميزانية العمومية','',NULL,'',1,'" + BusinessDate.SqlTimestamp(DateTime.Now) + "',1);\r\n\r\n\r\n");
			}
		}

		public static async Task specialNewDatabase()
		{
			try
			{
				using var dialog = new SaveFileDialog { Filter = " | *.mdf", DefaultExt = "mdf", RestoreDirectory = true };
				if (dialog.ShowDialog() != DialogResult.OK || string.IsNullOrWhiteSpace(Path.GetFileNameWithoutExtension(dialog.FileName)))
					return;

				string backupPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "New_Db.bak");
				string database = await CreateDatabaseFromBackupAsync(dialog.FileName, backupPath);
				if (MessageBox.Show("تم انشاء قاعدة بيانات جديدة \n هل ترغب بالاتصال بقاعدة البيانات الجديدة وتعيينها افتراضية؟", "انشاء قاعدة بيانات جديدة", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes)
				{
					Settings.Default.database = database;
					Settings.Default.Save();
					registeryClass.setRegistingValue("database", database);
					await inital();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private static async Task<string> CreateDatabaseFromBackupAsync(string dataPath, string backupPath)
		{
			// Setup can run before the application has a connection or a usable default database.
			string connectionString = dataAccessLayer.SetupConnectionString("master");
			if (connectionString == null) throw new InvalidOperationException("تحقق من إعدادات الخادم.");
			string database = Path.GetFileNameWithoutExtension(dataPath);
			string logPath = Path.Combine(Path.GetDirectoryName(dataPath), database + "_log.ldf");
			using var connection = new SqlConnection(connectionString);
			await connection.OpenAsync();

			string dataName = null, logName = null;
			using (var files = new SqlCommand("RESTORE FILELISTONLY FROM DISK = @backup", connection))
			{
				files.Parameters.Add("@backup", SqlDbType.NVarChar).Value = backupPath;
				using var reader = await files.ExecuteReaderAsync();
				while (await reader.ReadAsync())
				{
					string type = reader["Type"].ToString();
					if (type == "D") dataName = reader["LogicalName"].ToString();
					if (type == "L") logName = reader["LogicalName"].ToString();
				}
			}
			if (dataName == null || logName == null)
				throw new InvalidOperationException("تعذر تحديد ملفات البيانات والسجل في النسخة الاحتياطية.");

			using var restore = new SqlCommand(@"
				IF DB_ID(@database) IS NOT NULL
					RAISERROR(N'توجد قاعدة بيانات بهذا الاسم بالفعل. اختر اسماً آخر.', 16, 1);
				ELSE
					RESTORE DATABASE @database FROM DISK = @backup WITH FILE = 1,
						MOVE @dataName TO @dataPath, MOVE @logName TO @logPath;", connection);
			restore.Parameters.Add("@database", SqlDbType.NVarChar).Value = database;
			restore.Parameters.Add("@backup", SqlDbType.NVarChar).Value = backupPath;
			restore.Parameters.Add("@dataName", SqlDbType.NVarChar).Value = dataName;
			restore.Parameters.Add("@logName", SqlDbType.NVarChar).Value = logName;
			restore.Parameters.Add("@dataPath", SqlDbType.NVarChar).Value = Path.ChangeExtension(dataPath, ".mdf");
			restore.Parameters.Add("@logPath", SqlDbType.NVarChar).Value = logPath;
			await restore.ExecuteNonQueryAsync();
			return database;
		}

		public static async Task<bool> specialAutoNewDatabase()
		{
			try
			{
				string text = Settings.Default.ourKey.Replace("HGS", "") + DateTime.Now.Minute + "_" + DateTime.Now.Date.Year.ToString();
				string text2;
				if (Directory.Exists("E:\\"))
				{
					if (!Directory.Exists("E:\\Databases"))
					{
						Directory.CreateDirectory("E:\\Databases");
					}
					text2 = "E:\\Databases\\" + text;
				}
				else if (Directory.Exists("D:\\"))
				{
					if (!Directory.Exists("D:\\Databases"))
					{
						Directory.CreateDirectory("E:\\Databases");
					}
					text2 = "D:\\Databases\\" + text;
				}
				else
				{
					if (!Directory.Exists(Directory.GetCurrentDirectory().ToString() + "\\Databases"))
					{
						Directory.CreateDirectory(Directory.GetCurrentDirectory().ToString() + "\\Databases");
						if (!Directory.Exists(Directory.GetCurrentDirectory().ToString() + "\\نسخ احتياطية"))
						{
							Directory.CreateDirectory(Directory.GetCurrentDirectory().ToString() + "\\نسخ احتياطية");
						}
					}
					text2 = Directory.GetCurrentDirectory().ToString() + "\\Databases\\" + text;
				}
				string text3 = Directory.GetCurrentDirectory() + "\\New_Db.bak";
				string text4 = text2;
				using var restoreConnection = dataAccessLayer.CreateConnection();
				await BranchDatabase.OpenAsync(restoreConnection, System.Threading.CancellationToken.None);
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text4);
				DataTable dataTable = await Task.Run(() => events.getMybackUpPath(text3));
				using var restore = new SqlCommand(string.Concat("use master;CREATE DATABASE [", fileNameWithoutExtension, "] ON  PRIMARY   (NAME = N'", fileNameWithoutExtension, "', FILENAME = N'", text4, ".mdf' , SIZE = 3072KB , FILEGROWTH = 1024KB )  LOG ON (NAME = N'", fileNameWithoutExtension, "_log', FILENAME = N'", text4, "_log.ldf', SIZE = 1024KB, FILEGROWTH = 10 %) ; RESTORE DATABASE ", fileNameWithoutExtension, " FROM  DISK = N'", text3, "' WITH  FILE = 1,  MOVE N'" + ((dataTable.Rows.Count > 0) ? dataTable.Rows[0][0].ToString() : "FOREX_DATA_Data") + "' TO N'", text4, ".mdf',  MOVE N'" + ((dataTable.Rows.Count > 1) ? dataTable.Rows[1][0].ToString() : "FOREX_DATA_Log") + "' TO N'", text4, "_log.ldf',  NOUNLOAD,  REPLACE,  STATS = 10;"), restoreConnection);
				int num = await restore.ExecuteNonQueryAsync();
				string text5 = num.ToString();
				if (text5.Contains("percent processed") || text5 == "-1")
				{
					msg.infMsg("تمت العملية بنجاح", "انشاء قاعدة بيانات");
					Settings.Default.database = text;
					registeryClass.setRegistingValue("database", text);
					registeryClass.setRegistingValue("readyx", "true");
					Settings.Default.readyx = "true";
					Settings.Default.Save();
					await inital();
					return true;
				}
				else
				{
					MessageBox.Show(text5, "انشاء قاعدة بيانات جديدة", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			return false;
		}

		private static async Task inital()
		{
			await initailAllData();
			await Task.Run(() => createAllTables());
			Application.Restart();
		}

		public static async Task<bool> initailAllData()
		{
			bool flag;
			try
			{
				if (!(await dataAccessLayer.databaseConnection()))
				{
					msg.errorMsg("لم يتم الاتصال بقاعدة البيانات بشكل صحيح");
					flag = false;
				}
				else
				{
					await Task.Run(initialClass.initalData);
					flag = true;
				}
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				msg.errorMsg(ex2.Message);
				flag = false;
			}
			return flag;
		}

		public static string createAllTables(string databaseName = "", bool showMassages = false)
		{
			int num = 0;
			StringBuilder stringBuilder = new StringBuilder();
			addAnotherAccounts();
			if (databaseName == "")
			{
				databaseName = Settings.Default.database;
			}
			if (!checkTables())
			{
				return "";
			}
			string text = "";
			stringBuilder.Append("use " + databaseName + ";");
			foreach (KeyValuePair<string, string> table in tables)
			{
				stringBuilder.Append("if not exists (select * from sys.tables where name='" + table.Key + "') begin " + table.Value + " end ;");
				num++;
			}
			foreach (KeyValuePair<string, string> view in views)
			{
				stringBuilder.Append("if not exists (select * from sys.views where name='" + view.Key + "') begin exec(N'" + view.Value.Replace("'", "''") + "'); end ;");
				num++;
			}
			if (num > 0)
			{
				text = Requests.setDataWithTransaction(stringBuilder.ToString());
			}
			if (text.Trim().ToLower() == "ok")
			{
				if (showMassages)
				{
					msg.infMsg("تم انشاء جداول البيانات بنجاح");
				}
				return "ok";
			}
			if (showMassages)
			{
				msg.errorMsg("لم يتم انشاء جداول البيانات\n" + text);
			}
			return text;
		}

		private bool createDataBase(string databaseName, string databasePath)
		{
			try
			{
				string text = Requests.SetData("use master; CREATE DATABASE [" + databaseName + "]  ON  PRIMARY  (NAME = N'" + databaseName + "', FILENAME = N'" + databasePath + ".mdf' , SIZE = 3072KB , FILEGROWTH = 1024KB )  LOG ON (NAME = N'" + databaseName + "_log', FILENAME = N'" + databasePath + "_log.ldf', SIZE = 1024KB, FILEGROWTH = 10 %) COLLATE arabic_ci_as;");
				if (text.Length <= 3)
				{
					string text2 = createAllTables(databaseName);
					if (text2 == "ok")
					{
						msg.infMsg("تم انشاء قاعدة البيانات بنجاح");
						return true;
					}
					msg.errorMsg("لم يتم انشاء قاعدة البيانات\n" + text2);
					return false;
				}
				if (text.Contains("already exists"))
				{
					if (createAllTables(databaseName) == "ok")
					{
						msg.infMsg("تم انشاء قاعدة البيانات بنجاح");
						return true;
					}
					msg.errorMsg("لقد تم انشاء قاعدة بيانات بهذا الاسم مسبقا\u064b\nلايمكنك تكرار نفس الاسم");
					return false;
				}
				msg.errorMsg(text);
				return false;
			}
			catch (Exception ex)
			{
				msg.errorMsg(ex.Message);
				return false;
			}
		}

		private static bool checkTables()
		{
			if (tables.Count <= 0)
			{
				msg.errorMsg("لايوجد لديك بيانات في قائمة الجداول حتى تتمكن من انشاء قاعدة بيانات جديدة");
				return false;
			}
			return true;
		}

		public static bool createNewDataBase()
		{
			try
			{
				if (!msg.questionMsg("هل ترغب في انشاء قاعدة بيانات جديدة?"))
				{
					return false;
				}
				if (!checkTables())
				{
					return false;
				}
				SaveFileDialog saveFileDialog = new SaveFileDialog();
				saveFileDialog.Filter = "|*.mdf";
				saveFileDialog.Title = "انشاء قاعدة بيانات جديدة";
				if (!Directory.Exists(Directory.GetCurrentDirectory().ToString() + "\\Databases"))
				{
					Directory.CreateDirectory(Directory.GetCurrentDirectory().ToString() + "\\Databases");
					if (!Directory.Exists(Directory.GetCurrentDirectory().ToString() + "\\نسخ احتياطية"))
					{
						Directory.CreateDirectory(Directory.GetCurrentDirectory().ToString() + "\\نسخ احتياطية");
					}
				}
				if (Directory.Exists(Directory.GetCurrentDirectory().ToString() + "\\Databases"))
				{
					saveFileDialog.InitialDirectory = Directory.GetCurrentDirectory().ToString() + "\\Databases";
				}
				else
				{
					saveFileDialog.InitialDirectory = (Directory.Exists("D:\\") ? "D:\\" : (Directory.Exists("E:\\") ? "E:\\" : null));
				}
				if (saveFileDialog.ShowDialog() == DialogResult.OK && !Path.GetFileNameWithoutExtension(saveFileDialog.FileName).Equals(""))
				{
					string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(saveFileDialog.FileName);
					string text = saveFileDialog.FileName;
					string text2 = Path.GetPathRoot(Environment.SystemDirectory).ToString().ToLower();
					if (text.ToLower().StartsWith(text2))
					{
						msg.errorMsg("لايمكنك انشاء قاعدة بيانات في قرص " + text2);
						return false;
					}
					string text3 = text;
					text = text3.Remove(text3.IndexOf("."));
					if (new dataBase().createDataBase(fileNameWithoutExtension, text) && msg.questionMsg("هل ترغب بالاتصال بقاعدة البيانات الجديدة وجعلها افتراضية؟"))
					{
						registeryClass.setRegistingValue("database", fileNameWithoutExtension);
						Settings.Default.database = fileNameWithoutExtension;
						Settings.Default.Save();
						Application.Restart();
						return true;
					}
				}
			}
			catch (Exception ex)
			{
				msg.errorMsg(ex.Message);
			}
			return false;
		}

		public static bool autoCreateDataBase()
		{
			try
			{
				if (!checkTables())
				{
					return false;
				}
				string text = Settings.Default.ourKey.Replace("HGS", "") + DateTime.Now.Minute + "_" + DateTime.Now.Date.Year.ToString();
				string databasePath;
				if (Directory.Exists("E:\\"))
				{
					if (!Directory.Exists("E:\\Databases"))
					{
						Directory.CreateDirectory("E:\\Databases");
					}
					databasePath = "E:\\Databases\\" + text;
				}
				else if (Directory.Exists("D:\\"))
				{
					if (!Directory.Exists("D:\\Databases"))
					{
						Directory.CreateDirectory("E:\\Databases");
					}
					databasePath = "D:\\Databases\\" + text;
				}
				else
				{
					if (!Directory.Exists(Directory.GetCurrentDirectory().ToString() + "\\Databases"))
					{
						Directory.CreateDirectory(Directory.GetCurrentDirectory().ToString() + "\\Databases");
						if (!Directory.Exists(Directory.GetCurrentDirectory().ToString() + "\\نسخ احتياطية"))
						{
							Directory.CreateDirectory(Directory.GetCurrentDirectory().ToString() + "\\نسخ احتياطية");
						}
					}
					databasePath = Directory.GetCurrentDirectory().ToString() + "\\Databases\\" + text;
				}
				dataBase dataBase2 = new dataBase();
				dataAccessLayer.con = new SqlConnection("Data Source=" + Settings.Default.server + ";Initial Catalog=master;Integrated Security=" + Settings.Default.databaseAuth.Trim() + (Settings.Default.databaseAuth.Trim().EndsWith(";") ? "" : ";"));
				if (dataBase2.createDataBase(text, databasePath))
				{
					registeryClass.setRegistingValue("database", text);
					registeryClass.setRegistingValue("readyx", "true");
					Settings.Default.readyx = "true";
					Settings.Default.Save();
					Application.Restart();
					return true;
				}
			}
			catch (Exception ex)
			{
				msg.errorMsg(ex.Message);
			}
			return false;
		}

		public static bool restorDataBase()
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = "|*.bak";
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				try
				{
					fileName = openFileDialog.SafeFileName;
					fileName = fileName.Trim();
					fileName = fileName.Trim('-');
					fileName = fileName.Substring(0, fileName.IndexOf('.'));
					DataTable dataTable = new DataTable();
					dataTable = events.getMybackUpPath(openFileDialog.FileName);
					result = Requests.SetData("use master; CREATE DATABASE " + fileName + " ON  PRIMARY   (NAME = N'" + fileName + "', FILENAME = N'" + Directory.GetCurrentDirectory() + "\\" + fileName + ".mdf' , SIZE = 3072KB , FILEGROWTH = 1024KB )  LOG ON (NAME = N'" + fileName + "_log', FILENAME = N'" + Directory.GetCurrentDirectory() + "\\" + fileName + "_log.ldf', SIZE = 1024KB, FILEGROWTH = 10 %) ; RESTORE DATABASE " + fileName + " FROM  DISK = N'" + openFileDialog.FileName + "' WITH  FILE = 1,  MOVE N'" + dataTable.Rows[0][0].ToString() + "' TO N'" + Directory.GetCurrentDirectory() + "\\" + fileName + ".mdf',  MOVE N'" + dataTable.Rows[1][0].ToString() + "' TO N'" + Directory.GetCurrentDirectory() + "\\" + fileName + "_log.ldf',  NOUNLOAD,  REPLACE,  STATS = 10;");
					if (result.Contains("success") || result.Length <= 3)
					{
						registeryClass.setRegistingValue("database", fileName);
						Settings.Default.database = fileName;
						Settings.Default.Save();
						msg.infMsg(" تمت العملية بنجاح", "استعادة نسخة احتياطية لقاعدة البيانات");
						Application.Restart();
						return true;
					}
					msg.errorMsg(result);
				}
				catch (Exception ex)
				{
					msg.errorMsg(ex.Message);
				}
				return false;
			}
			return false;
		}

		public static bool createBackUp()
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			string text = Settings.Default.database + "_" + DateTime.Now.ToShortDateString().Replace('/', '_') + "_" + DateTime.Now.ToString("t").Replace(':', '_');
			FileDialog fileDialog = saveFileDialog;
			string text2 = text;
			fileDialog.FileName = text2.Remove(text2.Length - 2);
			if (saveFileDialog.ShowDialog() == DialogResult.OK)
			{
				try
				{
					Requests.SetData("use master; backup database " + Settings.Default.database + " to Disk='" + saveFileDialog.FileName + ".bak';");
					msg.infMsg(" تمت العملية بنجاح", "نسخ احتياطي لقاعدة البيانات");
					return true;
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message);
				}
				return false;
			}
			return false;
		}
	}
}
