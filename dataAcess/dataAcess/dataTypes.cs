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
			return "convert(date,'" + date.ToString("dd/MM/yyyy") + "',103)";
		}

		public static string convertDate_DBFormat(string date, bool toStringFormat = true)
		{
			if (toStringFormat)
			{
				return "convert(varchar,convert(datetime,case when isdate(" + date + ")=1 then convert(datetime," + date + ",111) else convert(datetime, " + date + ", 103) end),103)";
			}
			return "convert(datetime,case when isdate(" + date + ")=1 then convert(datetime," + date + ",111) else convert(datetime, " + date + ", 103) end)";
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
			return value.ToString("M/d/yyyy");
		}

		public static string getDateDatabase_long(DateTime value)
		{
			return value.ToString("MM/dd/yyyy");
		}
	}
}
