using System;

namespace dataAcess.queries
{
	public class updateQuery
	{
		public static string q1_declareAll(string EntryID, string docID = "")
		{
			return " declare @EntryID as varchar(50),@docID as varchar(50)\r\n                begin\r\nset @EntryID=" + EntryID + "; " + ((docID != "") ? ("set @docID=" + docID + ";") : "");
		}

		public static string q2_updateEntries(DateTime thedate, string note)
		{
			return "\r\nupdate tblEntries set TheDate=" + dataTypes.dataBaseDateFormat(thedate) + ",Notes='" + note + "',UserID=" + clsSettings.userID + ",EnterTime='" + BusinessDate.SqlTimestamp(DateTime.Now) + "',TheYear=" + thedate.Date.Year + " where id=@EntryID;\r\n";
		}

		public static string q3_updateDoc(string updateQuery, string whareColumnName = "EntryID")
		{
			return "\r\n" + updateQuery + " where " + whareColumnName + "=@EntryID;\r\n";
		}

		public static string q4_updateOther(string insertQuery)
		{
			return "\r\n" + insertQuery + ";\r\n";
		}

		public static string q5_updateDaeenEntriesDetails(string amount, string currencyID, string currencyPrice, string accountID, string notes, System.Text.StringBuilder proposed = null)
		{
			proposed?.Append(AccountCeilingPosting.CurrencyLine(accountID,amount,currencyPrice,1));
			return "\r\nupdate tblEntriesDetails set Amount=convert(float," + dataTypes.getDouble(amount.Trim()) + "),CurrencyID=" + currencyID + ",MCAmount=convert(float," + dataTypes.getDouble(amount.Trim()) + ")*convert(float," + currencyPrice + "),AccountID=" + accountID + ",Notes='" + notes + "',UserID=" + clsSettings.userID + ",EnterTime='" + BusinessDate.SqlTimestamp(DateTime.Now) + "' where ParentID=@EntryID and amount>0; ";
		}

		public static string q5_updateMadeenEntriesDetails(string amount, string currencyID, string currencyPrice, string accountID, string notes, System.Text.StringBuilder proposed = null)
		{
			proposed?.Append(AccountCeilingPosting.CurrencyLine(accountID,amount,currencyPrice,-1));
			return "\r\nupdate tblEntriesDetails set Amount=-1*convert(float," + dataTypes.getDouble(amount.Trim()) + "),CurrencyID=" + currencyID + ",MCAmount=-1*(convert(float," + dataTypes.getDouble(amount.Trim()) + ")*convert(float," + currencyPrice + ")),AccountID=" + accountID + ",Notes='" + notes + "',UserID=" + clsSettings.userID + ",EnterTime='" + BusinessDate.SqlTimestamp(DateTime.Now) + "' where ParentID=@EntryID and amount<0; ";
		}

		public static string q6_end()
		{
			return " end";
		}
	}
}
