using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Threading;
using dataAcess;

namespace Station_System.PL
{
    /// <summary>Read-only dashboard sources. Every refresh owns its connection and period.</summary>
    public static partial class DashboardRepository
    {
        private const int QueryTimeout = 90;
        private const string CustomerPrefix = "123";

        public static DashboardSnapshot Load(DateTime date)
        {
            return Load(new DashboardPeriod { Kind = DashboardPeriodKind.Day, Date = date.Date, From = date.Date, To = date.Date });
        }

        public static DashboardSnapshot Load(DashboardPeriod period)
        {
            return Load(period, CancellationToken.None);
        }

        public static DashboardSnapshot Load(DashboardPeriod period, CancellationToken cancellationToken)
        {
            return LoadConfigured(period, cancellationToken);
        }
        private static DashboardSnapshot Unavailable(DashboardSnapshot result, string status)
        {
            result.Status = status;
            return result;
        }

        private static void ReadFinancial(QueryContext context, DashboardSnapshot result, bool salesAllowed, bool stockAllowed, bool cashAllowed, bool accountsAllowed)
        {
            // Card signs are applied to the direct SQL amount, never to a previously inverted balance.
            // Keep the previous balance convention separately for liquidity and debt-age charts.
            // The account's real ID joins the movement; AccountNumber chooses the account hierarchy.
            DataTable balances = context.Read(@"SELECT v.AccountID,LTRIM(RTRIM(a.AccountNumber)) AS AccountNumber,
                CASE WHEN DATEDIFF(day,v.theDate,@asOf)<=30 THEN 0 WHEN DATEDIFF(day,v.theDate,@asOf)<=60 THEN 1 ELSE 2 END AS AgeBand,
                -SUM(CONVERT(decimal(28,8),v.exchangeAmount)) AS Balance,
                SUM(CASE WHEN v.exchangeAmount<0 AND v.docType=N'فاتورة مرتجع مبيعات'
                    THEN CONVERT(decimal(28,8),v.exchangeAmount) ELSE 0 END) AS NegativeSalesReturns
                FROM dbo.vewMain2 v INNER JOIN dbo.tblAccounts a ON a.ID=v.AccountID
                WHERE (a.AccountNumber LIKE '121%' OR a.AccountNumber LIKE '123%' OR a.AccountNumber LIKE '3%' OR a.AccountNumber LIKE '4%'
                    OR (v.exchangeAmount<0 AND v.docType=N'فاتورة مرتجع مبيعات'))"
                + (context.PeriodFilter("v.theDate") + AccountVisibility.And("v.AccountID")) + @"
                GROUP BY v.AccountID,LTRIM(RTRIM(a.AccountNumber)),
                CASE WHEN DATEDIFF(day,v.theDate,@asOf)<=30 THEN 0 WHEN DATEDIFF(day,v.theDate,@asOf)<=60 THEN 1 ELSE 2 END");
            var rows = balances.Rows.Cast<DataRow>().ToList();
            Dictionary<int, decimal> directAmounts = ReadDirectCardAmounts(context, salesAllowed, accountsAllowed);
            if (salesAllowed)
            {
                SetMetric(result, 0, directAmounts[0], "ناتج استعلام المبيعات • الحساب المحدد في التهيئة");
                SetMetric(result, 1, -directAmounts[1], "تكلفة المبيعات • الحساب المحدد في التهيئة • عكس إشارة ناتج الاستعلام");
                SetMetric(result, 3, -rows.Sum(r => Number(r["NegativeSalesReturns"])), "فواتير مرتجع المبيعات • القيود السالبة فقط");
            }
            if (stockAllowed)
                SetMetric(result, 2, -rows.Where(r => Code(r).StartsWith("1237", StringComparison.Ordinal)).Sum(r => Number(r["Balance"])), "قيمة المخزون في حسابات 1237");
            if (accountsAllowed)
            {
                var customers = rows.Where(r => IsCustomer(Code(r))).ToList();
                SetMetric(result, 4, -directAmounts[4], "حسابات 123 باستثناء 1238 و1237 و1233 • عكس إشارة ناتج الاستعلام");
                SetMetric(result, 5, directAmounts[5], "ناتج استعلام حسابات الموردين 1238");
                SetMetric(result, 6, directAmounts[6], context.IncludeAllRevenueExpenses
                    ? "جميع حسابات الإيرادات 4" : "حسابات الإيرادات 4 باستثناء حساب المبيعات المحدد و432");
                SetMetric(result, 7, -directAmounts[7],
                    context.IncludeAllRevenueExpenses ? "جميع حسابات المصروفات 3 • عكس إشارة ناتج الاستعلام"
                    : "حسابات المصروفات 3 باستثناء حساب تكلفة المبيعات المحدد • عكس إشارة ناتج الاستعلام");
                string[] ageNames = { "0 - 30 يوم", "31 - 60 يوم", "أكثر من 60 يوم" };
                result.DebtAges = Enumerable.Range(0, 3).Select(index => new DashboardDebtAge
                    { Name = ageNames[index], Amount = customers.Where(r => Convert.ToInt32(r["AgeBand"]) == index).Sum(r => Number(r["Balance"])) }).ToList();
            }
            if (cashAllowed) ReadLiquidity(context, result, rows);
        }

        private static Dictionary<int, decimal> ReadDirectCardAmounts(QueryContext context, bool salesAllowed, bool accountsAllowed)
        {
            // The view rounds exchangeAmount to three decimal places but exposes it as float.
            // Sum its money values as decimal in SQL so totals do not depend on floating-point
            // accumulation order. The card signs are applied only after reading these raw totals.
            var predicates = new Dictionary<int, string>();
            if (salesAllowed)
            {
                predicates.Add(0, "a.AccountNumber=(SELECT SalesAccountNumber FROM dbo.tblBasicSystemSettings WHERE ID=1)");
                predicates.Add(1, "a.AccountNumber=(SELECT CostOfSalesAccountNumber FROM dbo.tblBasicSystemSettings WHERE ID=1)");
            }
            if (accountsAllowed)
            {
                predicates.Add(4, "a.AccountNumber LIKE '123%' AND a.AccountNumber NOT LIKE '1238%' AND a.AccountNumber NOT LIKE '1237%' AND a.AccountNumber NOT LIKE '1233%'");
                predicates.Add(5, "a.AccountNumber LIKE '1238%'");
                predicates.Add(6, "a.AccountNumber LIKE '4%'" + (context.IncludeAllRevenueExpenses ? "" : " AND a.AccountNumber<>COALESCE((SELECT SalesAccountNumber FROM dbo.tblBasicSystemSettings WHERE ID=1),'') AND a.AccountNumber<>'432'"));
                predicates.Add(7, "a.AccountNumber LIKE '3%'" + (context.IncludeAllRevenueExpenses ? "" : " AND a.AccountNumber<>COALESCE((SELECT CostOfSalesAccountNumber FROM dbo.tblBasicSystemSettings WHERE ID=1),'')"));
            }
            var amounts = new Dictionary<int, decimal>();
            if (predicates.Count == 0) return amounts;
            string sql = "SELECT " + string.Join(",", predicates.Select(pair =>
                "COALESCE(SUM(CASE WHEN (" + pair.Value + ") THEN CONVERT(decimal(28,8),v.exchangeAmount) ELSE 0 END),0) AS Metric"
                + pair.Key.ToString(CultureInfo.InvariantCulture)))
                + " FROM dbo.vewMain2 v INNER JOIN dbo.tblAccounts a ON a.ID=v.AccountID WHERE ("
                + string.Join(" OR ", predicates.Values.Select(predicate => "(" + predicate + ")")) + ")"
                + (context.PeriodFilter("v.theDate") + AccountVisibility.And("v.AccountID"));
            using (DataTable table = context.Read(sql))
                foreach (int index in predicates.Keys)
                    amounts.Add(index, Number(table.Rows[0]["Metric" + index.ToString(CultureInfo.InvariantCulture)]));
            return amounts;
        }

        private static string Code(DataRow row) { return Convert.ToString(row["AccountNumber"], CultureInfo.InvariantCulture).Trim(); }
        private static bool IsCustomer(string number)
        {
            return number.StartsWith(CustomerPrefix, StringComparison.Ordinal) && !number.StartsWith("1238", StringComparison.Ordinal)
                && !number.StartsWith("1237", StringComparison.Ordinal) && !number.StartsWith("1233", StringComparison.Ordinal);
        }
        private static void SetMetric(DashboardSnapshot result, int index, decimal value, string note)
        {
            result.Metrics[index].Value = value;
            result.Metrics[index].Note = note;
        }

        private sealed class Account
        {
            public long Id, FatherId;
            public string Number, FatherNumber, Name, Type;
        }

        private static void ReadLiquidity(QueryContext context, DashboardSnapshot result, List<DataRow> balances)
        {
            DataTable table = context.Read("SELECT ID,FatherID,FatherNumber,AccountNumber,AccountName,AccountType FROM dbo.tblAccounts WHERE 1=1" + AccountVisibility.And("ID"));
            var accounts = table.Rows.Cast<DataRow>().Select(r => new Account
            {
                Id = Convert.ToInt64(r["ID"]), FatherId = r["FatherID"] == DBNull.Value ? 0 : Convert.ToInt64(r["FatherID"]),
                Number = Convert.ToString(r["AccountNumber"]).Trim(), FatherNumber = Convert.ToString(r["FatherNumber"]).Trim(),
                Name = Convert.ToString(r["AccountName"]), Type = Convert.ToString(r["AccountType"]).Trim()
            }).ToDictionary(a => a.Id);
            var uniqueNumbers = accounts.Values.GroupBy(a => a.Number).Where(g => g.Count() == 1).ToDictionary(g => g.Key, g => g.First());
            foreach (var account in accounts.Values)
            {
                Account father;
                // Existing data sometimes stores an account number in FatherID, or a stale value.
                // FatherNumber identifies the parent; normalize it to the parent's real ID first.
                if (uniqueNumbers.TryGetValue(account.FatherNumber, out father)) account.FatherId = father.Id;
                else if (!accounts.ContainsKey(account.FatherId)) account.FatherId = 0;
            }
            var roots = accounts.Values.Where(a => a.Number.StartsWith("121", StringComparison.Ordinal) && a.Number != "121" && a.Type == "رئيسي")
                .Where(a => !HasLiquidityAncestor(a, accounts)).OrderBy(a => a.Number, StringComparer.Ordinal).ThenBy(a => a.Id).ToList();
            var totals = roots.ToDictionary(a => a.Id, a => 0m);
            foreach (DataRow row in balances.Where(r => Code(r).StartsWith("121", StringComparison.Ordinal)))
            {
                Account account;
                if (!accounts.TryGetValue(Convert.ToInt64(row["AccountID"]), out account) || account.Type != "فرعي") continue;
                var visited = new HashSet<long>();
                while (account != null && visited.Add(account.Id))
                {
                    if (totals.ContainsKey(account.Id)) { totals[account.Id] += Number(row["Balance"]); break; }
                    Account father;
                    account = accounts.TryGetValue(account.FatherId, out father) ? father : null;
                }
            }
            result.Payments = roots.Select(a => new DashboardPayment { Name = a.Name + " (" + a.Number + ")", Amount = totals[a.Id] }).ToList();
        }

        private static bool HasLiquidityAncestor(Account child, Dictionary<long, Account> accounts)
        {
            var visited = new HashSet<long> { child.Id };
            Account father;
            while (accounts.TryGetValue(child.FatherId, out father) && visited.Add(father.Id))
            {
                if (father.Number != "121" && father.Number.StartsWith("121", StringComparison.Ordinal) && father.Type == "رئيسي") return true;
                child = father;
            }
            return false;
        }

        private static void ReadWeeklySales(QueryContext context, DashboardSnapshot result)
        {
            // Keep all actual movement days in the selected period. The view fills the current
            // calendar page's missing days with zero; historical empty days allocate no snapshot rows.
            using (DataTable table = context.Read(@"SELECT CONVERT(date,e.theDate) AS SaleDate,COALESCE(SUM(CONVERT(decimal(28,8),d.deff)),0) AS Liters
                FROM dbo.tblStation_DailySalse d INNER JOIN dbo.tblStation_Entries s ON s.ID=d.st_EntryID
                INNER JOIN dbo.tblEntries e ON e.ID=s.entryID
                WHERE 1=1" + context.PeriodFilter("e.theDate") + @"
                GROUP BY CONVERT(date,e.theDate) ORDER BY SaleDate"))
            {
                var rows = new List<DashboardDailySale>(table.Rows.Count);
                foreach (DataRow row in table.Rows)
                {
                    context.ThrowIfCancellationRequested();
                    rows.Add(new DashboardDailySale { Date = BusinessDate.Read(row["SaleDate"]).Date, Liters = Number(row["Liters"]) });
                }
                result.DailySales = rows;
            }
        }

        private static void ReadStocks(QueryContext context, DashboardSnapshot result)
        {
            // Same cumulative balance as TankReportRepository's remaining-quantity report.
            // A selected period never removes earlier opening/incoming/outgoing tank movements.
            // Do not create or migrate any schema during dashboard reads.
            DataTable table = context.Read(@"SELECT t.id AS TankId,t.tankName,m.materialName,t.capacityLiters,
                ISNULL(q.balance,0) AS Liters
                FROM dbo.tblStation_Tanks t LEFT JOIN dbo.tblMaterials m ON m.id=t.materialID
                LEFT JOIN (
                    SELECT tankID,materialID,
                        SUM(CASE WHEN direction=1 THEN quantityLiters ELSE -quantityLiters END) AS balance
                    FROM dbo.tblStation_TankMovements WHERE " + context.BeforeEndFilter("movementDate") + @"
                    GROUP BY tankID,materialID
                ) q ON q.tankID=t.id AND q.materialID=t.materialID
                ORDER BY t.tankName,t.id");
            result.FuelStocks = table.Rows.Cast<DataRow>().Select(r => new DashboardFuelStock
                {
                    TankId = Convert.ToInt64(r["TankId"]), Name = Convert.ToString(r["tankName"]),
                    MaterialName = r["materialName"] == DBNull.Value ? "غير محددة" : Convert.ToString(r["materialName"]),
                    Liters = Number(r["Liters"]), Capacity = r["capacityLiters"] == DBNull.Value ? (decimal?)null : Number(r["capacityLiters"])
                }).ToList();
        }

        private static void ReadPumps(QueryContext context, DashboardSnapshot result)
        {
            DataTable table = context.Read(@"SELECT p.pumpName,m.materialName,q.CurrentRead,q.MovementCount FROM dbo.tblPumps p
                LEFT JOIN dbo.tblMaterials m ON m.ID=p.materialID
                LEFT JOIN (SELECT d.pumpID,MAX(d.currentRead) AS CurrentRead,COUNT_BIG(*) AS MovementCount
                    FROM dbo.tblStation_DailySalse d INNER JOIN dbo.tblStation_Entries s ON s.ID=d.st_EntryID
                    INNER JOIN dbo.tblEntries e ON e.ID=s.entryID WHERE 1=1" + context.PeriodFilter("e.theDate") + @"
                    GROUP BY d.pumpID) q ON q.pumpID=p.ID ORDER BY p.ID");
            result.Pumps = table.Rows.Cast<DataRow>().Select(r => new DashboardPump
            {
                Name = Convert.ToString(r["pumpName"]), Fuel = r["materialName"] == DBNull.Value ? "غير محددة" : Convert.ToString(r["materialName"]),
                Reading = r["CurrentRead"] == DBNull.Value ? (decimal?)null : Number(r["CurrentRead"]),
                Status = r["MovementCount"] != DBNull.Value && Convert.ToInt64(r["MovementCount"]) > 0 ? "نشط - ضخ جاري" : "متوقفة"
            }).ToList();
        }

        private static void ReadShifts(QueryContext context, DashboardSnapshot result)
        {
            DataTable table = context.Read("SELECT ID,workTime FROM dbo.tblWorkTimes WHERE ID>1 ORDER BY ID");
            result.Operations = table.Rows.Cast<DataRow>().Select(r =>
            {
                long id = Convert.ToInt64(r["ID"]);
                return new DashboardOperation { ShiftId = id, Title = Convert.ToString(r["workTime"]),
                    Subtitle = id == 2 ? "08:00 صباحاً - 05:30 مساءً" : id == 3 ? "05:30 مساءً - 02:00 صباحاً" : "وقت الوردية غير محدد", Status = "مغلقة" };
            }).ToList();
            DashboardShiftClock.Update(result.Operations, DateTime.Now);
        }

        private static bool CanRead(int group, DataTable permissions, string menu, string form, params string[] parentMenus)
        {
            if (group == 1) return true;
            if (permissions == null) return false;
            bool menuAllowed = false;
            foreach (DataRow row in permissions.Rows)
            {
                string formName = Convert.ToString(row["FormName"]), controlName = Convert.ToString(row["ControlName"]);
                bool allowed = Convert.ToString(row["Allowed"]) == "1";
                if (formName == "frm_container" && !allowed && parentMenus.Contains(controlName)) return false;
                if (formName == "frm_container" && controlName == menu) { if (!allowed) return false; menuAllowed = true; }
                if (formName == form && !allowed) return false;
            }
            return menuAllowed;
        }
        private static decimal Number(object value)
        {
            return value == null || value == DBNull.Value ? 0 : Convert.ToDecimal(value, CultureInfo.InvariantCulture);
        }
        private static void TryRead(Action read, Action unavailable)
        {
            try { read(); }
            catch (OperationCanceledException) { throw; }
            catch { unavailable(); }
        }

        private sealed class QueryContext
        {
            private readonly SqlConnection connection;
            private readonly DashboardPeriod period;
            private readonly long user, currency;
            private readonly int branch;
            private readonly CancellationToken cancellationToken;
            public DateTime EndDate { get { return period.End; } }
            public DateTime StartDate { get { return period.Start; } }
            public bool IsThroughDay { get { return period.Kind == DashboardPeriodKind.ThroughDay; } }
            public bool IncludeAllRevenueExpenses { get { return period.IncludeAllRevenueExpenses; } }
            public void ThrowIfCancellationRequested() { cancellationToken.ThrowIfCancellationRequested(); }
            public QueryContext(SqlConnection connection, DashboardPeriod period, long user, int branch, long currency, CancellationToken cancellationToken)
            { this.connection = connection; this.period = period; this.user = user; this.branch = branch; this.currency = currency; this.cancellationToken = cancellationToken; }
            public string PeriodFilter(string column)
            {
                return (period.Kind == DashboardPeriodKind.ThroughDay ? "" : " AND " + column + ">=@start") + " AND " + BeforeEndFilter(column);
            }
            public string BeforeEndFilter(string column)
            { return column + (period.End == DateTime.MaxValue.Date ? "<=@end" : "<@end"); }
            public DataTable Read(string sql, params SqlParameter[] extra)
            {
                cancellationToken.ThrowIfCancellationRequested();
                using (var command = BranchDatabase.ReadCommand(sql, connection,
                    filterReferenceSources: !sql.StartsWith("SELECT ID FROM dbo.tblUsers WHERE ID=@user", StringComparison.OrdinalIgnoreCase)))
                {
                    command.CommandTimeout = QueryTimeout;
                    command.Parameters.Add("@start", SqlDbType.DateTime).Value = period.Start < new DateTime(1753, 1, 1) ? new DateTime(1753, 1, 1) : period.Start;
                    command.Parameters.Add("@end", SqlDbType.DateTime2).Value = period.End == DateTime.MaxValue.Date ? DateTime.MaxValue : period.End.AddDays(1);
                    command.Parameters.Add("@asOf", SqlDbType.DateTime).Value = period.End;
                    command.Parameters.Add("@branch", SqlDbType.Int).Value = branch;
                    command.Parameters.Add("@user", SqlDbType.BigInt).Value = user;
                    command.Parameters.Add("@currency", SqlDbType.BigInt).Value = currency;
                    if (extra != null) command.Parameters.AddRange(extra);
                    var result = new DataTable();
                    try
                    {
                        using (cancellationToken.Register(delegate
                        {
                            try { command.Cancel(); }
                            catch { }
                        }))
                        using (var adapter = new SqlDataAdapter(command))
                        {
                            cancellationToken.ThrowIfCancellationRequested();
                            adapter.Fill(result);
                            cancellationToken.ThrowIfCancellationRequested();
                            return result;
                        }
                    }
                    catch
                    {
                        result.Dispose();
                        cancellationToken.ThrowIfCancellationRequested();
                        throw;
                    }
                }
            }
        }
    }
}
