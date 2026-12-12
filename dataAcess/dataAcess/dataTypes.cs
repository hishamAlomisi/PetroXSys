using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Controls;
using DevComponents.DotNetBar.Controls;

namespace dataAcess
{
	public class dataTypes
	{
		public static DateTime LegacyDatePickerMinimum
		{
			get
			{
				var original = new DateTime(1753, 1, 18);
				var calendarMinimum = CultureInfo.CurrentCulture.DateTimeFormat.Calendar.MinSupportedDateTime;
				return calendarMinimum > original ? calendarMinimum : original;
			}
		}

		public static string dataBaseDateFormat(DateTime date)
		{
			return "convert(date,'" + BusinessDate.SqlText(date) + "',112)";
		}

		public static string convertDate_DBFormat(string date, bool toStringFormat = true)
		{
			string typed = StoredDateSql(date, 103);
			return toStringFormat ? "CONVERT(varchar(10)," + typed + ",103)" : typed;
		}

		// The journal header is authoritative. Vouchers predating a linked journal can
		// contain the former US text format or one of the year-first storage formats.
		public static string VoucherDateSql(string table) =>
			"COALESCE(journal.TheDate," + StoredDateSql(table + ".TheDate", 101) + ")";

		public static string StoredDateSql(string column, int slashStyle)
		{
			string raw = "NULLIF(CONVERT(varchar(40)," + column + ",126),'')";
			string style = "CASE WHEN " + raw + " LIKE '____-%' THEN 126 WHEN " + raw +
				" LIKE '____/%' THEN 111 WHEN LEN(" + raw + ")=8 AND " + raw + " NOT LIKE '%[^0-9]%' THEN 112 " +
				"WHEN " + raw + " LIKE '[a-zA-Z]%' THEN 0 ELSE " + slashStyle.ToString(CultureInfo.InvariantCulture) + " END";
			return "CONVERT(datetime," + raw + "," + style + ")";
		}

		public static string insertFloat(string value)
		{
			return "convert(float," + getDouble(value) + ")";
		}

		public static string comboboxValue(ComboBox cmb)
		{
			return cmb.SelectedValue.ToString();
		}

		public static string comboboxValue(ComboBoxEx cmb)
		{
			return cmb.SelectedValue.ToString();
		}

		public static string FormatNumber<T>(T number, int maxDecimals = 4)
		{
			return dataAcess.DisplayNumbers.Format(Convert.ToDecimal(number));
		}

		public static double getDouble(string value)
		{
			try
			{
				return double.Parse((value.Trim() != "") ? value.Trim() : "0");
			}
			catch
			{
				return double.Parse("0");
			}
		}

		public static int getInt(string value)
		{
			try
			{
				double result;
				return double.TryParse((value.Trim() != "") ? value.Trim() : "0", out result) ? Convert.ToInt32(result) : 0;
			}
			catch
			{
				return int.Parse("0");
			}
		}

		public static decimal getDecimal(string value)
		{
			try
			{
				return decimal.Parse((value.Trim() != "") ? value.Trim() : "0");
			}
			catch
			{
				return decimal.Parse("0");
			}
		}

		public static string getDateDatabase_short(DateTime value)
		{
			return BusinessDate.SqlText(value);
		}

		public static string getDateDatabase_long(DateTime value)
		{
			return BusinessDate.SqlText(value);
		}
	}
}
