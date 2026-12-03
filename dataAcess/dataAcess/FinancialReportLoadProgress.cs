namespace dataAcess
{
	public sealed class FinancialReportLoadProgress
	{
		public string Stage { get; private set; }

		public string Message { get; private set; }

		public int ElapsedSeconds { get; private set; }

		internal FinancialReportLoadProgress(TrialBalanceLoadProgress value)
		{
			Stage = value.Stage;
			Message = value.Message;
			ElapsedSeconds = value.ElapsedSeconds;
		}
	}
}
