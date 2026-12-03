namespace dataAcess
{
	internal sealed class TrialBalanceLoadProgress
	{
		internal string Stage { get; private set; }

		internal string Message { get; private set; }

		internal int ElapsedSeconds { get; private set; }

		internal TrialBalanceLoadProgress(string stage, string message, int seconds)
		{
			Stage = stage;
			Message = message;
			ElapsedSeconds = seconds;
		}
	}
}
