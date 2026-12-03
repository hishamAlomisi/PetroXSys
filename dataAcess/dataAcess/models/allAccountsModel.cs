namespace dataAcess.models
{
	public class allAccountsModel
	{
		public string maden { get; set; }

		public string daen { get; set; }

		public string accountName { get; set; }

		public string currencyName { get; set; }

		public string mcMden { get; set; }

		public string mcDaen { get; set; }

		public string userName { get; set; } = clsSettings.userName;

		public string title { get; set; }
	}
}
