namespace Station_System.PL
{
	public enum DailySalesPaymentKind
	{
		Cash = 0,
		Bank = 1,
		Credit = 2,
		// Stored value 3 identifies the automatic difference on older invoices.
		Receipt = 4,
		Other = 5
	}
}
