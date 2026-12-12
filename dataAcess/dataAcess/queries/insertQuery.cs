using System;

namespace dataAcess.queries
{
	public class insertQuery
	{
		public static string q1_declareAll()
		{
			return " declare @EntryID as varchar(50),@docID as varchar(50)\r\n                begin\r\n                ";
		}

		public static string q2_insertEntries(string docName, DateTime thedate, string note)
		{
			return "\r\ninsert into tblEntries (EntryNumber,DocNumber,DocType,DocID,TheDate,Notes,UserID,Debited,Prints,EnterTime,TheYear) values(0,0,'" + docName + "',0," + dataTypes.dataBaseDateFormat(thedate) + ",'" + note + "'," + clsSettings.userID + ",1,0,'" + BusinessDate.SqlTimestamp(DateTime.Now) + "'," + thedate.Date.Year + ");\r\nset @EntryID=CONVERT(bigint,SCOPE_IDENTITY());\r\n";
		}

		public static string q3_insertDoc(string tblName, string insertQuery, string whareColumnName = "EntryID")
		{
			return "\r\n" + insertQuery + ";\r\nset @docID=(select  id from " + tblName + " where EntryID=@EntryID);\r\n";
		}

		public static string q4_updateEntries()
		{
			return " update tblEntries set EntryNumber=@docID,DocNumber=@docID,DocID=@docID where id=@EntryID";
		}

		public static string q5_insertDaeenEntriesDetails(string amount, string currencyID, string currencyPrice, string accountID, string notes, System.Text.StringBuilder proposed = null)
		{
			proposed?.Append(AccountCeilingPosting.CurrencyLine(accountID,amount,currencyPrice,1));
			return "\r\ninsert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@EntryID,convert(float," + dataTypes.getDouble(amount.Trim()) + ")," + currencyID + ",convert(float," + dataTypes.getDouble(amount.Trim()) + ")*convert(float," + currencyPrice + ")," + accountID + ",'" + notes + "',0," + clsSettings.userID + ",'" + BusinessDate.SqlTimestamp(DateTime.Now) + "'); ";
		}

		public static string q5_insertMadeenEntriesDetails(string amount, string currencyID, string currencyPrice, string accountID, string notes, System.Text.StringBuilder proposed = null)
		{
			proposed?.Append(AccountCeilingPosting.CurrencyLine(accountID,amount,currencyPrice,-1));
			return "\r\ninsert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@EntryID,-1*convert(float," + dataTypes.getDouble(amount.Trim()) + ")," + currencyID + ",-1*(convert(float," + dataTypes.getDouble(amount.Trim()) + ")*convert(float," + currencyPrice + "))," + accountID + ",'" + notes + "',0," + clsSettings.userID + ",'" + BusinessDate.SqlTimestamp(DateTime.Now) + "'); ";
		}

		public static string q6_insertOther(string insertQuery)
		{
			return "\r\n" + insertQuery + ";\r\n";
		}

		public static string q7_end()
		{
			return " end";
		}
	}
}
