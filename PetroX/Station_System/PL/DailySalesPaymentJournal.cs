using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using dataAcess;

namespace Station_System.PL
{
	public static class DailySalesPaymentJournal
	{
		internal const string PaymentDetailsTable = "dbo.tblDailySalesPaymentDetails";
		private const int LegacyDifferenceKind = 3;

		private static readonly Lazy<string> PaymentSchema = new Lazy<string>(() =>
			DatabaseUpdate.ReadMigration("Accounting/005-daily-sales-payment-details.sql") + "\n" +
			DatabaseUpdate.ReadMigration("Accounting/011-daily-sales-receipts.sql"));

		internal static void EnsurePaymentSchema(SqlConnection connection, SqlTransaction transaction)
		{
			using var check = new SqlCommand("SELECT COL_LENGTH(N'dbo.tblDailySalesPaymentDetails',N'SuggestedPrefix')", connection, transaction);
			if (check.ExecuteScalar() != DBNull.Value) return;
			using var upgrade = new SqlCommand(PaymentSchema.Value, connection, transaction);
			upgrade.ExecuteNonQuery();
		}
		public const string CashPrefix = "مقابل تدفيع نقد لفاتورة بيع رقم ";

		public const string BankPrefix = "مقابل تدفيع محافظ وبنوك لفاتورة بيع رقم ";

		public const string CreditPrefix = "مقابل تدفيع آجل لفاتورة بيع رقم ";

		public const string DifferencePrefix = "مقابل فرق تدفيع لفاتورة بيع رقم ";

		public const string LegacyPaymentPrefix = "مقابل قيمة فاتورة بيع رقم ";

		public const string LegacyDifferencePrefix = "مقابل فارق في القيمة في فاتورة بيع رقم ";

		public static string ConcatSqlValues(object[] values)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in values)
			{
				IFormattable formattable = obj as IFormattable;
				stringBuilder.Append((formattable == null) ? Convert.ToString(obj, CultureInfo.CurrentCulture) : formattable.ToString(null, CultureInfo.InvariantCulture));
			}
			return stringBuilder.ToString();
		}

		public static string BuildSql(DailySalesPaymentPlan plan, long currencyId, decimal exchangeRate, string invoiceNote, long userId, DateTime entryTime)
		{
			if (plan == null)
			{
				throw new ArgumentNullException("plan");
			}
			if (currencyId <= 0 || userId <= 0 || exchangeRate <= 0m)
			{
				throw new ArgumentException("Invalid payment currency, exchange rate, or user.");
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (DailySalesPaymentPosting accountingPosting in plan.GetAccountingPostings())
			{
				string value2 = Number(accountingPosting.Amount);
				string lineNote = accountingPosting.Note ?? string.Empty;
				stringBuilder.Append("insert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@EntryID,convert(float,").Append(value2).Append("),")
					.Append(currencyId.ToString(CultureInfo.InvariantCulture))
					.Append(",convert(float,")
					.Append(value2)
					.Append(")*convert(float,")
					.Append(Number(exchangeRate))
					.Append("),")
					.Append(accountingPosting.AccountId.ToString(CultureInfo.InvariantCulture))
					.Append(",N'")
					.Append(Quote(MergeNotes(lineNote, invoiceNote)))
					.Append("',0,")
					.Append(userId.ToString(CultureInfo.InvariantCulture))
					.Append(",N'")
					.Append(entryTime.ToString("yyyy-MM-ddTHH:mm:ss.fff", CultureInfo.InvariantCulture))
					.Append("');\r\nINSERT INTO ").Append(PaymentDetailsTable)
					.Append(" (DetailID,PaymentKind,LineNote,SuggestedPrefix) VALUES (SCOPE_IDENTITY(),")
					.Append(((int)accountingPosting.Kind).ToString(CultureInfo.InvariantCulture))
					.Append(",N'").Append(Quote(lineNote)).Append("',")
					.Append(string.IsNullOrEmpty(accountingPosting.SuggestedPrefix) ? "NULL" :
						"N'" + Quote(accountingPosting.SuggestedPrefix) + "'").Append(");\r\n");
			}
			return stringBuilder.ToString();
		}

		internal static string BuildInvoicePostingsSql(decimal total, long currencyId, decimal exchangeRate,
			string description, long userId, DateTime entryTime)
		{
			string note = Quote(description);
			string rate = Number(exchangeRate);
			string time = entryTime.ToString("yyyy-MM-ddTHH:mm:ss.fff", CultureInfo.InvariantCulture);
			string Insert(string amount, string account) => FormattableString.Invariant(
				$"insert into tblEntriesDetails (ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime) values(@EntryID,{amount},{currencyId},({amount})*{rate},{account},N'{note}',0,{userId},N'{time}');\r\n");

			return "\r\nif(@buyPrice<>0)\r\nbegin\r\n" + Insert("@buyPrice", dataAcess.ConfiguredAccounts.IdText("InventoryAccountNumber")) + Insert("-@buyPrice", dataAcess.ConfiguredAccounts.IdText("CostOfSalesAccountNumber"))
				+ "end\r\n" + Insert("convert(float," + Number(total) + ")", "@saleAccountID");
		}

		public static DailySalesPaymentPlan Restore(decimal invoiceTotal, DataTable entries, IEnumerable<DailySalesPaymentAccount> accounts, string legacyPushType, long? differenceAccountId, string savedInvoiceNote = null, string invoiceNumber = null)
			=> RestoreWithDetails(invoiceTotal, entries, accounts, legacyPushType, savedInvoiceNote, invoiceNumber, null);

		internal static DailySalesPaymentPlan RestoreWithDetails(decimal invoiceTotal, DataTable entries,
			IEnumerable<DailySalesPaymentAccount> accounts, string legacyPushType, string savedInvoiceNote,
			string invoiceNumber, List<DataRow> paymentDetails)
		{
			if (entries == null)
			{
				throw new ArgumentNullException("entries");
			}
			var catalog = accounts.ToLookup(a => a.Id);
			var plan = new DailySalesPaymentPlan(invoiceTotal);
			bool tagged = entries.Columns.Contains("PaymentKind") && entries.AsEnumerable().Any(row => !row.IsNull("PaymentKind"));
			foreach (DataRow row in entries.Rows)
			{
				long accountId = Convert.ToInt64(row["AccountID"], CultureInfo.InvariantCulture);
				decimal signedAmount = Convert.ToDecimal(row["Amount"], CultureInfo.InvariantCulture);
				DailySalesPaymentKind kind;
				string note;
				string suggestedPrefix = string.Empty;
				if (tagged)
				{
					// Automatic sales and inventory postings on a tagged invoice have no allocation detail.
					if (row.IsNull("PaymentKind")) continue;
					int savedKind = Convert.ToInt32(row["PaymentKind"], CultureInfo.InvariantCulture);
					kind = savedKind == LegacyDifferenceKind ? DifferenceKind(signedAmount) : (DailySalesPaymentKind)savedKind;
					if (!Enum.IsDefined(typeof(DailySalesPaymentKind), kind))
						throw new InvalidOperationException("نوع التدفيع المحفوظ غير صالح.");
					note = Convert.ToString(row["LineNote"], CultureInfo.InvariantCulture);
					if (entries.Columns.Contains("SuggestedPrefix"))
						suggestedPrefix = Convert.ToString(row["SuggestedPrefix"], CultureInfo.InvariantCulture);
				}
				else
				{
					if (signedAmount == 0m) continue;
					string text = Convert.ToString(row["Notes"], CultureInfo.InvariantCulture).TrimStart();
					string prefix;
					if (text.StartsWith(CashPrefix, StringComparison.Ordinal)) { kind = DailySalesPaymentKind.Cash; prefix = CashPrefix; }
					else if (text.StartsWith(BankPrefix, StringComparison.Ordinal)) { kind = DailySalesPaymentKind.Bank; prefix = BankPrefix; }
					else if (text.StartsWith(CreditPrefix, StringComparison.Ordinal)) { kind = DailySalesPaymentKind.Credit; prefix = CreditPrefix; }
					else if (text.StartsWith(DifferencePrefix, StringComparison.Ordinal)) { kind = DifferenceKind(signedAmount); prefix = DifferencePrefix; }
					else if (text.StartsWith(LegacyDifferencePrefix, StringComparison.Ordinal)) { kind = DifferenceKind(signedAmount); prefix = LegacyDifferencePrefix; }
					else if (text.StartsWith(LegacyPaymentPrefix, StringComparison.Ordinal)) { kind = InferKind(catalog[accountId].FirstOrDefault(), legacyPushType); prefix = LegacyPaymentPrefix; }
					else continue;
					note = RestoreLineNote(text, prefix, savedInvoiceNote, invoiceNumber);
				}
				decimal amount = kind == DailySalesPaymentKind.Receipt ? signedAmount : -signedAmount;
				if (amount <= 0m) throw new InvalidOperationException("إشارة مبلغ التدفيع المحفوظ غير صالحة.");
				plan.Lines.Add(new DailySalesPaymentLine(accountId, amount, kind, note, suggestedPrefix));
				paymentDetails?.Add(row);
			}
			if (plan.Remaining != 0m)
				throw new InvalidOperationException("قيود التدفيع المحفوظة لا تطابق إجمالي الفاتورة والقبوضات.");
			return plan;
		}

		private static DailySalesPaymentKind DifferenceKind(decimal signedAmount) =>
			signedAmount > 0m ? DailySalesPaymentKind.Receipt : DailySalesPaymentKind.Other;

		public static string MergeNotes(string invoiceNote, string lineNote)
		{
			string original = (invoiceNote ?? string.Empty).Trim();
			string added = (lineNote ?? string.Empty).Trim();
			return original.Length == 0 ? added : (added.Length == 0 ? original : original + " " + added);
		}

		private static string RestoreLineNote(string savedNote, string paymentPrefix, string savedInvoiceNote, string invoiceNumber)
		{
			if (invoiceNumber == null)
			{
				return string.Empty;
			}
			string prefix = paymentPrefix + invoiceNumber.Trim();
			string original = (savedInvoiceNote ?? string.Empty).Trim();
			if ((paymentPrefix == LegacyPaymentPrefix || paymentPrefix == LegacyDifferencePrefix) && original.Length > 0
				&& string.Equals(savedNote.TrimEnd(), prefix + original, StringComparison.Ordinal))
			{
				return string.Empty;
			}
			if (!HasInvoicePrefix(savedNote, paymentPrefix, invoiceNumber))
			{
				throw new InvalidOperationException("بيان الدفع المحفوظ لا يطابق رقم الفاتورة؛ لم يتم تنفيذ الحفظ.");
			}
			string remainder = savedNote.Substring(prefix.Length).Trim();
			if (original.Length > 0 && remainder.StartsWith(original, StringComparison.Ordinal) && (remainder.Length == original.Length || char.IsWhiteSpace(remainder[original.Length])))
			{
				remainder = remainder.Substring(original.Length).Trim();
			}
			return remainder;
		}

		private static bool HasInvoicePrefix(string savedNote, string paymentPrefix, string invoiceNumber)
		{
			if (invoiceNumber == null) return false;
			string prefix = paymentPrefix + invoiceNumber.Trim();
			return savedNote.StartsWith(prefix, StringComparison.Ordinal) &&
				(savedNote.Length == prefix.Length || char.IsWhiteSpace(savedNote[prefix.Length]));
		}

		public static DailySalesPaymentKind InferKind(DailySalesPaymentAccount account, string pushType)
		{
			if ((pushType ?? string.Empty).Contains("آجل") || (pushType ?? string.Empty).Contains("أجل"))
			{
				return DailySalesPaymentKind.Credit;
			}
			if (DailySalesPaymentAccountCatalog.IsAllowed(account, DailySalesPaymentKind.Cash))
			{
				return DailySalesPaymentKind.Cash;
			}
			if (DailySalesPaymentAccountCatalog.IsAllowed(account, DailySalesPaymentKind.Bank))
			{
				return DailySalesPaymentKind.Bank;
			}
			return DailySalesPaymentKind.Credit;
		}

		private static string Number(decimal value)
		{
			return value.ToString("0.############################", CultureInfo.InvariantCulture);
		}

		private static string Quote(string value)
		{
			return (value ?? string.Empty).Replace("'", "''");
		}
	}
}
