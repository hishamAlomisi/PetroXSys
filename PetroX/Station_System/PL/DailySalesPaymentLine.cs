namespace Station_System.PL
{
	public sealed class DailySalesPaymentLine
	{
		private decimal amount;

		public long AccountId { get; set; }

		public decimal Amount
		{
			get
			{
				return amount;
			}
			set
			{
				amount = DailySalesPaymentPlan.Round(value);
			}
		}

		public DailySalesPaymentKind Kind { get; set; }

		public string Note { get; set; } = string.Empty;

		public string SuggestedPrefix { get; set; } = string.Empty;

		public DailySalesPaymentLine()
		{
		}

		public DailySalesPaymentLine(long accountId, decimal amount, DailySalesPaymentKind kind, string note = null, string suggestedPrefix = null)
		{
			AccountId = accountId;
			Amount = amount;
			Kind = kind;
			Note = note ?? string.Empty;
			SuggestedPrefix = suggestedPrefix ?? string.Empty;
		}

		public DailySalesPaymentLine Clone()
		{
			return new DailySalesPaymentLine(AccountId, Amount, Kind, Note, SuggestedPrefix);
		}
	}
}
