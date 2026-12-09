using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;

namespace dataAcess
{
	internal static class TrialBalanceDataLoader
	{
		internal static Task<DataTable> LoadAsync(string query, CancellationToken cancellationToken)
		{
			return LoadWithProgressAsync(query, cancellationToken, null);
		}

		internal static Task<DataTable> LoadWithProgressAsync(string query, CancellationToken cancellationToken, IProgress<TrialBalanceLoadProgress> progress, int commandTimeoutSeconds = 90)
		{
			if (dataAccessLayer.con == null)
			{
				throw new InvalidOperationException("لم يتم الاتصال بقاعدة البيانات.");
			}
			if (commandTimeoutSeconds <= 0)
			{
				throw new ArgumentOutOfRangeException("commandTimeoutSeconds", "يجب أن تكون مهلة التحميل محدودة وموجبة.");
			}
			SqlConnection connection = (SqlConnection)((ICloneable)dataAccessLayer.con).Clone();
			SqlConnection template = (SqlConnection)((ICloneable)connection).Clone();
			TrialBalanceLoadDiagnostics diagnostics = new TrialBalanceLoadDiagnostics(query, connection.DataSource, connection.Database);
			return Task.Run(async delegate
			{
				using (connection)
				{
					using (template)
					{
						SqlCommand command = BranchDatabase.ReadCommand(query, connection, filterReferenceSources: false);
						try
						{
							using (SqlDataAdapter adapter = new SqlDataAdapter(command))
							{
								using (CancellationTokenSource monitoring = new CancellationTokenSource())
								{
									command.CommandTimeout = commandTimeoutSeconds;
									Task monitor = diagnostics.MonitorAsync(template, progress, monitoring.Token);
									DataTable result = null;
									DataTable result2;
									try
									{
										cancellationToken.ThrowIfCancellationRequested();
										using (cancellationToken.Register(delegate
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
											diagnostics.SetStage("Executing");
											result = new DataTable();
											adapter.Fill(result);
											cancellationToken.ThrowIfCancellationRequested();
											diagnostics.SetStage("Completed");
											diagnostics.Record("rows=" + result.Rows.Count);
											result2 = result;
										}
									}
									catch (Exception ex2)
									{
										Exception ex3 = ex2;
										result?.Dispose();
										if (cancellationToken.IsCancellationRequested)
										{
											diagnostics.Record("cancelled");
											throw new OperationCanceledException("أ\u064fلغي تحميل التقرير.", ex3, cancellationToken);
										}
										SqlException sqlError = ex3 as SqlException;
										diagnostics.Record("failure=" + ex3.GetType().Name + ";sqlNumber=" + ((sqlError == null) ? "none" : sqlError.Number.ToString()));
										bool saved = diagnostics.Save(force: true);
										if (sqlError != null)
										{
											throw new TrialBalanceLoadException(sqlError, diagnostics, commandTimeoutSeconds, saved);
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
										catch (OperationCanceledException)
										{
										}
										catch (Exception)
										{
										}
										diagnostics.Save(force: false);
									}
									return result2;
								}
								IL_066e:;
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
				DataTable result3;
				return result3;
			});
		}
	}
}
