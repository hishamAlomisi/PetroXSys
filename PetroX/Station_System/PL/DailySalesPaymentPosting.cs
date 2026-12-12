namespace Station_System.PL
{
	public sealed class DailySalesPaymentPosting
	{
		public long AccountId { get; set; }

		public decimal Amount { get; set; }

		public DailySalesPaymentKind Kind { get; set; }

		public string Note { get; set; } = string.Empty;

		public string SuggestedPrefix { get; set; } = string.Empty;
	}
}
