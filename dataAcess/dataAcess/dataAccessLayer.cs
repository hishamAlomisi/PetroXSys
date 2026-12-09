using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using dataAcess.Properties;

namespace dataAcess
{
	public class dataAccessLayer
	{
		public static SqlConnection con;

		public static SqlConnection CreateConnection() => CreateConnection(con);

		internal static SqlConnection CreateConnection(SqlConnection template)
		{
			if (template == null || string.IsNullOrWhiteSpace(template.ConnectionString))
			{
				throw new InvalidOperationException("لم يتم الاتصال بقاعدة البيانات.");
			}

			// SqlClient hides the SQL password in ConnectionString after opening. Cloning keeps the original authentication settings.
			return (SqlConnection)((ICloneable)template).Clone();
		}

		public static async Task<bool> databaseConnection(string server = "", string database = "", string databaseAuth = "")
		{
			try
			{
				if (server == "")
				{
					server = Settings.Default.server;
				}
				if (database == "")
				{
					database = Settings.Default.database;
				}
				if (databaseAuth == "")
				{
					databaseAuth = Settings.Default.databaseAuth;
				}
				con = new SqlConnection("Data Source=" + server.Trim() + ";Initial Catalog=" + database.Trim() + ";Integrated Security=" + databaseAuth.Trim() + (databaseAuth.Trim().EndsWith(";") ? "" : ";"));
				if (await openConnection())
				{
					await BranchDatabase.RefreshInstallationAsync(con, System.Threading.CancellationToken.None);
					await closeConnection();
					return true;
				}
			}
			catch
			{
			}
			return false;
		}

		public static bool checkServerConnection(string server = "", string databaseAuth = "")
		{
			try
			{
				if (server == "")
				{
					server = Settings.Default.server;
				}
				if (databaseAuth == "")
				{
					databaseAuth = Settings.Default.databaseAuth;
				}
				SqlConnection sqlConnection = new SqlConnection("Data Source=" + server.Trim() + ";Initial Catalog=master;Integrated Security=" + databaseAuth.Trim() + (databaseAuth.Trim().EndsWith(";") ? "" : ";"));
				sqlConnection.Open();
				if (sqlConnection.State == ConnectionState.Open)
				{
					msg.infMsg("تمت عملية الاتصال بالسيرفر بنجاح");
					sqlConnection.Close();
					return true;
				}
				msg.errorMsg("خطأ في الاتصال بالسيرفر");
				return false;
			}
			catch (Exception ex)
			{
				msg.errorMsg("خطأ في الاتصال بالسيرفر\n" + ex.Message);
			}
			return false;
		}

		public static Task<bool> openConnection()
		{
			if (con.State != ConnectionState.Open)
			{
				BranchDatabase.Open(con);
			}
			return Task.FromResult(con.State == ConnectionState.Open);
		}

		public static Task<bool> closeConnection()
		{
			if (con.State == ConnectionState.Open)
			{
				con.Close();
			}
			return Task.FromResult(con.State != ConnectionState.Open);
		}
	}
}
