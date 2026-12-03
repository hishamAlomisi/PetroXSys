using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Station_System.PL
{
	public static class PetroXScreenSearch
	{
		public static List<PetroXScreenCommand> Find(MenuStrip menu, ISet<string> screens, string query)
		{
			List<PetroXScreenCommand> list = new List<PetroXScreenCommand>();
			if (menu == null || !menu.Enabled || string.IsNullOrWhiteSpace(query))
			{
				return list;
			}
			string[] array = Normalize(query).Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length == 0)
			{
				return list;
			}
			Collect(menu.Items, screens, "", array, list);
			return (from x in list
				orderby (!Normalize(x.Caption).StartsWith(Normalize(query))) ? 1 : 0, x.Caption
				select x).Take(12).ToList();
		}

		private static void Collect(ToolStripItemCollection items, ISet<string> screens, string parent, string[] terms, List<PetroXScreenCommand> results)
		{
			foreach (ToolStripMenuItem item in items.OfType<ToolStripMenuItem>())
			{
				if (item.Available && item.Enabled)
				{
					string path = ((parent.Length == 0) ? item.Text : (parent + "  /  " + item.Text));
					if (item.DropDownItems.Count > 0)
					{
						Collect(item.DropDownItems, screens, path, terms, results);
					}
					else if (screens.Contains(item.Name) && terms.All((string t) => Normalize(path).Contains(t)))
					{
						results.Add(new PetroXScreenCommand(item, parent));
					}
				}
			}
		}

		public static string Normalize(string value)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = (value ?? "").ToLowerInvariant().Normalize(NormalizationForm.FormD);
			foreach (char c in text)
			{
				if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark && c != 'ـ' && c != '&')
				{
					int value2;
					switch (c)
					{
					default:
						value2 = c;
						break;
					case 'ة':
						value2 = 1607;
						break;
					case 'ى':
						value2 = 1610;
						break;
					case 'آ':
					case 'أ':
					case 'إ':
					case 'ٱ':
						value2 = 1575;
						break;
					}
					stringBuilder.Append((char)value2);
				}
			}
			return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
		}
	}
}
