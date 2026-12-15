using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Station_System.PL
{
    internal sealed class TankCapacityCheck
    {
        private readonly Dictionary<long, (string Name, decimal Liters)> excess = new Dictionary<long, (string, decimal)>();
        private readonly Dictionary<long, (string Name, decimal Capacity, decimal Free, decimal Addition)> balanceDetails
            = new Dictionary<long, (string, decimal, decimal, decimal)>();

        internal void Record(long tankId, string name, decimal excessLiters)
        {
            if (excessLiters > 0m && (!excess.TryGetValue(tankId, out var previous) || excessLiters > previous.Liters))
                excess[tankId] = (name, excessLiters);
        }

        internal void RecordBalance(long tankId, string name, decimal capacity, decimal peak, decimal addition)
        {
            decimal excessLiters = peak + addition - capacity;
            if (excessLiters <= 0m) return;
            Record(tankId, name, excessLiters);
            balanceDetails[tankId] = (name, capacity, Math.Max(0m, capacity - peak), addition);
        }

        internal void RequireApproval(TankCapacityCheck approval)
        {
            foreach (var tank in excess)
                if (approval == null || !approval.excess.TryGetValue(tank.Key, out var allowed) || tank.Value.Liters > allowed.Liters ||
                    (balanceDetails.TryGetValue(tank.Key, out var details) &&
                        (!approval.balanceDetails.TryGetValue(tank.Key, out var approvedDetails) || !details.Equals(approvedDetails))))
                    throw new ConfirmationRequired(this);
        }

        private string WarningMessage()
        {
            if (balanceDetails.Count > 0)
                return "السعة المتاحة في الخزانات التالية لا تكفي لإتمام الموازنة (باللتر)." + Environment.NewLine +
                    string.Join(Environment.NewLine, balanceDetails.OrderBy(t => t.Key).Select(t =>
                        "«" + t.Value.Name + "»   السعة " + FormatLiters(t.Value.Capacity) +
                        "، المتاح " + FormatLiters(t.Value.Free) + "، الإضافة المطلوبة " + FormatLiters(t.Value.Addition))) +
                    Environment.NewLine + Environment.NewLine + "هل ترغب في متابعة موازنة الخزانات؟";

            return "سعة الخزان لا تكفي للكمية المراد إضافتها. أقصى زيادة عن السعة بحسب حركات الخزان (لتر)" + Environment.NewLine +
                string.Join(Environment.NewLine, excess.OrderBy(t => t.Key).Select(t =>
                    "«" + t.Value.Name + "»  " + dataAcess.DisplayNumbers.Format(t.Value.Liters, false, CultureInfo.CurrentCulture))) +
                Environment.NewLine + Environment.NewLine + "هل ترغب في متابعة حفظ التوزيع؟";
        }

        private static string FormatLiters(decimal liters) => liters.ToString("#,0.#########", CultureInfo.CurrentCulture);

        private sealed class ConfirmationRequired : InvalidOperationException
        {
            internal readonly TankCapacityCheck Check;

            internal ConfirmationRequired(TankCapacityCheck check)
                : base(check.WarningMessage())
            {
                Check = check;
            }
        }

        internal static T Save<T>(Control owner, Func<TankCapacityCheck, T> save)
        {
            return SaveAsync(owner, approval => Task.FromResult(save(approval))).GetAwaiter().GetResult();
        }

        internal static async Task<T> SaveAsync<T>(Control owner, Func<TankCapacityCheck, Task<T>> save)
        {
            TankCapacityCheck approval = null;
            while (true)
            {
                try { return await save(approval); }
                catch (ConfirmationRequired warning)
                {
                    // The attempted transaction is already rolled back. On Yes the next
                    // attempt rechecks the locked balances against these specific excesses.
                    if (owner.IsDisposed) return default(T);
                    if (!dataAcess.BranchPermissions.CanExceedTank)
                    {
                        MessageBox.Show(owner, "ليس لديك صلاحية تجاوز كميات الخزانات.", "الصلاحيات",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1,
                            MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                        return default(T);
                    }
                    if (MessageBox.Show(owner, warning.Message, "تجاوز سعة الخزان",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2,
                        MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign) != DialogResult.Yes)
                        return default(T);
                    approval = warning.Check;
                }
            }
        }
    }
}
