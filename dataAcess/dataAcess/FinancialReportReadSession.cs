using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

namespace dataAcess
{
	public sealed class FinancialReportReadSession
	{
		private readonly SqlConnection connection;

		private readonly int commandTimeoutSeconds;

		private readonly TrialBalanceLoadDiagnostics diagnostics;

		public CancellationToken CancellationToken { get; private set; }

		public int CommandCount { get; private set; }

		internal FinancialReportReadSession(SqlConnection connection, CancellationToken token, int timeout, TrialBalanceLoadDiagnostics diagnostics)
		{
			this.connection = connection;
			CancellationToken = token;
			commandTimeoutSeconds = timeout;
			this.diagnostics = diagnostics;
		}

		public DataTable GetTable(string query)
		{
			DataTable table = new DataTable();
			try
			{
				Fill(query, (SqlDataAdapter adapter) => adapter.Fill(table));
				return table;
			}
			catch
			{
				table.Dispose();
				throw;
			}
		}

		public DataSet GetDataSet(string query)
		{
			DataSet tables = new DataSet();
			try
			{
				Fill(query, (SqlDataAdapter adapter) => adapter.Fill(tables));
				return tables;
			}
			catch
			{
				tables.Dispose();
				throw;
			}
		}

		private void Fill(string query, Func<SqlDataAdapter, int> fill)
		{
			if (query == null)
			{
				throw new ArgumentNullException("query");
			}
			CancellationToken.ThrowIfCancellationRequested();
			CommandCount++;
			using (SHA256 sHA = SHA256.Create())
			{
				diagnostics.Record("commandHash=" + BitConverter.ToString(sHA.ComputeHash(Encoding.UTF8.GetBytes(query))).Replace("-", ""));
			}
			diagnostics.SetStage("Executing");
			SqlCommand command = BranchDatabase.ReadCommand(query, connection, filterReferenceSources: false);
			try
			{
				using (SqlDataAdapter arg = new SqlDataAdapter(command))
				{
					using (CancellationToken.Register(delegate
					{
						try
						{
							command.Cancel();
						}
						catch (InvalidOperationException)
						{
						}
						catch (SqlException)
						{
						}
					}))
					{
						command.CommandTimeout = commandTimeoutSeconds;
						int num = fill(arg);
						CancellationToken.ThrowIfCancellationRequested();
						diagnostics.Record("loadedRows=" + num.ToString(CultureInfo.InvariantCulture));
					}
				}
			}
			finally
			{
				if (command != null)
				{
					((IDisposable)command).Dispose();
				}
			}
		}
	}
}
