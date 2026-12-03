namespace dataAcess.classes
{
	internal class currencyInf
	{
		private static CurrencyInfo s = new CurrencyInfo(CurrencyInfo.Currencies.SaudiArabia);

		public static CurrencyInfo Currencys(string currencysName)
		{
			if (currencysName.Contains("دولار"))
			{
				s = new CurrencyInfo(CurrencyInfo.Currencies.USA);
			}
			else if (currencysName.Contains("سعودي"))
			{
				s = new CurrencyInfo(CurrencyInfo.Currencies.SaudiArabia);
			}
			else if (currencysName.Contains("يمني"))
			{
				s = new CurrencyInfo(CurrencyInfo.Currencies.yemen);
			}
			else if (currencysName.Contains("ذهب") || currencysName.Contains("فضة"))
			{
				s = new CurrencyInfo(CurrencyInfo.Currencies.Gold);
			}
			else
			{
				s = new CurrencyInfo(CurrencyInfo.Currencies.Empty);
			}
			return s;
		}
	}
}
