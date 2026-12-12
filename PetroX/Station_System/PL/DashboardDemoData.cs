using dataAcess;
using System;
using System.Drawing;

namespace Station_System.PL
{
    // Isolated sample provider. Replace this call with the approved metric sources later.
    public static class DashboardDemoData
    {
        public static readonly DateTime FirstDate = DateTime.Today.AddYears(-1);
        public static readonly DateTime LastDate = DateTime.Today;
        private static readonly int[] weekly = { 389, 916, 1050, 653, 782, 1270, 513 };
        private static decimal Factor(DateTime date)
        {
            int age = (int)(LastDate - date.Date).TotalDays;
            return age == 0 ? 1m : .82m + (age * 19 % 37) / 100m;
        }
        public static DashboardSnapshot Load(DashboardPeriod period)
        {
            if (period.Start > period.End) throw new ArgumentException("Invalid date range.");
            DateTime start = period.Start < FirstDate ? FirstDate : period.Start;
            DateTime end = period.End > LastDate ? LastDate : period.End;
            var s = DashboardSnapshot.Empty(period.End, "بيانات تجريبية • " + period.Caption);
            s.Loaded = true; s.UpdatedAt = DateTime.Now; s.Currency = "ر.ي";
            string span = period.Kind == DashboardPeriodKind.Day ? "اليوم" : "الفترة";
            s.Metrics = new[] {
                Metric("مبيعات " + span, 0, "ر.ي • نمو 5.46%", "زيادة مقارنة بالفترة السابقة", Color.FromArgb(0,221,145)),
                Metric("قيمة المبيعات", 0, "ر.ي • القيمة الإجمالية", "زيادة 5.1% عن نفس الفترة", Color.FromArgb(19,180,255)),
                Metric("مخزون الحاويات", 68, "من السعة 85,000 لتر", "خزان ديزل 2 بلغ الحد الأدنى", Color.FromArgb(255,184,29)),
                Metric("تذاكر الخدمة", 10, "تذاكر خدمة عاجلة (12)", "مفتوحة: 10 • مغلقة: 0", Color.FromArgb(199,127,246)),
                Metric("ديون العملاء والفواتير", 3450000, "ر.ي • إجمالي الذمم", "450,000 ر.ي متأخرة السداد", Color.FromArgb(255,100,99)),
                Metric("مستحقات الموردين", 5200000, "ر.ي • مشتريات وطلبات توريد", "موعد الاستحقاق خلال 4 أيام", Color.FromArgb(255,194,39)),
                Metric("مطابقة العدادات " + span, 0, "تم إغلاق كل القضايا المسموح بها", "نسبة مطابقة 99%", Color.FromArgb(0,217,178)),
                Metric("المصروفات " + span, 0, "ر.ي • صيانة وعمليات وتشغيل", "سندات صرف مرحّلة", Color.FromArgb(255,188,32))
            };
            if (start > end)
            {
                s.Status += " • لا توجد بيانات في الفترة المحددة";
                foreach (var metric in s.Metrics) { metric.Value = 0; metric.Note = "لا توجد بيانات للفترة"; }
                return s;
            }
            decimal totalFactor = 0; int matches = 0;
            for (DateTime day = start; day <= end; day = day.AddDays(1)) { totalFactor += Factor(day); matches += day == LastDate ? 18 : 14 + ((LastDate - day).Days % 9); }
            s.Metrics[0].Value = Math.Round(1285000m * totalFactor);
            s.Metrics[1].Value = Math.Round(940200m * totalFactor);
            s.Metrics[6].Value = matches;
            s.Metrics[7].Value = Math.Round(64500m * totalFactor);
            for (int i = 6; i >= 0; i--)
            {
                DateTime day = end.AddDays(-i);
                s.DailySales.Add(new DashboardDailySale { Date = day, Liters = day < FirstDate ? 0 : weekly[(int)day.DayOfWeek == 6 ? 0 : (int)day.DayOfWeek + 1], Amount = day < FirstDate ? 0 : 1285000m * Factor(day) });
            }
            s.FuelStocks.Add(new DashboardFuelStock { Name = "خزان 95", Liters = 37000, Capacity = 50000 });
            s.FuelStocks.Add(new DashboardFuelStock { Name = "خزان 91", Liters = 27500, Capacity = 50000 });
            s.FuelStocks.Add(new DashboardFuelStock { Name = "خزان 1", Liters = 6000, Capacity = 50000 });
            s.FuelStocks.Add(new DashboardFuelStock { Name = "خزان 2", Liters = 44000, Capacity = 50000 });
            s.Pumps.Add(new DashboardPump { Name = "المضخة 1 (خزان 5)", Fuel = "", Status = "نشط • ضخ جاري", Reading = 34.5m });
            s.Pumps.Add(new DashboardPump { Name = "المضخة 2 (خزان 9)", Fuel = "", Status = "متوقف • انتظار", Reading = 0 });
            s.Pumps.Add(new DashboardPump { Name = "المضخة 3 (خزان 1)", Fuel = "", Status = "متوقف • صيانة", Reading = 0 });
            s.Pumps.Add(new DashboardPump { Name = "المضخة 4 (خزان 2)", Fuel = "", Status = "نشط • ضخ جاري", Reading = 28.1m });
            decimal sales = s.Metrics[0].Value.Value;
            s.Payments.Add(new DashboardPayment { Name = "نقدي", Amount = sales * .72m });
            s.Payments.Add(new DashboardPayment { Name = "بطاقات مصرفية", Amount = sales * .18m });
            s.Payments.Add(new DashboardPayment { Name = "محافظ إلكترونية", Amount = sales * .10m });
            s.Operations.Add(new DashboardOperation { Title = "(A) وردية النهار", Subtitle = "م. عصام قاسم", Date = end.AddHours(8), Status = "مفتوحة" });
            s.Operations.Add(new DashboardOperation { Title = "(B) وردية المساء", Subtitle = "عادل سيف", Date = end.AddHours(16), Status = "قيد الإجراء" });
            s.Operations.Add(new DashboardOperation { Title = "(C) وردية الليل", Subtitle = "نبيل أحمد", Date = end, Status = "مغلقة" });
            s.DebtAges.Add(new DashboardDebtAge { Name = "1 - 30 يوم", Amount = 1850000 });
            s.DebtAges.Add(new DashboardDebtAge { Name = "31 - 60 يوم", Amount = 1150000 });
            s.DebtAges.Add(new DashboardDebtAge { Name = "أكثر من 60 يوم", Amount = 450000 });
            s.Status += " • متاحة من " + BusinessDate.Display(FirstDate) + " إلى " + BusinessDate.Display(LastDate);
            return s;
        }
        private static DashboardMetric Metric(string title, decimal value, string unit, string note, Color color)
        { return new DashboardMetric { Title = title, Value = value, Unit = unit, Note = note, Accent = color }; }
    }
}
