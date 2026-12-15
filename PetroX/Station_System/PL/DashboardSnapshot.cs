using System;
using System.Collections.Generic;
using System.Drawing;

namespace Station_System.PL
{
    /// <summary>Values read for one selected period. A null metric means unavailable.</summary>
    public sealed class DashboardSnapshot
    {
        public DateTime Date { get; set; }
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool Loaded { get; set; }
        public string Status { get; set; }
        public string Currency { get; set; }
        public DashboardMetric[] Metrics { get; set; }
        public List<DashboardDailySale> DailySales { get; set; }
        public List<DashboardFuelStock> FuelStocks { get; set; }
        public List<DashboardPump> Pumps { get; set; }
        public List<DashboardPayment> Payments { get; set; }
        public List<DashboardOperation> Operations { get; set; }
        public List<DashboardDebtAge> DebtAges { get; set; }
        // Null retains the legacy layout for injected/demo providers; a configured empty
        // list intentionally renders no items (including while access is being revoked).
        public List<DashboardConfiguredValue> ConfiguredItems { get; set; }

        public static DashboardSnapshot Empty(DateTime date, string status)
        {
            return new DashboardSnapshot
            {
                Date = date.Date,
                PeriodStart = date.Date,
                PeriodEnd = date.Date,
                Status = status,
                Currency = "",
                Metrics = new[]
                {
                    Metric("المبيعات", "", "بانتظار بيانات المبيعات", Color.FromArgb(20, 159, 121)),
                    Metric("تكلفة المبيعات", "", "بانتظار تكلفة المبيعات", Color.FromArgb(54, 133, 220)),
                    Metric("إجمالي المخزون", "", "القيمة المالية للمخزون", Color.FromArgb(220, 151, 35)),
                    Metric("مردود مبيعات", "", "قيمة قيود فواتير مرتجع المبيعات السالبة", Color.FromArgb(145, 103, 204)),
                    Metric("ديون العملاء والفواتير", "", "الأرصدة الخاصة بالعملاء", Color.FromArgb(222, 105, 92)),
                    Metric("مستحقات الموردين", "", "الأرصدة الدائنة للموردين", Color.FromArgb(211, 151, 36)),
                    Metric("اجمالي الإيرادات", "", "حسابات الإيرادات 4 باستثناء حساب المبيعات المحدد و432", Color.FromArgb(29, 165, 166)),
                    Metric("اجمالي المصروفات", "", "صافي حسابات المصروفات", Color.FromArgb(117, 121, 207))
                },
                DailySales = new List<DashboardDailySale>(),
                FuelStocks = new List<DashboardFuelStock>(),
                Pumps = new List<DashboardPump>(),
                Payments = new List<DashboardPayment>(),
                Operations = new List<DashboardOperation>(),
                DebtAges = new List<DashboardDebtAge>()
            };
        }

        private static DashboardMetric Metric(string title, string unit, string note, Color accent)
        {
            return new DashboardMetric { Title = title, Unit = unit, Note = note, Accent = accent };
        }
    }

    public sealed class DashboardMetric
    {
        public string Title { get; set; }
        public decimal? Value { get; set; }
        public string Unit { get; set; }
        public string Note { get; set; }
        public Color Accent { get; set; }
        public bool Experimental { get; set; }
    }

    public sealed class DashboardConfiguredValue
    {
        public DashboardItemDefinition Definition { get; set; }
        public decimal? Value { get; set; }
        public string Unit { get; set; } = "";
        public string Note { get; set; } = "";
        public List<DashboardValuePoint> Points { get; set; } = new List<DashboardValuePoint>();
    }

    public sealed class DashboardValuePoint
    {
        public string Label { get; set; } = "";
        public decimal? Value { get; set; }
        public decimal? Capacity { get; set; }
        public string Detail { get; set; } = "";
        public DateTime? Date { get; set; }
    }

    public sealed class DashboardDailySale
    {
        public DateTime Date { get; set; }
        public decimal Liters { get; set; }
        public decimal Amount { get; set; }
    }

    public sealed class DashboardFuelStock
    {
        public long TankId { get; set; }
        public string Name { get; set; }
        public string MaterialName { get; set; }
        public decimal Liters { get; set; }
        public decimal? Capacity { get; set; }
    }

    public sealed class DashboardPump
    {
        public string Name { get; set; }
        public string Fuel { get; set; }
        public string Status { get; set; }
        public decimal? Reading { get; set; }
    }

    public sealed class DashboardPayment
    {
        public string Name { get; set; }
        public decimal Amount { get; set; }
    }

    public sealed class DashboardOperation
    {
        public long ShiftId { get; set; }
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public DateTime? Date { get; set; }
        public string Status { get; set; }
    }

    public sealed class DashboardDebtAge
    {
        public string Name { get; set; }
        public decimal Amount { get; set; }
    }

    public static class DashboardShiftClock
    {
        public static bool IsOpen(long shiftId, TimeSpan time)
        {
            if (shiftId == 2) return time >= new TimeSpan(8, 0, 0) && time < new TimeSpan(17, 30, 0);
            if (shiftId == 3) return time >= new TimeSpan(17, 30, 0) || time < new TimeSpan(2, 0, 0);
            return false;
        }

        public static bool Update(IList<DashboardOperation> shifts, DateTime now)
        {
            if (shifts == null) return false;
            bool changed = false;
            foreach (var shift in shifts)
            {
                if (shift == null || shift.ShiftId <= 1) continue;
                string status = shift.ShiftId == 2 || shift.ShiftId == 3
                    ? (IsOpen(shift.ShiftId, now.TimeOfDay) ? "مفتوحة" : "مغلقة") : "غير محددة";
                string subtitle = shift.ShiftId == 2 ? "08:00 – 17:30" : shift.ShiftId == 3 ? "17:30 – 02:00" : "وقت الوردية غير محدد";
                DateTime? openedAt = shift.ShiftId == 2 ? now.Date.AddHours(8)
                    : shift.ShiftId == 3 ? now.Date.AddDays(now.TimeOfDay < new TimeSpan(2, 0, 0) ? -1 : 0).AddHours(17.5)
                    : (DateTime?)null;
                changed |= shift.Status != status || shift.Subtitle != subtitle || shift.Date != openedAt;
                shift.Status = status;
                shift.Subtitle = subtitle;
                shift.Date = openedAt;
            }
            return changed;
        }
    }
}
