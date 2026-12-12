using System.Data;

namespace dataAcess
{
	public class myData
	{
		public static DataTable dtCurrencies;

		public static DataTable dtAccounts;

		public static DataTable dtUsers;

		public static DataTable cloneDataTable(DataTable dtSource, string where = "")
		{
			dtSource = AccountListSource.Current(dtSource);
			return AccountListSource.Derived(dtSource, CopyRows(dtSource, where), where);
		}

		internal static DataTable CopyRows(DataTable dtSource, string where)
		{
			try
			{
				if (dtSource == null)
				{
					return new DataTable();
				}
				if (dtSource.Rows.Count <= 0)
				{
					DataTable dataTable = new DataTable();
					for (int i = 0; i < dtSource.Columns.Count; i++)
					{
						dataTable.Columns.Add(dtSource.Columns[i].ColumnName);
					}
					return dataTable;
				}
				DataRow[] array = dtSource.Select(where);
				if (array.Length != 0)
				{
					var copy = array.CopyToDataTable();
					for (int i = 0; i < array.Length; i++) Presentation.GridSummaryRows.CopyFlag(array[i],copy.Rows[i]);
					return copy;
				}
				new DataTable();
				if (dtSource.Columns.Count > 0)
				{
					DataTable dataTable2 = new DataTable();
					for (int j = 0; j < dtSource.Columns.Count; j++)
					{
						dataTable2.Columns.Add(dtSource.Columns[j].ColumnName);
					}
					return dataTable2;
				}
				return new DataTable();
			}
			catch
			{
				return new DataTable();
			}
		}
	}
}
