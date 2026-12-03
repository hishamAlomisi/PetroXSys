using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace dataAcess
{
	internal sealed class TrialBalanceLoadDiagnostics
	{
		internal static string LogDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PetroX", "Diagnostics");

		private static readonly object FileLock = new object();

		private readonly object sync = new object();

		private readonly List<string> events = new List<string>();

		private readonly Stopwatch clock = Stopwatch.StartNew();

		private readonly string server;

		private readonly string database;

		private readonly string queryHash;

		private readonly string logPrefix;

		private readonly int processId = Process.GetCurrentProcess().Id;

		private string stage = "Queued";

		private bool saved;

		private bool slow;

		private int sessionId;

		private int blocker;

		internal string ReferenceId { get; private set; }

		internal string Operation { get; private set; }

		internal string Stage
		{
			get
			{
				lock (sync)
				{
					return stage;
				}
			}
		}

		internal int SessionId
		{
			get
			{
				return Volatile.Read(ref sessionId);
			}
			set
			{
				Volatile.Write(ref sessionId, value);
			}
		}

		internal int LastBlockingSessionId => Volatile.Read(ref blocker);

		internal TrialBalanceLoadDiagnostics(string query, string serverName, string databaseName)
			: this(query, serverName, databaseName, null)
		{
		}

		internal TrialBalanceLoadDiagnostics(string query, string serverName, string databaseName, string operation)
		{
			ReferenceId = DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfff", CultureInfo.InvariantCulture) + "-" + Guid.NewGuid().ToString("N").Substring(0, 8);
			server = Safe(serverName);
			database = Safe(databaseName);
			Operation = operation ?? ((query.IndexOf("tblEntriesDetails", StringComparison.OrdinalIgnoreCase) >= 0) ? "ميزان المراجعة" : ((query.IndexOf("tblbranches2", StringComparison.OrdinalIgnoreCase) >= 0) ? "الفروع" : "الحسابات"));
			logPrefix = ((operation == null) ? "trial-balance-" : "financial-reports-");
			using (SHA256 sHA = SHA256.Create())
			{
				queryHash = BitConverter.ToString(sHA.ComputeHash(Encoding.UTF8.GetBytes(query))).Replace("-", "");
			}
			Record("started");
			if (operation != null)
			{
				Record("operation=" + operation);
			}
		}

		internal void SetStage(string value)
		{
			lock (sync)
			{
				stage = value;
			}
			Record("stage=" + value);
		}

		internal void Record(string value)
		{
			lock (sync)
			{
				events.Add(clock.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture) + "ms\t" + Safe(value));
			}
		}

		private static string Safe(string value)
		{
			return (value ?? "").Replace("\r", " ").Replace("\n", " ").Replace("\t", " ");
		}

		internal async Task MonitorAsync(SqlConnection template, IProgress<TrialBalanceLoadProgress> progress, CancellationToken token)
		{
			try
			{
				await Task.Delay(2000, token).ConfigureAwait(continueOnCapturedContext: false);
				while (!token.IsCancellationRequested)
				{
					lock (sync)
					{
						slow = true;
					}
					string current = Stage;
					Record("slow;stage=" + current);
					if (progress != null)
					{
						try
						{
							string text = ((current == "Connecting") ? "جار\u064d الاتصال بقاعدة البيانات" : ((LastBlockingSessionId > 0) ? "ينتظر الاستعلام انتهاء عملية أخرى في قاعدة البيانات" : ("جار\u064d تحميل " + Operation)));
							progress.Report(new TrialBalanceLoadProgress(current, text, (int)clock.Elapsed.TotalSeconds));
						}
						catch (Exception)
						{
							Record("progress-unavailable");
						}
					}
					if (SessionId > 0)
					{
						await CaptureWaitAsync(template, token).ConfigureAwait(continueOnCapturedContext: false);
					}
					await Task.Delay(5000, token).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			catch (OperationCanceledException)
			{
			}
			catch (Exception)
			{
				Record("monitor-unavailable");
			}
		}

		private async Task CaptureWaitAsync(SqlConnection template, CancellationToken outerToken)
		{
			using (CancellationTokenSource budget = CancellationTokenSource.CreateLinkedTokenSource(outerToken))
			{
				using (SqlConnection connection = (SqlConnection)((ICloneable)template).Clone())
				{
					using (SqlCommand command = connection.CreateCommand())
					{
						budget.CancelAfter(2000);
						command.CommandTimeout = 2;
						command.CommandText = "SELECT r.session_id,r.wait_type,r.blocking_session_id,\nr.total_elapsed_time,r.cpu_time,r.logical_reads,s.host_process_id,\nb.host_process_id AS blocker_process_id,b.program_name AS blocker_program\nFROM sys.dm_exec_requests r\nLEFT JOIN sys.dm_exec_sessions s ON s.session_id=r.session_id\nLEFT JOIN sys.dm_exec_sessions b ON b.session_id=r.blocking_session_id\nWHERE r.session_id=@session;";
						command.Parameters.AddWithValue("@session", SessionId);
						try
						{
							await connection.OpenAsync(budget.Token).ConfigureAwait(continueOnCapturedContext: false);
							using (SqlDataReader reader = await command.ExecuteReaderAsync(budget.Token).ConfigureAwait(continueOnCapturedContext: false))
							{
								if (await reader.ReadAsync(budget.Token).ConfigureAwait(continueOnCapturedContext: false))
								{
									int blocking = Convert.ToInt32(reader[2], CultureInfo.InvariantCulture);
									Volatile.Write(ref blocker, blocking);
									Record("readerSpid=" + reader[0]?.ToString() + ";wait=" + reader[1]?.ToString() + ";blockerSpid=" + blocking + ";serverElapsedMs=" + reader[3]?.ToString() + ";cpuMs=" + reader[4]?.ToString() + ";reads=" + reader[5]?.ToString() + ";readerPid=" + reader[6]?.ToString() + ";blockerPid=" + reader[7]?.ToString() + ";blockerProgram=" + reader[8]);
								}
							}
						}
						catch (OperationCanceledException)
						{
						}
						catch (SqlException ex2)
						{
							SqlException error = ex2;
							Record("wait-capture-unavailable;sqlNumber=" + error.Number);
						}
						catch (Exception)
						{
							Record("wait-capture-unavailable");
						}
					}
				}
			}
		}

		internal bool Save(bool force)
		{
			lock (sync)
			{
				if (saved)
				{
					return true;
				}
				if (!force && !slow)
				{
					return false;
				}
				try
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("trace=").Append(ReferenceId).Append("\tprocessId=")
						.Append(processId)
						.Append("\tserver=")
						.Append(server)
						.Append("\tdatabase=")
						.Append(database)
						.Append("\tqueryHash=")
						.Append(queryHash)
						.Append("\treaderSpid=")
						.Append(SessionId)
						.AppendLine();
					foreach (string @event in events)
					{
						stringBuilder.Append(ReferenceId).Append('\t').AppendLine(@event);
					}
					lock (FileLock)
					{
						Directory.CreateDirectory(LogDirectory);
						File.AppendAllText(Path.Combine(LogDirectory, logPrefix + DateTime.UtcNow.ToString("yyyyMMdd", CultureInfo.InvariantCulture) + ".log"), stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
					}
					saved = true;
					return true;
				}
				catch (Exception)
				{
					return false;
				}
			}
		}
	}
}
