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

		internal static string SetupConnectionString(string catalog)
		{
			var settings = Settings.Default;
			if (string.IsNullOrWhiteSpace(settings.server) || string.IsNullOrWhiteSpace(catalog)) return null;
			var builder = new SqlConnectionStringBuilder {
				DataSource = settings.server.Trim(), InitialCatalog = catalog.Trim(),
				ApplicationName = "PetroX Database Setup", ConnectTimeout = 8,
				IntegratedSecurity = !(settings.databaseAuth ?? "").TrimStart().StartsWith("false", StringComparison.OrdinalIgnoreCase)
			};
			if (!builder.IntegratedSecurity)
			{
				builder.UserID = settings.databaseUser;
				builder.Password = settings.password;
			}
			return builder.ConnectionString;
		}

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
				var connection = new SqlConnection("Data Source=" + server.Trim() + ";Initial Catalog=" + database.Trim() + ";Integrated Security=" + databaseAuth.Trim() + (databaseAuth.Trim().EndsWith(";") ? "" : ";"));
				con = connection;
				try
				{
					await BranchDatabase.OpenAsync(connection, System.Threading.CancellationToken.None).ConfigureAwait(false);
					await BranchDatabase.RefreshInstallationAsync(connection, System.Threading.CancellationToken.None).ConfigureAwait(false);
					return true;
				}
				finally { connection.Close(); }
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
