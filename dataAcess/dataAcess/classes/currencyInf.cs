namespace dataAcess.classes
{
	internal class currencyInf
	{
		public static CurrencyInfo Currencys(string currencysName)
		{
			if (currencysName.Contains("دولار"))
			{
				return new CurrencyInfo(CurrencyInfo.Currencies.USA);
			}
			else if (currencysName.Contains("سعودي"))
			{
				return new CurrencyInfo(CurrencyInfo.Currencies.SaudiArabia);
			}
			else if (currencysName.Contains("يمني"))
			{
				return new CurrencyInfo(CurrencyInfo.Currencies.yemen);
			}
			else if (currencysName.Contains("فضة"))
			{
				return new CurrencyInfo(CurrencyInfo.Currencies.Silver);
			}
			else
			{
				return new CurrencyInfo(CurrencyInfo.Currencies.Empty);
			}
		}
	}
}
