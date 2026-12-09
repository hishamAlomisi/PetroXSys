using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

namespace dataAcess
{
	public static class FinancialReportDataLoader
	{
		private sealed class ProgressBridge : IProgress<TrialBalanceLoadProgress>
		{
			private readonly IProgress<FinancialReportLoadProgress> target;

			internal ProgressBridge(IProgress<FinancialReportLoadProgress> value)
			{
				target = value;
			}

			public void Report(TrialBalanceLoadProgress value)
			{
				target.Report(new FinancialReportLoadProgress(value));
			}
		}

		public static Task<T> RunAsync<T>(string reportName, Func<FinancialReportReadSession, T> build, CancellationToken cancellationToken, IProgress<FinancialReportLoadProgress> progress = null, int commandTimeoutSeconds = 90)
		{
			if (build == null)
			{
				throw new ArgumentNullException("build");
			}
			if (string.IsNullOrWhiteSpace(reportName))
			{
				throw new ArgumentException("اسم التقرير مطلوب.", "reportName");
			}
			if (dataAccessLayer.con == null)
			{
				throw new InvalidOperationException("لم يتم الاتصال بقاعدة البيانات.");
			}
			if (commandTimeoutSeconds <= 0)
			{
				throw new ArgumentOutOfRangeException("commandTimeoutSeconds");
			}
			SqlConnection connection = (SqlConnection)((ICloneable)dataAccessLayer.con).Clone();
			SqlConnection template = (SqlConnection)((ICloneable)connection).Clone();
			CultureInfo culture = CultureInfo.CurrentCulture;
			CultureInfo uiCulture = CultureInfo.CurrentUICulture;
			TrialBalanceLoadDiagnostics diagnostics = new TrialBalanceLoadDiagnostics(reportName, connection.DataSource, connection.Database, reportName);
			return Task.Run(async delegate
			{
				using (connection)
				{
					using (template)
					{
						using (CancellationTokenSource monitoring = new CancellationTokenSource())
						{
							Task monitor = diagnostics.MonitorAsync(template, (progress == null) ? null : new ProgressBridge(progress), monitoring.Token);
							object completed = null;
							T result2;
							try
							{
								cancellationToken.ThrowIfCancellationRequested();
								diagnostics.SetStage("Connecting");
								await BranchDatabase.OpenAsync(connection, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
								cancellationToken.ThrowIfCancellationRequested();
								try
								{
									using (SqlCommand identity = new SqlCommand("SELECT @@SPID", connection))
									{
										identity.CommandTimeout = 2;
										TrialBalanceLoadDiagnostics trialBalanceLoadDiagnostics = diagnostics;
										trialBalanceLoadDiagnostics.SessionId = Convert.ToInt32(await identity.ExecuteScalarAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false));
									}
								}
								catch (SqlException)
								{
									diagnostics.Record("session-identity-unavailable");
								}
								CultureInfo previousCulture = Thread.CurrentThread.CurrentCulture;
								CultureInfo previousUiCulture = Thread.CurrentThread.CurrentUICulture;
								try
								{
									Thread.CurrentThread.CurrentCulture = culture;
									Thread.CurrentThread.CurrentUICulture = uiCulture;
									FinancialReportReadSession session = new FinancialReportReadSession(connection, cancellationToken, commandTimeoutSeconds, diagnostics);
									diagnostics.SetStage("Executing");
									T result = build(session);
									completed = result;
									cancellationToken.ThrowIfCancellationRequested();
									diagnostics.Record("reportCommands=" + session.CommandCount.ToString(CultureInfo.InvariantCulture));
									diagnostics.SetStage("Completed");
									result2 = result;
								}
								finally
								{
									Thread.CurrentThread.CurrentCulture = previousCulture;
									Thread.CurrentThread.CurrentUICulture = previousUiCulture;
								}
							}
							catch (Exception ex2)
							{
								Exception error = ex2;
								if (completed is IDisposable disposable)
								{
									disposable.Dispose();
								}
								if (cancellationToken.IsCancellationRequested)
								{
									diagnostics.Record("cancelled");
									throw new OperationCanceledException("أ\u064fلغي تحميل التقرير.", error, cancellationToken);
								}
								SqlException sqlError = error as SqlException;
								diagnostics.Record("failure=" + error.GetType().Name + ";sqlNumber=" + ((sqlError == null) ? "none" : sqlError.Number.ToString(CultureInfo.InvariantCulture)));
								bool saved = diagnostics.Save(force: true);
								if (sqlError != null)
								{
									throw new FinancialReportLoadException(new TrialBalanceLoadException(sqlError, diagnostics, commandTimeoutSeconds, saved));
								}
								throw;
							}
							finally
							{
								monitoring.Cancel();
								try
								{
									await monitor.ConfigureAwait(continueOnCapturedContext: false);
								}
								catch (Exception)
								{
								}
								diagnostics.Save(force: false);
							}
							return result2;
						}
						IL_06a1:;
					}
				}
				T result3;
				return result3;
			});
		}
	}
}
