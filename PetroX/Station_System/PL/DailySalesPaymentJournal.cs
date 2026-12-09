using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Station_System.PL
{
	public static class DailySalesPaymentJournal
	{
		internal const string PaymentDetailsTable = "dbo.tblDailySalesPaymentDetails";
		private const string EnsurePaymentDetailsSql = @"
IF OBJECT_ID(N'dbo.tblDailySalesPaymentDetails', N'U') IS NULL
CREATE TABLE dbo.tblDailySalesPaymentDetails (
    DetailID bigint NOT NULL PRIMARY KEY REFERENCES dbo.tblEntriesDetails(ID) ON DELETE CASCADE,
    PaymentKind tinyint NOT NULL CHECK (PaymentKind BETWEEN 0 AND 3),
    LineNote nvarchar(max) NOT NULL);
";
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
			stringBuilder.Append(EnsurePaymentDetailsSql);
			foreach (DailySalesPaymentPosting accountingPosting in plan.GetAccountingPostings())
			{
				string value2 = Number(accountingPosting.Amount);
				string lineNote = (accountingPosting.Note ?? string.Empty).Trim();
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
					.Append(" (DetailID,PaymentKind,LineNote) VALUES (SCOPE_IDENTITY(),")
					.Append(accountingPosting.IsDifference ? "3" : ((int)accountingPosting.Kind.Value).ToString(CultureInfo.InvariantCulture))
					.Append(",N'").Append(Quote(lineNote)).Append("');\r\n");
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

			return "\r\nif(@buyPrice<>0)\r\nbegin\r\n" + Insert("@buyPrice", "194") + Insert("-@buyPrice", "179")
				+ "end\r\n" + Insert("convert(float," + Number(total) + ")", "@saleAccountID");
		}

		public static DailySalesPaymentPlan Restore(decimal invoiceTotal, DataTable entries, IEnumerable<DailySalesPaymentAccount> accounts, string legacyPushType, long? differenceAccountId, string savedInvoiceNote = null, string invoiceNumber = null)
		{
			if (entries == null)
			{
				throw new ArgumentNullException("entries");
			}
			Dictionary<long, DailySalesPaymentAccount> dictionary = (from a in accounts
				group a by a.Id).ToDictionary((IGrouping<long, DailySalesPaymentAccount> g) => g.Key, (IGrouping<long, DailySalesPaymentAccount> g) => g.First());
			DailySalesPaymentPlan dailySalesPaymentPlan = new DailySalesPaymentPlan(invoiceTotal)
			{
				DifferenceAccountId = differenceAccountId
			};
			decimal num = default(decimal);
			HashSet<long> hashSet = new HashSet<long>();
			foreach (DataRow row in entries.Rows)
			{
				string text = Convert.ToString(row["Notes"], CultureInfo.InvariantCulture).TrimStart();
				long num2 = Convert.ToInt64(row["AccountID"], CultureInfo.InvariantCulture);
				decimal num3 = Convert.ToDecimal(row["Amount"], CultureInfo.InvariantCulture);
				if (entries.Columns.Contains("PaymentKind") && !row.IsNull("PaymentKind"))
				{
					int savedKind = Convert.ToInt32(row["PaymentKind"], CultureInfo.InvariantCulture);
					string lineNote = Convert.ToString(row["LineNote"], CultureInfo.InvariantCulture);
					if (savedKind == 3)
					{
						dailySalesPaymentPlan.DifferenceAccountId = num2;
						dailySalesPaymentPlan.ShortageDescription = lineNote;
						hashSet.Add(num2);
						num += num3;
					}
					else if (num3 < 0m)
						dailySalesPaymentPlan.Lines.Add(new DailySalesPaymentLine(num2, -num3, (DailySalesPaymentKind)savedKind, lineNote));
					else
						throw new InvalidOperationException("إشارة مبلغ التدفيع المحفوظ غير صالحة.");
					continue;
				}
				bool isModernDifference = text.StartsWith(DifferencePrefix, StringComparison.Ordinal);
				if (isModernDifference || text.StartsWith(LegacyDifferencePrefix, StringComparison.Ordinal))
				{
					if (num3 != 0m)
					{
						dailySalesPaymentPlan.DifferenceAccountId = num2;
						hashSet.Add(num2);
						num += num3;
						if (isModernDifference && num3 < 0m && dailySalesPaymentPlan.ShortageDescription.Length == 0 &&
							HasInvoicePrefix(text, DifferencePrefix, invoiceNumber))
							dailySalesPaymentPlan.ShortageDescription = RestoreLineNote(text, DifferencePrefix, savedInvoiceNote, invoiceNumber);
					}
					continue;
				}
				DailySalesPaymentKind kind;
				string paymentPrefix;
				if (text.StartsWith("مقابل تدفيع نقد لفاتورة بيع رقم ", StringComparison.Ordinal))
				{
					kind = DailySalesPaymentKind.Cash;
					paymentPrefix = CashPrefix;
				}
				else if (text.StartsWith("مقابل تدفيع محافظ وبنوك لفاتورة بيع رقم ", StringComparison.Ordinal))
				{
					kind = DailySalesPaymentKind.Bank;
					paymentPrefix = BankPrefix;
				}
				else if (text.StartsWith("مقابل تدفيع آجل لفاتورة بيع رقم ", StringComparison.Ordinal))
				{
					kind = DailySalesPaymentKind.Credit;
					paymentPrefix = CreditPrefix;
				}
				else
				{
					if (!text.StartsWith("مقابل قيمة فاتورة بيع رقم ", StringComparison.Ordinal))
					{
						continue;
					}
					dictionary.TryGetValue(num2, out var value);
					kind = InferKind(value, legacyPushType);
					paymentPrefix = LegacyPaymentPrefix;
				}
				if (!(num3 == 0m))
				{
					if (num3 > 0m)
					{
						throw new InvalidOperationException("يوجد قيد دفع قديم بعكس الإشارة المتوقعة؛ لا يمكن تجاهله عند تعديل الفاتورة.");
					}
					dailySalesPaymentPlan.Lines.Add(new DailySalesPaymentLine(num2, -num3, kind, RestoreLineNote(text, paymentPrefix, savedInvoiceNote, invoiceNumber)));
				}
			}
			if (hashSet.Count > 1)
			{
				throw new InvalidOperationException("الفاتورة تحتوي على أكثر من حساب فرق؛ لا يمكن اختزال هذه القيود إلى حساب واحد.");
			}
			if (DailySalesPaymentPlan.Round(dailySalesPaymentPlan.Remaining + num) != 0m)
			{
				throw new InvalidOperationException("قيود الدفع والفرق المحفوظة لا تطابق إجمالي الفاتورة؛ لم يتم تعديلها أو تنفيذ الحفظ.");
			}
			if (dailySalesPaymentPlan.Remaining <= 0m) dailySalesPaymentPlan.ShortageDescription = string.Empty;
			return dailySalesPaymentPlan;
		}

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
			if (paymentPrefix == LegacyPaymentPrefix && original.Length > 0 && string.Equals(savedNote.TrimEnd(), prefix + original, StringComparison.Ordinal))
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
			if (account != null && account.ParentNumber == "1211")
			{
				return DailySalesPaymentKind.Cash;
			}
			if (account != null && (account.ParentNumber == "1212" || account.ParentNumber == "1213"))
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
