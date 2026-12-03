using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using dataAcess.classes;
using dataAcess.Presentation;

namespace dataAcess
{
	public class events
	{
		private sealed class FocusBackground { public Color Color; }
		private static readonly ConditionalWeakTable<Control, FocusBackground> focusBackgrounds = new ConditionalWeakTable<Control, FocusBackground>();

		// Do not store display state in Tag: existing forms use Tag for selection and editing.
		public static void ConfigureFocusBackground(Control control, Color color)
		{
			if (control == null) return;
			focusBackgrounds.GetValue(control, c => new FocusBackground()).Color = color;
		}

		public static Color GetFocusBackground(Control control)
		{
			FocusBackground value;
			return control != null && focusBackgrounds.TryGetValue(control, out value) ? value.Color : SystemColors.Window;
		}
		private BalloonTip ballon = new BalloonTip();

		public static CultureInfo cultureInfo = new CultureInfo("en-US");

		public events()
		{
			ballon.DefaultBalloonWidth = 60;
			ballon.MinimumBalloonWidth = 40;
			ballon.ShowBalloonOnFocus = true;
		}

		public void tooltipShow(object text, string currency)
		{
			if (text is TextBox editor) NativeAmountHint.Show(editor, currency);
		}

		public void justNumber(object sender, KeyPressEventArgs e)
		{
			TextBox textBox = (TextBox)sender;
			if (!char.IsControl(e.KeyChar))
			{
				if (char.IsDigit(e.KeyChar) || e.KeyChar == '.')
				{
					ballon.CloseBalloon();
					return;
				}
				e.Handled = true;
				NativeAmountHint.Hide(textBox);
				ballon.SetBalloonCaption(textBox, "ارقام فقط !!");
				ballon.SetBalloonText(textBox, "لايمكن اضافة حروف في هذا الحقل");
				ballon.ShowBalloon(textBox);
				textBox.Focus();
			}
		}

		public static DateTime DetectDateTimeFormat(object date, CultureInfo culture = null)
		{
			DateTime result;
			try
			{
				if (culture == null)
				{
					culture = new CultureInfo("en-US");
				}
				string[] array = date.ToString().Split('/');
				if (DateTime.TryParse(date.ToString(), culture, DateTimeStyles.None, out result))
				{
					return Convert.ToDateTime(result.ToString("dd/MM/yyyy"));
				}
				if (array.Length < 3)
				{
					return Convert.ToDateTime(DateTime.Now.Date.ToString("dd/MM/yyyy"));
				}
				array[1] = ((array[1].Length <= 1) ? ("0" + array[1]) : array[1]);
				array[0] = ((array[0].Length <= 1) ? ("0" + array[0]) : array[0]);
				if (DateTime.TryParse(array[1] + "/" + array[0] + "/" + array[2], culture, DateTimeStyles.None, out result))
				{
					return Convert.ToDateTime(result.ToString("dd/MM/yyyy"));
				}
				result = Convert.ToDateTime(DateTime.Now.Date.ToString("dd/MM/yyyy"));
			}
			catch
			{
				result = Convert.ToDateTime(DateTime.Now.Date.ToString("dd/MM/yyyy"));
			}
			return Convert.ToDateTime(result.ToString("dd/MM/yyyy"));
		}

		public static DataTable getMybackUpPath(string path)
		{
			DataTable dataTable = new DataTable();
			if (path != string.Empty)
			{
				dataTable = Requests.getData("RESTORE FILELISTONLY FROM DISK=N'" + path + "'");
				if (dataTable.Columns.Count <= 0 || dataTable.Columns.Contains("error"))
				{
					dataTable = new DataTable();
					dataTable.Columns.Add("LogicalName");
				}
				if (dataTable.Rows.Count <= 0)
				{
					dataTable.Rows.Add("FOREX_DATA_Data");
					dataTable.Rows.Add("FOREX_DATA_Log");
				}
				else if (dataTable.Rows.Count == 1 && dataTable.Rows[0][0].ToString().EndsWith("_Data"))
				{
					if (dataTable.Rows[0][0].ToString().Length > 5)
					{
						dataTable.Rows.Add(dataTable.Rows[0][0].ToString().Substring(0, dataTable.Rows[0][0].ToString().Length - 5) + "_Log");
					}
					else
					{
						dataTable.Rows.Add("FOREX_DATA_Log");
					}
				}
			}
			return dataTable;
		}

		public static void addNamesAutoComplate(object sender, string[] array)
		{
			TextBox textBox = (TextBox)sender;
			textBox.AutoCompleteMode = AutoCompleteMode.Append;
			textBox.AutoCompleteSource = AutoCompleteSource.CustomSource;
			textBox.AutoCompleteCustomSource.AddRange(array);
		}

		public static void addFocus(object sender, bool autoComplate = true, bool autoSelect = true)
		{
			if (sender.GetType() == typeof(TextBox))
			{
				((TextBox)sender).GotFocus += txt_foucs;
				((TextBox)sender).LostFocus += txt_foucs;
				if (autoSelect)
				{
					((TextBox)sender).MouseClick += txt_MouseClick;
					((TextBox)sender).Leave += txt_Leave;
				}
			}
			else if (sender.GetType() == typeof(TextBoxX))
			{
				((TextBoxX)sender).GotFocus += txt_foucs;
				((TextBoxX)sender).LostFocus += txt_foucs;
				((TextBoxX)sender).AutoSelectAll = true;
			}
			else if (sender.GetType() == typeof(ComboBox))
			{
				((ComboBox)sender).GotFocus += cmb_foucs;
				((ComboBox)sender).LostFocus += cmb_foucs;
				if (autoComplate)
				{
					((ComboBox)sender).AutoCompleteMode = AutoCompleteMode.Append;
					((ComboBox)sender).AutoCompleteSource = AutoCompleteSource.ListItems;
				}
			}
			else if (sender.GetType() == typeof(ComboBoxEx))
			{
				((ComboBoxEx)sender).GotFocus += cmb_foucs;
				((ComboBoxEx)sender).LostFocus += cmb_foucs;
				if (autoComplate)
				{
					((ComboBoxEx)sender).AutoCompleteMode = AutoCompleteMode.Append;
					((ComboBoxEx)sender).AutoCompleteSource = AutoCompleteSource.ListItems;
				}
			}
		}

		private static void txt_Leave(object sender, EventArgs e)
		{
			((TextBox)sender).Tag = null;
		}

		private static void txt_MouseClick(object sender, MouseEventArgs e)
		{
			if (((TextBox)sender).Tag == null)
			{
				((TextBox)sender).SelectAll();
				((TextBox)sender).Tag = "true";
			}
		}

		private static void txt_foucs(object sender, EventArgs e)
		{
			if (sender.GetType() == typeof(TextBox))
			{
				if (((TextBox)sender).Focused)
				{
					((TextBox)sender).BackColor = Color.LightSkyBlue;
					if (((TextBox)sender).Text.Trim().Length > 0)
					{
						((TextBox)sender).SelectAll();
					}
				}
				else
				{
					((TextBox)sender).BackColor = GetFocusBackground((Control)sender);
					if (((TextBox)sender).Text.Trim().Length > 0)
					{
						((TextBox)sender).SelectionStart = ((TextBox)sender).Text.Trim().Length - 1;
					}
				}
			}
			else if (sender.GetType() == typeof(TextBoxX))
			{
				if (((TextBoxX)sender).Focused)
				{
					((TextBoxX)sender).BackColor = Color.LightSkyBlue;
				}
				else
				{
					((TextBoxX)sender).BackColor = GetFocusBackground((Control)sender);
				}
			}
		}

		private static void cmb_foucs(object sender, EventArgs e)
		{
			if (!(sender.GetType() == typeof(ComboBox)))
			{
				if (sender.GetType() == typeof(ComboBoxEx))
				{
					if (((ComboBoxEx)sender).Focused)
					{
						((ComboBoxEx)sender).BackColor = Color.LightSkyBlue;
					}
					else
					{
						((ComboBoxEx)sender).BackColor = GetFocusBackground((Control)sender);
					}
				}
			}
			else if (((ComboBox)sender).Focused)
			{
				((ComboBox)sender).BackColor = Color.LightSkyBlue;
			}
			else
			{
			((ComboBox)sender).BackColor = GetFocusBackground((Control)sender);
			}
		}

		public static bool checkCombobox(ref ComboBox cmb, string text)
		{
			if (cmb.Text.Trim() == "" || cmb.SelectedIndex < 0)
			{
				msg.errorMsg("يجب تحديد " + text + " بشكل صحيح");
				cmb.Focus();
				return false;
			}
			return true;
		}

		public static bool checkComboboxObjectEX(ComboBoxEx cmb, string text, bool checkValue = true)
		{
			if (checkValue)
			{
				if (cmb.Text.Trim() == "" || cmb.SelectedIndex < 0)
				{
					msg.errorMsg("يجب تحديد " + text + " بشكل صحيح");
					cmb.Focus();
					return false;
				}
			}
			else if (cmb.Text.Trim() == "")
			{
				msg.errorMsg("يجب تحديد " + text + " بشكل صحيح");
				cmb.Focus();
				return false;
			}
			return true;
		}

		public static bool checkComboboxEX(ref ComboBoxEx cmb, string text, bool checkValue = true)
		{
			if (checkValue)
			{
				if (cmb.Text.Trim() == "" || cmb.SelectedIndex < 0)
				{
					msg.errorMsg("يجب تحديد " + text + " بشكل صحيح");
					cmb.Focus();
					return false;
				}
			}
			else if (cmb.Text.Trim() == "")
			{
				msg.errorMsg("يجب تحديد " + text + " بشكل صحيح");
				cmb.Focus();
				return false;
			}
			return true;
		}

		public static bool checkTextbox(ref TextBox txt, string text)
		{
			if (txt.Text.Trim() == "")
			{
				msg.errorMsg("يجب ادخال " + text + " بشكل صحيح");
				txt.Focus();
				return false;
			}
			return true;
		}

		public static bool checkTextbox(ref TextBoxX txt, string text)
		{
			if (txt.Text.Trim() == "")
			{
				msg.errorMsg("يجب ادخال " + text + " بشكل صحيح");
				txt.Focus();
				return false;
			}
			return true;
		}

		public static bool checkTextboxX(ref TextBoxX txt, string text)
		{
			if (txt.Text.Trim() == "")
			{
				msg.errorMsg("يجب ادخال " + text + " بشكل صحيح");
				txt.Focus();
				return false;
			}
			return true;
		}

		public static bool checkNumberTextbox(ref TextBoxX txt, string text)
		{
			if (txt.Text.Trim() == "")
			{
				msg.errorMsg("يجب ادخال " + text + " بشكل صحيح");
				txt.Focus();
				return false;
			}
			if (dataTypes.getDouble(txt.Text.Trim()) <= 0.0)
			{
				msg.errorMsg("يجب ادخال " + text + " بشكل صحيح");
				txt.Focus();
				return false;
			}
			return true;
		}

		public static bool checkNumberTextbox(ref TextBox txt, string text)
		{
			if (txt.Text.Trim() == "")
			{
				msg.errorMsg("يجب ادخال " + text + " بشكل صحيح");
				txt.Focus();
				return false;
			}
			if (dataTypes.getDouble(txt.Text.Trim()) <= 0.0)
			{
				msg.errorMsg("يجب ادخال " + text + " بشكل صحيح");
				txt.Focus();
				return false;
			}
			return true;
		}
	}
}
