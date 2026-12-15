using System;
using System.Collections.Generic;
using System.Linq;

namespace Station_System.PL
{
	public sealed class DailySalesPaymentPlan
	{
		private decimal invoiceTotal;

		public decimal InvoiceTotal
		{
			get
			{
				return invoiceTotal;
			}
			set
			{
				invoiceTotal = Round(value);
			}
		}

		public List<DailySalesPaymentLine> Lines { get; private set; }

		public decimal CashTotal => Sum(DailySalesPaymentKind.Cash);

		public decimal BankTotal => Sum(DailySalesPaymentKind.Bank);

		public decimal CreditTotal => Sum(DailySalesPaymentKind.Credit);

		public decimal ReceiptTotal => Sum(DailySalesPaymentKind.Receipt);

		public decimal OtherTotal => Sum(DailySalesPaymentKind.Other);

		public decimal AllocatedTotal => Round(Lines.Where(l => l != null && l.Kind != DailySalesPaymentKind.Receipt).Sum(l => l.Amount));

		public decimal Remaining => Round(InvoiceTotal + ReceiptTotal - AllocatedTotal);

		private string BalanceError => Remaining == 0m ? string.Empty :
			"يجب أن يساوي مجموع المبالغ الموزعة إجمالي الفاتورة مضافًا إليه إجمالي القبوضات.";

		public DailySalesPaymentPlan()
		{
			Lines = new List<DailySalesPaymentLine>();
		}

		public DailySalesPaymentPlan(decimal invoiceTotal)
			: this()
		{
			InvoiceTotal = invoiceTotal;
		}

		public static decimal Round(decimal value)
		{
			return Math.Round(value, 4, MidpointRounding.AwayFromZero);
		}

		public DailySalesPaymentPlan Clone()
		{
			DailySalesPaymentPlan dailySalesPaymentPlan = new DailySalesPaymentPlan(InvoiceTotal);
			foreach (DailySalesPaymentLine line in Lines)
			{
				dailySalesPaymentPlan.Lines.Add(line?.Clone());
			}
			return dailySalesPaymentPlan;
		}

		public string Validate(IEnumerable<DailySalesPaymentAccount> accounts)
		{
			if (accounts == null)
			{
				return "دليل الحسابات غير متاح.";
			}
			var catalog = accounts.ToList();
			return Validate(DailySalesPaymentAccountCatalog.Filter(catalog, DailySalesPaymentKind.Cash),
				DailySalesPaymentAccountCatalog.Filter(catalog, DailySalesPaymentKind.Bank), catalog, catalog, catalog);
		}

		public string Validate(IEnumerable<DailySalesPaymentAccount> cash, IEnumerable<DailySalesPaymentAccount> bank,
			IEnumerable<DailySalesPaymentAccount> credit, IEnumerable<DailySalesPaymentAccount> generalAccounts)
		{
			return Validate(cash, bank, credit, generalAccounts, generalAccounts);
		}

		public string Validate(IEnumerable<DailySalesPaymentAccount> cash, IEnumerable<DailySalesPaymentAccount> bank,
			IEnumerable<DailySalesPaymentAccount> credit, IEnumerable<DailySalesPaymentAccount> receipts,
			IEnumerable<DailySalesPaymentAccount> other)
		{
			string text = ValidateAmounts();
			if (text.Length != 0)
			{
				return text;
			}
			var allowed = new Dictionary<DailySalesPaymentKind, Dictionary<long, DailySalesPaymentAccount>>
			{
				[DailySalesPaymentKind.Cash] = Index(cash),
				[DailySalesPaymentKind.Bank] = Index(bank),
				[DailySalesPaymentKind.Credit] = Index(credit),
				[DailySalesPaymentKind.Receipt] = Index(receipts),
				[DailySalesPaymentKind.Other] = Index(other)
			};

			foreach (DailySalesPaymentLine line in Lines)
			{
				if (!allowed[line.Kind].TryGetValue(line.AccountId, out var value) || !DailySalesPaymentAccountCatalog.IsPostingAccount(value))
				{
					return "اختر حساب\u064bا فرعي\u064bا صالح\u064bا لكل مبلغ من التبويب المناسب.";
				}
			}
			return BalanceError;
		}

		public List<DailySalesPaymentLine> GetAggregatedLines()
		{
			EnsureValidAmounts();
			return (from l in Lines
				group l by new { l.Kind, l.AccountId, l.Note, l.SuggestedPrefix } into g
				select new DailySalesPaymentLine(g.Key.AccountId, g.Sum(l => l.Amount), g.Key.Kind, g.Key.Note, g.Key.SuggestedPrefix)).ToList();
		}

		public Dictionary<long, decimal> GetPaymentTotalsByAccount()
		{
			EnsureValidAmounts();
			return (from l in Lines
				group l by l.AccountId).ToDictionary(g => g.Key, g => Round(g.Sum(l => l.Kind == DailySalesPaymentKind.Receipt ? -l.Amount : l.Amount)));
		}

		public List<DailySalesPaymentPosting> GetAccountingPostings()
		{
			EnsureValidAmounts();
			string error = BalanceError;
			if (error.Length > 0) throw new InvalidOperationException(error);
			return Lines.Select(line => new DailySalesPaymentPosting
			{
				AccountId = line.AccountId,
				Amount = line.Kind == DailySalesPaymentKind.Receipt ? line.Amount : -line.Amount,
				Kind = line.Kind,
				Note = line.Note,
				SuggestedPrefix = line.SuggestedPrefix
			}).ToList();
		}

		private decimal Sum(DailySalesPaymentKind kind)
		{
			return Round(Lines.Where((DailySalesPaymentLine l) => l != null && l.Kind == kind).Sum((DailySalesPaymentLine l) => l.Amount));
		}

		private string ValidateAmounts()
		{
			if (InvoiceTotal < 0m)
			{
				return "إجمالي الفاتورة لا يمكن أن يكون سالب\u064bا.";
			}
			foreach (DailySalesPaymentLine line in Lines)
			{
				if (line == null || line.AccountId <= 0)
				{
					return "حدد حساب\u064bا لكل مبلغ مدخل.";
				}
				if (!Enum.IsDefined(typeof(DailySalesPaymentKind), line.Kind))
				{
					return "نوع توزيع المبلغ غير صالح.";
				}
				if (line.Amount <= 0m)
				{
					return "يجب أن يكون كل مبلغ مدخل أكبر من صفر.";
				}
			}
			return string.Empty;
		}

		private void EnsureValidAmounts()
		{
			string text = ValidateAmounts();
			if (text.Length != 0)
			{
				throw new InvalidOperationException(text);
			}
		}

		private static Dictionary<long, DailySalesPaymentAccount> Index(IEnumerable<DailySalesPaymentAccount> accounts)
		{
			return (from a in accounts ?? Enumerable.Empty<DailySalesPaymentAccount>()
				where a != null
				group a by a.Id).ToDictionary((IGrouping<long, DailySalesPaymentAccount> g) => g.Key, (IGrouping<long, DailySalesPaymentAccount> g) => g.First());
		}
	}
}
