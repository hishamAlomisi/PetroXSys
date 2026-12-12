using System;
using System.Data;

namespace dataAcess
{
	internal class currencyModel
	{
		public static string tableName { get; set; } = "tblCurrencies";

		public string id { get; set; }

		public string CurrencyName { get; set; }

		public string ExchangePrice { get; set; } = "1";

		public string BuyPrice { get; set; } = "1";

		public string SellPrice { get; set; } = "1";

		public string MinPrice { get; set; } = "1";

		public string MaxPrice { get; set; } = "1";

		public string ArabicCode { get; set; } = "";

		public string EnglishCode { get; set; } = "";

		public string UserID { get; set; } = clsSettings.userID;

		public string EnterTime { get; set; } = BusinessDate.SqlTimestamp(DateTime.Now);

		public static DataTable getData()
		{
			new DataTable();
			return Requests.getData("select " + tableName + ".id as [الرقم],CurrencyName as [اسم العملة],ExchangePrice as [سعر التحويل],BuyPrice as [سعر الشراء],SellPrice as [سعر البيع],MinPrice as [اقل سعر],MaxPrice as [اعلى سعر],ArabicCode as [الرمز العربي],EnglishCode as [الرمز الاجنبي],UserName as [المستخدم]," + tableName + ".EnterTime as [وقت الادخال] from tblUsers," + tableName + " where " + tableName + ".UserID=tblUsers.id");
		}
	}
}
