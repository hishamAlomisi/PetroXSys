using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace Station_System.PL
{
	internal static class TankPumpReadInput
	{
		internal static bool Prepare(DataTable settings, Func<string, bool> confirm)
		{
			if (settings == null)
			{
				throw new ArgumentNullException("settings");
			}
			if (confirm == null)
			{
				throw new ArgumentNullException("confirm");
			}
			List<DataRow> list = new List<DataRow>();
			List<string> list2 = new List<string>();
			foreach (DataRow row in settings.Rows)
			{
				if (row.RowState == DataRowState.Deleted)
				{
					continue;
				}
				string text = Convert.ToString(row["pumpName"], CultureInfo.CurrentCulture);
				decimal num = Read(row["previousRead"], text);
				if (num < 0m || num > 999999999999999.999m || decimal.Round(num, 3) != num)
				{
					throw new ArgumentException("القراءة السابقة للمضخة «" + text + "» غير صالحة. حد\u0651ث القراءات.");
				}
				if (!row.IsNull("currentRead"))
				{
					decimal num2 = Read(row["currentRead"], text);
					if (num2 < num || num2 > 999999999999999.999m || decimal.Round(num2, 3) != num2)
					{
						throw new ArgumentException("القراءة الحالية للمضخة «" + text + "» يجب ألا تقل عن السابقة، وبثلاث خانات عشرية كحد أقصى.");
					}
				}
				else if (Convert.ToBoolean(row["isSelected"], CultureInfo.InvariantCulture))
				{
					list.Add(row);
					list2.Add("• " + text + " — " + dataAcess.DisplayNumbers.Format(num));
				}
			}
			if (list.Count == 0)
			{
				return true;
			}
			string arg = "لم ت\u064fدخل قراءة حالية للمضخات المحددة التالية:\n\n" + string.Join("\n", list2) + "\n\nسيتم اعتماد القراءة السابقة كقراءة حالية لكل مضخة منها، وسيكون الفارق صفر لتر.\nهل توافق على المتابعة والحفظ؟";
			if (!confirm(arg))
			{
				return false;
			}
			foreach (DataRow item in list)
			{
				item["currentRead"] = item["previousRead"];
			}
			return true;
		}

		private static decimal Read(object value, string pump)
		{
			try
			{
				return Convert.ToDecimal(value, CultureInfo.InvariantCulture);
			}
			catch (FormatException)
			{
				throw new ArgumentException("قراءة المضخة «" + pump + "» يجب أن تكون رقم\u064bا صحيح\u064bا.");
			}
			catch (InvalidCastException)
			{
				throw new ArgumentException("قراءة المضخة «" + pump + "» غير صالحة. حد\u0651ث القراءات.");
			}
			catch (OverflowException)
			{
				throw new ArgumentException("قراءة المضخة «" + pump + "» خارج النطاق المسموح.");
			}
		}
	}
}
