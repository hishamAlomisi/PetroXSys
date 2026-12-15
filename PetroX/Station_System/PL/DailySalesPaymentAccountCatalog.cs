using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace Station_System.PL
{
	public static class DailySalesPaymentAccountCatalog
	{
		public static List<DailySalesPaymentAccount> FromDataTable(DataTable table) => FromDataTable(table, false);

		internal static List<DailySalesPaymentAccount> FromDataTable(DataTable table, bool showBranch)
		{
			if (table == null)
			{
				throw new ArgumentNullException("table");
			}
			table = dataAcess.AccountListSource.Current(table);
			string[] array = new string[5] { "id", "accountNumber", "accountName", "fatherNumber", "accountType" };
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (!table.Columns.Contains(text))
				{
					throw new ArgumentException("Missing account column: " + text, "table");
				}
			}
			List<DailySalesPaymentAccount> list = new List<DailySalesPaymentAccount>();
			bool hasLeafStatus = table.Columns.Contains("IsLeaf");
			foreach (DataRow row in table.Rows)
			{
				if (row.RowState != DataRowState.Deleted)
				{
					long id = Convert.ToInt64(row["id"], CultureInfo.InvariantCulture);
					var account = new DailySalesPaymentAccount(id, Text(row, "accountNumber"), Text(row, "accountName"),
						Text(row, "fatherNumber"), Text(row, "accountType"), !hasLeafStatus || Convert.ToBoolean(row["IsLeaf"]));
					if (showBranch && table.Columns.Contains("BranchID") && !row.IsNull("BranchID"))
						account.BranchCaption = Convert.ToInt64(row["BranchID"]) == dataAcess.clsSettings.AdministrationBranchID
							? "فرع الإدارة" : "فرع الفاتورة";
					list.Add(account);
				}
			}
			if (hasLeafStatus) return list;
			HashSet<string> hashSet = new HashSet<string>(list.Select((DailySalesPaymentAccount a) => a.ParentNumber), StringComparer.Ordinal);
			foreach (DailySalesPaymentAccount item in list)
			{
				item.IsLeaf = !hashSet.Contains(item.Number);
			}
			return list;
		}

		public static List<DailySalesPaymentAccount> Filter(IEnumerable<DailySalesPaymentAccount> accounts, DailySalesPaymentKind kind)
		{
			if (accounts == null)
			{
				throw new ArgumentNullException("accounts");
			}
			string cashParent = kind == DailySalesPaymentKind.Cash ? dataAcess.ConfiguredAccounts.Number("CashParentAccountNumber") : string.Empty;
			string walletParent = kind == DailySalesPaymentKind.Bank ? dataAcess.ConfiguredAccounts.OptionalNumber("WalletParentAccountNumber") : string.Empty;
			string bankParent = kind == DailySalesPaymentKind.Bank ? dataAcess.ConfiguredAccounts.OptionalNumber("BankParentAccountNumber") : string.Empty;
			return Filter(accounts, kind, cashParent, walletParent, bankParent);
		}

		public static List<DailySalesPaymentAccount> Filter(IEnumerable<DailySalesPaymentAccount> accounts, DailySalesPaymentKind kind,
			string cashParent, string walletParent, string bankParent)
		{
			if (accounts == null) throw new ArgumentNullException(nameof(accounts));
			return (from a in accounts
				where IsAllowed(a, kind, cashParent, walletParent, bankParent)
				group a by a.Id into g
				select g.First()).OrderBy((DailySalesPaymentAccount a) => a.Number, StringComparer.Ordinal).ThenBy((DailySalesPaymentAccount a) => a.Name, StringComparer.CurrentCulture).ToList();
		}

		public static bool IsPostingAccount(DailySalesPaymentAccount account)
		{
			return account != null && account.Id > 0 && account.IsSubsidiary && account.IsLeaf && !string.IsNullOrWhiteSpace(account.Number) && account.Number != "0";
		}

		public static bool IsAllowed(DailySalesPaymentAccount account, DailySalesPaymentKind kind)
		{
			if (!IsPostingAccount(account))
			{
				return false;
			}
			return IsAllowed(account, kind,
				kind == DailySalesPaymentKind.Cash ? dataAcess.ConfiguredAccounts.Number("CashParentAccountNumber") : string.Empty,
				kind == DailySalesPaymentKind.Bank ? dataAcess.ConfiguredAccounts.OptionalNumber("WalletParentAccountNumber") : string.Empty,
				kind == DailySalesPaymentKind.Bank ? dataAcess.ConfiguredAccounts.OptionalNumber("BankParentAccountNumber") : string.Empty);
		}

		public static bool IsAllowed(DailySalesPaymentAccount account, DailySalesPaymentKind kind,
			string cashParent, string walletParent, string bankParent)
		{
			if (!IsPostingAccount(account)) return false;
			switch (kind)
			{
			case DailySalesPaymentKind.Cash:
				return IsChild(account, cashParent);
			case DailySalesPaymentKind.Bank:
				return IsChild(account, walletParent) || IsChild(account, bankParent);
			case DailySalesPaymentKind.Credit:
			case DailySalesPaymentKind.Receipt:
			case DailySalesPaymentKind.Other:
				return true;
			default:
				return false;
			}
		}

		private static bool IsChild(DailySalesPaymentAccount account, string parent)
		{
			parent = (parent ?? string.Empty).Trim();
			return parent.Length > 0 && account.Number != parent && account.Number.StartsWith(parent, StringComparison.Ordinal);
		}

		private static string Text(DataRow row, string column)
		{
			return Convert.ToString(row[column], CultureInfo.InvariantCulture).Trim();
		}
	}
}
