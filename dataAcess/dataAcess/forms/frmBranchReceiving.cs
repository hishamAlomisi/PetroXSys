using System;
using System.Data;

namespace dataAcess.forms
{
    internal static class BranchReceivingStore
    {
        internal const string Document = "سند قبض بين الفروع";
        internal static DataTable Branches() => BranchVoucherStore.Receiving.Branches();
        internal static DataTable Accounts(long target) => BranchVoucherStore.Receiving.Accounts(target);
        internal static string SearchQuery(bool userOnly) => BranchVoucherStore.Receiving.SearchQuery(userOnly);
        internal static DataTable Load(DateTime? date, bool userOnly, long? entry = null) => BranchVoucherStore.Receiving.Load(date, userOnly, entry);
        internal static long Save(DataRow expected, BranchSpendingValues values, Func<string,bool> confirmCeiling = null) => BranchVoucherStore.Receiving.Save(expected, values, confirmCeiling);
    }

    public sealed class frmBranchReceiving : BranchVoucherForm
    {
        public frmBranchReceiving() : this(true) { }
        internal frmBranchReceiving(bool initializeData) : base(initializeData, true) { }
    }
}
