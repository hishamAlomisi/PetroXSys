using System;
using System.Data;
using System.Data.SqlClient;

namespace Station_System.PL
{
    internal sealed class SalesReturnPayment
    {
        internal const string Cash = "نقد";
        internal const string Deferred = "آجل";
        internal bool IsCash { get; }
        internal long AccountId { get; }
        internal double Total { get; }

        internal SalesReturnPayment(bool cash, long accountId, double total)
        {
            if (accountId <= 0 || total <= 0 || double.IsInfinity(total) || double.IsNaN(total))
                throw new ArgumentException("تحقق من حساب الدفع وقيمة المرتجع.");
            IsCash = cash;
            AccountId = accountId;
            Total = total;
        }

        internal static string NormalizeType(string value)
        {
            string text = (value ?? "").Replace("ـ", "").Trim();
            if (text.StartsWith("نقد", StringComparison.Ordinal)) return Cash;
            if (text.StartsWith("آجل", StringComparison.Ordinal) || text.StartsWith("اجل", StringComparison.Ordinal)) return Deferred;
            return "";
        }

        // The legacy fields store paid and outstanding amounts respectively.
        // Keep both account references in sync without a second difference posting.
        internal string HeaderSql(bool isEdit) => isEdit ? @"
UPDATE dbo.tblStation_ReturnEntries SET billTotal=@returnTotal, payAmount=@paid, PaidAmount=@outstanding,
    currencyID=@currency, pushType=@paymentType, pushAccountID=@paymentAccount, note=@notes, deffAccountID=@paymentAccount
WHERE entryID=@EntryID;
" : @"
INSERT dbo.tblStation_ReturnEntries(entryID,billTotal,payAmount,PaidAmount,currencyID,pushType,pushAccountID,note,deffAccountID)
VALUES(@EntryID,@returnTotal,@paid,@outstanding,@currency,@paymentType,@paymentAccount,@notes,@paymentAccount);
SET @docID=CONVERT(varchar(20),SCOPE_IDENTITY());
";

        internal string CreditSql => @"
INSERT dbo.tblEntriesDetails(ParentID,Amount,CurrencyID,MCAmount,AccountID,Notes,CostCenterID,UserID,EnterTime)
VALUES(@EntryID,@returnTotal,@currency,@returnTotal*@rate,@paymentAccount,
    N'مقابل قيمة فاتورة مرتجع بيع رقم '+@docID+N' '+@notes,0,@user,@time);
";

        internal void Bind(SqlCommand command)
        {
            command.Parameters.Add("@paymentType", SqlDbType.NVarChar, 20).Value = IsCash ? Cash : Deferred;
            command.Parameters.Add("@paymentAccount", SqlDbType.BigInt).Value = AccountId;
            command.Parameters.Add("@returnTotal", SqlDbType.Float).Value = Total;
            command.Parameters.Add("@paid", SqlDbType.Float).Value = IsCash ? Total : 0;
            command.Parameters.Add("@outstanding", SqlDbType.Float).Value = IsCash ? 0 : Total;
        }
    }
}
