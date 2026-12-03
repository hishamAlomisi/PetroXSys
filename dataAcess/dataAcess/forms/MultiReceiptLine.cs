using System;
using System.ComponentModel;

namespace dataAcess.forms
{
    public sealed class ReceiptCurrency
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public decimal Rate { get; set; }
    }

    public sealed class MultiReceiptLine : INotifyPropertyChanged
    {
        public long ID { get; set; }
        public long EntryID { get; set; }
        public long DebitDetailID { get; set; }
        public long CreditDetailID { get; set; }
        public byte[] Version { get; set; }
        public DateTime? EnterTime { get; set; }
        public long UserID { get; set; }
        public bool Dirty { get; private set; }
        public bool AccountCurrencyEdited { get; private set; }
        private bool calculating, loading;
        private decimal? amount, rate, accountAmount, accountRate;
        private long currencyID, accountCurrencyID, accountID;
        private string notes = "";
        public Func<long, decimal> CurrencyRate { get; set; }
        public event PropertyChangedEventHandler PropertyChanged;
        public decimal? Amount { get => amount; set => Change(ref amount,value,nameof(Amount)); }
        public decimal? Rate { get => rate; set => Change(ref rate,value,nameof(Rate)); }
        public decimal? AccountAmount { get => accountAmount; set => Change(ref accountAmount,value,nameof(AccountAmount)); }
        public decimal? AccountRate { get => accountRate; set => Change(ref accountRate,value,nameof(AccountRate)); }
        public string Notes { get => notes; set { if(notes==value)return; notes=value ?? ""; Changed(nameof(Notes)); } }
        public long AccountID { get => accountID; set { if(accountID==value)return; accountID=value; Changed(nameof(AccountID)); } }
        public long CurrencyID
        {
            get => currencyID;
            set
            {
                if(currencyID==value)return;
                currencyID=value; Changed(nameof(CurrencyID));
                if(loading)return;
                Rate=CurrencyRate?.Invoke(value);
                if(ID==0 && !AccountCurrencyEdited)
                {
                    bool previous=loading; loading=true; AccountCurrencyID=value; loading=previous;
                    AccountRate=CurrencyRate?.Invoke(value);
                }
            }
        }
        public long AccountCurrencyID
        {
            get => accountCurrencyID;
            set
            {
                if(accountCurrencyID==value)return;
                accountCurrencyID=value; Changed(nameof(AccountCurrencyID));
                if(loading)return;
                AccountCurrencyEdited=true;
                AccountRate=CurrencyRate?.Invoke(value);
            }
        }
        private void Changed(string property)
        {
            if(!loading) Dirty=true;
            PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(property));
        }
        private void Change(ref decimal? field,decimal? value,string property)
        {
            if(field==value)return;
            field=value; Changed(property);
            if(loading || calculating)return;
            calculating=true;
            try
            {
                if(property==nameof(AccountAmount))
                {
                    if(accountAmount.HasValue && accountRate>0)
                    {
                        if(amount>0) Rate=Round(accountAmount.Value*accountRate.Value/amount.Value);
                        else if(rate>0) Amount=Round(accountAmount.Value*accountRate.Value/rate.Value);
                    }
                }
                else AccountAmount=amount.HasValue && rate>0 && accountRate>0 ?
                    (decimal?)Round(amount.Value*rate.Value/accountRate.Value) : null;
            }
            catch(OverflowException) { AccountAmount=null; }
            finally { calculating=false; }
        }
        private static decimal Round(decimal value) => Math.Round(value,10,MidpointRounding.AwayFromZero);
        public bool HasInput => Amount.HasValue || AccountAmount.HasValue || AccountID>0 || !string.IsNullOrWhiteSpace(Notes);
        public string Validate()
        {
            if(!(Amount>0)) return "أدخل مبلغاً أكبر من صفر.";
            if(CurrencyID<=0 || AccountCurrencyID<=0) return "اختر العملة وعملة الحساب.";
            if(!(Rate>0) || !(AccountRate>0))return "يجب أن يكون سعرا الصرف أكبر من صفر.";
            if(!(AccountAmount>0))return "أدخل مبلغ الحساب.";
            if(AccountID<=0)return "اختر الحساب من نتائج البحث.";
            if(Notes.Length>1500)return "البيان أطول من الحد المسموح (1500 حرف).";
            try
            {
                if(Math.Round(Amount.Value*Rate.Value,8,MidpointRounding.AwayFromZero)!=
                   Math.Round(AccountAmount.Value*AccountRate.Value,8,MidpointRounding.AwayFromZero))
                    return "لا يمكن الحفظ: المبلغ × سعر الصرف لا يساوي مبلغ الحساب × سعر صرف عملة الحساب.";
                foreach(decimal value in new[]{Amount.Value,Rate.Value,AccountAmount.Value,AccountRate.Value})
                    if(value>=1000000000000000000m || value!=Round(value)) return "القيمة تتجاوز دقة التخزين المسموحة (10 منازل عشرية).";
            }
            catch(OverflowException){return "قيمة المبلغ أو سعر الصرف كبيرة جداً.";}
            return null;
        }
        public void Restore(decimal savedAmount,long currency,decimal savedRate,decimal savedAccountAmount,long accountCurrency,
            decimal savedAccountRate,long account,string savedNotes)
        {
            loading=true;
            try { Amount=savedAmount; CurrencyID=currency; Rate=savedRate; AccountAmount=savedAccountAmount;
                AccountCurrencyID=accountCurrency; AccountRate=savedAccountRate; AccountID=account; Notes=savedNotes; }
            finally { loading=false; Dirty=false; AccountCurrencyEdited=ID>0; }
        }
        public void MarkSaved() { Dirty=false; AccountCurrencyEdited=true; PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(EnterTime))); }
    }
}
