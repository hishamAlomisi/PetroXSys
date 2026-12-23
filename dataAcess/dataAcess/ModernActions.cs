using System;
using System.Collections.Generic;

namespace dataAcess
{
    // Shared actions keep the same meaning across voucher types, with grants scoped to each screen.
    public static class ModernActions
    {
        private const string Edit = "Add=إضافة|Edit=تعديل";
        private const string Manage = Edit + "|Delete=حذف";
        private const string Voucher = Manage + "|Print=طباعة";
        private const string Multiple = "New=جديد|" + Manage + "|Post=ترحيل|Unpost=إلغاء الترحيل|Print=طباعة السند" +
            "|AddDetail=إضافة صف|EditDetail=تعديل صف|DeleteDetail=حذف صف";
        private const string Invoice = "New=جديد|Add=حفظ الفاتورة|Edit=تعديل|Cancel=إلغاء الفاتورة|Print=طباعة";

        public static readonly Dictionary<string, string> ByScreen = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["frmMultiReceipt"] = Multiple,
            ["frmMultiSpending"] = Multiple,
            ["frmBranchJournal"] = Voucher,
            ["frmBranchReceiving"] = Voucher,
            ["frmBranchSpending"] = Voucher,
            ["frmRecivingFound"] = Voucher,
            ["frmSpending"] = Voucher,
            ["frmSimpleTies"] = Voucher,
            ["frmBuyCurrencies"] = Voucher,
            ["frmSellCurrencies"] = Voucher,
            ["frmIncomMaterials"] = Voucher,
            ["frmDailySalse3"] = Invoice + "|PaymentReport=تقرير التدفيع|PrintPaymentReport=طباعة تقرير التدفيع" +
                "|EditPrice=تعديل السعر|SelectWorker=اختيار العامل",
            ["frmReturnsMaterials"] = Invoice,
            ["frm_UserBranches"] = Manage + "|Cancel=إلغاء",
            ["frm_BranchDirectory"] = Edit + "|Cancel=إلغاء",
            ["frmAccountsReports"] = "RefreshAll=تحديث كشف كافة الحسابات|PrintAll=طباعة الكل لكافة الحسابات" +
                "|PrintSelected=طباعة المحدد لكافة الحسابات|RefreshAccount=تحديث كشف حساب واحد" +
                "|PrintAccount=طباعة كشف الحساب|PrintAccountSelected=طباعة المحدد من كشف الحساب" +
                "|EditDocument=تعديل المستند|Match=مطابقة|Unmatch=إلغاء المطابقة"
        };
    }
}
