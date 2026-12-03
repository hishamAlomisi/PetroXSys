using System;

namespace dataAcess
{
	public sealed class FinancialReportLoadException : Exception
	{
		public string ReferenceId { get; private set; }

		public bool IsTimeout { get; private set; }

		public string Stage { get; private set; }

		internal FinancialReportLoadException(TrialBalanceLoadException error)
			: base(error.Message, error.InnerException)
		{
			ReferenceId = error.ReferenceId;
			IsTimeout = error.IsTimeout;
			Stage = error.Stage;
		}
	}
}
