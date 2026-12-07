using System;
using System.Data;
using System.Windows.Forms;
using DevComponents.DotNetBar.Controls;

namespace dataAcess
{
	public class dataClass
	{
		public static DataTable dtFunds = new DataTable();

		public static DataTable dtAllAccounts = new DataTable();

		public static DataTable dtShowTypes = new DataTable();

		public static DataTable dtReportsShowType = new DataTable();

		public static DataTable dtBranches = new DataTable();

		public static DataTable dtCurrencies = new DataTable();
		public static Func<ComboBox, bool> PrepareAccountSuggestions;

		public static void ComboboxFunds(ref ComboBoxEx cmb, bool autoCompale = true)
		{
			BindAccountList(cmb, (clsSettings.per_groupName != "" && clsSettings.per_groupName != "مدراء النظام")
				? myData.cloneDataTable(dtFunds, "accountName='" + clsSettings.FoundName + "'") : myData.cloneDataTable(dtFunds), autoCompale);
			events.addFocus(cmb, autoComplate: false);
			if (clsSettings.FoundName != "")
			{
				cmb.Text = clsSettings.FoundName;
			}
		}

		public static void ComboboxFunds(ref ComboBox cmb, bool autoCompale = true)
		{
			BindAccountList(cmb, (clsSettings.per_groupName != "" && clsSettings.per_groupName != "مدراء النظام")
				? myData.cloneDataTable(dtFunds, "accountName='" + clsSettings.FoundName + "'") : myData.cloneDataTable(dtFunds), autoCompale);
			events.addFocus(cmb, autoComplate: false);
			if (clsSettings.FoundName != "")
			{
				cmb.Text = clsSettings.FoundName;
			}
		}

		public static void ComboboxCurrencies(ref ComboBoxEx cmb, string whereColumns = "", bool autoCompale = true)
		{
			cmb.DataSource = myData.cloneDataTable(dtCurrencies, whereColumns);
			cmb.DisplayMember = "currencyName";
			cmb.ValueMember = "id";
			events.addFocus(cmb, autoComplate: false);
			if (autoCompale)
			{
				cmb.AutoCompleteMode = AutoCompleteMode.Append;
				cmb.AutoCompleteSource = AutoCompleteSource.ListItems;
			}
		}

		public static void ComboboxCurrencies(ref ComboBox cmb, string whereColumns = "", bool autoCompale = true)
		{
			cmb.DataSource = myData.cloneDataTable(dtCurrencies, whereColumns);
			cmb.DisplayMember = "currencyName";
			cmb.ValueMember = "id";
			events.addFocus(cmb, autoComplate: false);
			if (autoCompale)
			{
				cmb.AutoCompleteMode = AutoCompleteMode.Append;
				cmb.AutoCompleteSource = AutoCompleteSource.ListItems;
			}
		}

		public static void ComboboxOther(ref ComboBoxEx cmb, string tableName, string whereColumns = "", bool autoCompale = true)
		{
			DataTable data = Requests.getData((tableName.Contains("select ") ? (tableName + " ") : ("select * from " + tableName + " ")) + whereColumns);
			cmb.DataSource = data;
			cmb.DisplayMember = data.Columns[1].ColumnName;
			cmb.ValueMember = data.Columns[0].ColumnName;
			events.addFocus(cmb, autoComplate: false);
			if (autoCompale)
			{
				cmb.AutoCompleteMode = AutoCompleteMode.Append;
				cmb.AutoCompleteSource = AutoCompleteSource.ListItems;
			}
		}

		public static void ComboboxOther(ref ComboBox cmb, string tableName, string whereColumns = "", bool autoCompale = true)
		{
			DataTable data = Requests.getData((tableName.Contains("select ") ? (tableName + " ") : ("select * from " + tableName + " ")) + whereColumns);
			cmb.DataSource = data;
			cmb.DisplayMember = data.Columns[1].ColumnName;
			cmb.ValueMember = data.Columns[0].ColumnName;
			events.addFocus(cmb, autoComplate: false);
			if (autoCompale)
			{
				cmb.AutoCompleteMode = AutoCompleteMode.Append;
				cmb.AutoCompleteSource = AutoCompleteSource.ListItems;
			}
		}

		public static void ComboboxBranches(ref ComboBox cmb, string tableName, string whereColumns = "", bool autoCompale = true)
		{
			DataTable data = Requests.getData("select * from " + tableName + " " + whereColumns);
			cmb.DataSource = data;
			cmb.DisplayMember = data.Columns[1].ColumnName;
			cmb.ValueMember = data.Columns[0].ColumnName;
			events.addFocus(cmb, autoComplate: false);
			if (autoCompale)
			{
				cmb.AutoCompleteMode = AutoCompleteMode.Append;
				cmb.AutoCompleteSource = AutoCompleteSource.ListItems;
			}
		}

		public static void ComboboxBranches(ref ComboBoxEx cmb, string whereColumns = "", bool autoCompale = true)
		{
			cmb.DataSource = myData.cloneDataTable(dtBranches, whereColumns);
			cmb.DisplayMember = "branchName";
			cmb.ValueMember = "id";
			events.addFocus(cmb, autoComplate: false);
			if (autoCompale)
			{
				cmb.AutoCompleteMode = AutoCompleteMode.Append;
				cmb.AutoCompleteSource = AutoCompleteSource.ListItems;
			}
		}

		public static void ComboboxBranches(ref ComboBox cmb, string whereColumns = "", bool autoCompale = true)
		{
			cmb.DataSource = myData.cloneDataTable(dtBranches, whereColumns);
			cmb.DisplayMember = "branchName";
			cmb.ValueMember = "id";
			events.addFocus(cmb, autoComplate: false);
			if (autoCompale)
			{
				cmb.AutoCompleteMode = AutoCompleteMode.Append;
				cmb.AutoCompleteSource = AutoCompleteSource.ListItems;
			}
		}

		public static void ComboboxAccounts(ref ComboBoxEx cmb, string whereColumns = "", bool autoCompale = true)
		{
			try
			{
				DataTable accounts;
				using (Presentation.FormOpeningTiming.Measure("Account table filtering and copying"))
					accounts = myData.cloneDataTable(dtAllAccounts, whereColumns);
				using (Presentation.FormOpeningTiming.Measure("Native account list binding"))
				{
					BindAccountList(cmb, accounts, autoCompale);
				}
				events.addFocus(cmb, autoComplate: false);
			}
			catch (Exception ex)
			{
				msg.errorMsg(ex.Message);
			}
		}

		public static void ComboboxAccounts(ref ComboBox cmb, string whereColumns = "", bool autoCompale = true)
		{
			BindAccountList(cmb, myData.cloneDataTable(dtAllAccounts, whereColumns), autoCompale);
			events.addFocus(cmb, autoComplate: false);
		}

		public static void BindAccountList(ComboBox editor, DataTable accounts, bool autoComplete = true)
		{
			editor.BeginUpdate();
			try
			{
				editor.DisplayMember = "accountName";
				editor.ValueMember = "id";
				bool hasSuggestions = autoComplete && PrepareAccountSuggestions?.Invoke(editor) == true;
				if (hasSuggestions && editor.AutoCompleteMode != AutoCompleteMode.None)
					editor.AutoCompleteMode = AutoCompleteMode.None;
				editor.DataSource = accounts;
				if (autoComplete && !hasSuggestions)
				{
					editor.AutoCompleteMode = AutoCompleteMode.Append;
					editor.AutoCompleteSource = AutoCompleteSource.ListItems;
				}
			}
			finally { editor.EndUpdate(); }
		}

		public static void ComboboxShowType(ref ComboBoxEx cmb, ref DateTimePicker tag, bool autoCompale = true)
		{
			cmb.DataSource = myData.cloneDataTable(dtShowTypes);
			cmb.DisplayMember = "theText";
			cmb.ValueMember = "thevalue";
			cmb.Tag = tag;
			if (cmb.Tag != null)
			{
				cmb.SelectedIndexChanged += ComboboxShowTypeEX_SelectedIndexChanged;
			}
			events.addFocus(cmb, autoComplate: false);
			if (autoCompale)
			{
				cmb.AutoCompleteSource = AutoCompleteSource.ListItems;
				cmb.AutoCompleteMode = AutoCompleteMode.Append;
			}
		}

		public static void ComboboxShowType(ref ComboBox cmb, ref DateTimePicker tag, bool autoCompale = true)
		{
			cmb.DataSource = myData.cloneDataTable(dtShowTypes);
			cmb.DisplayMember = "theText";
			cmb.ValueMember = "thevalue";
			cmb.Tag = tag;
			if (cmb.Tag != null)
			{
				cmb.SelectedIndexChanged += ComboboxShowType_SelectedIndexChanged;
			}
			events.addFocus(cmb, autoComplate: false);
			if (autoCompale)
			{
				cmb.AutoCompleteMode = AutoCompleteMode.Append;
				cmb.AutoCompleteSource = AutoCompleteSource.ListItems;
			}
		}

		public static void ComboboxShowType2(ref ComboBox cmb, ref DateTimePicker tag, bool autoCompale = true)
		{
			cmb.DataSource = myData.cloneDataTable(dtShowTypes);
			cmb.DisplayMember = "theText";
			cmb.ValueMember = "thevalue";
			cmb.Tag = tag;
			if (cmb.Tag != null)
			{
				cmb.SelectedIndexChanged += ComboboxShowType_SelectedIndexChanged;
			}
			events.addFocus(cmb, autoComplate: false);
			if (autoCompale)
			{
				cmb.AutoCompleteMode = AutoCompleteMode.Append;
				cmb.AutoCompleteSource = AutoCompleteSource.ListItems;
			}
		}

		public static void ComboboxReportsShowType(ref ComboBoxEx cmb, bool autoCompale = true)
		{
			cmb.DataSource = myData.cloneDataTable(dtReportsShowType);
			cmb.DisplayMember = "theText";
			cmb.ValueMember = "thevalue";
			events.addFocus(cmb, autoComplate: false);
			if (autoCompale)
			{
				cmb.AutoCompleteMode = AutoCompleteMode.Append;
				cmb.AutoCompleteSource = AutoCompleteSource.ListItems;
			}
		}

		public static void ComboboxReportsShowType(ref ComboBox cmb, bool autoCompale = true)
		{
			cmb.DataSource = myData.cloneDataTable(dtReportsShowType);
			cmb.DisplayMember = "theText";
			cmb.ValueMember = "thevalue";
			events.addFocus(cmb, autoComplate: false);
			if (autoCompale)
			{
				cmb.AutoCompleteMode = AutoCompleteMode.Append;
				cmb.AutoCompleteSource = AutoCompleteSource.ListItems;
			}
		}

		private static void ComboboxShowTypeEX_SelectedIndexChanged(object sender, EventArgs e)
		{
			ComboBoxEx comboBoxEx = (ComboBoxEx)sender;
			DateTimePicker dateTimePicker = (DateTimePicker)comboBoxEx.Tag;
			if (comboBoxEx.SelectedIndex == 1)
			{
				dateTimePicker.Enabled = false;
			}
			else
			{
				dateTimePicker.Enabled = true;
			}
		}

		private static void ComboboxShowType_SelectedIndexChanged(object sender, EventArgs e)
		{
			ComboBox comboBox = (ComboBox)sender;
			DateTimePicker dateTimePicker = (DateTimePicker)comboBox.Tag;
			if (comboBox.SelectedIndex == 1)
			{
				dateTimePicker.Enabled = false;
			}
			else
			{
				dateTimePicker.Enabled = true;
			}
		}
	}
}
