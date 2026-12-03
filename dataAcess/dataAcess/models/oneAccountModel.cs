namespace dataAcess.models
{
	public class oneAccountModel
	{
		public string maden { get; set; }

		public string daen { get; set; }

		public string amount { get; set; }

		public string amountType { get; set; }

		public string currencyName { get; set; }

		public string processType { get; set; }

		public string processNumber { get; set; }

		public string thedate { get; set; }

		public string details { get; set; }

		public string userName { get; set; } = clsSettings.userName;

		public string title { get; set; }
	}
}
