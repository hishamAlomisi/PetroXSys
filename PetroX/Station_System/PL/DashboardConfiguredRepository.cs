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
    public static partial class DashboardRepository
    {
        public static DashboardSnapshot EmptyConfigured(DashboardPeriod period, string status)
        {
            var result = DashboardSnapshot.Empty(period.End, status);
            result.PeriodStart = period.Start; result.PeriodEnd = period.End;
            result.ConfiguredItems = new List<DashboardConfiguredValue>();
            foreach (var metric in result.Metrics) metric.Value = null;
            return result;
        }

        private static DashboardSnapshot LoadConfigured(DashboardPeriod period, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (period == null || period.Start > period.End) throw new ArgumentException("Invalid dashboard period.");
            var result = EmptyConfigured(period, "جاري قراءة الإحصائية");
            result.FuelStocks = null; result.Pumps = null; result.DailySales = null;
            result.Payments = null; result.Operations = null; result.DebtAges = null;
            long user, currency;
            int branch = Program.groupUser_id;
            if (!long.TryParse(clsSettings.userID, out user) || user <= 0 || (branch <= 0 && clsSettings.BranchID <= 0))
                return Unavailable(result, "تظهر الإحصائية بعد تسجيل الدخول");
            long.TryParse(clsSettings.generalCurrencyID, out currency);
            try
            {
                var access = DashboardConfigurationRepository.GetUserAccess(user);
                if (!access.ShowDashboard)
                {
                    result.Loaded = true;
                    return Unavailable(result, "لم يُسمح بعرض الإحصائية لهذا المستخدم");
                }
                var definitions = DashboardConfigurationRepository.GetItems()
                    .Where(item => access.EnabledItemIds.Contains(item.Id)).OrderBy(item => item.SortOrder).ThenBy(item => item.Id).ToList();
                cancellationToken.ThrowIfCancellationRequested();
                if (definitions.Count == 0)
                {
                    result.Loaded = true;
                    return Unavailable(result, "لا توجد عناصر إحصائية مفعّلة لهذا المستخدم");
                }
                using (var connection = dataAccessLayer.CreateConnection())
                {
                    BranchDatabase.Open(connection); cancellationToken.ThrowIfCancellationRequested();
                    var context = new QueryContext(connection, period, user, branch, currency, cancellationToken);
                    using (var identity = context.Read("SELECT ID FROM dbo.tblUsers WHERE ID=@user AND ISNULL(UserGroupID,0)=@branch"))
                        if (identity.Rows.Count != 1) return Unavailable(result, "تعذر التحقق من المستخدم الحالي");
                    if (!access.HasExplicitPolicy) definitions = FilterLegacyDefaultAccess(context, definitions);
                    if (definitions.Count == 0)
                    {
                        result.Loaded = true;
                        return Unavailable(result, "لا توجد عناصر إحصائية متاحة بصلاحيات المستخدم الحالية");
                    }
                    if (currency > 0)
                        using (var currencies = context.Read("SELECT CurrencyName FROM dbo.tblCurrencies WHERE ID=@currency"))
                            if (currencies.Rows.Count == 1) result.Currency = Convert.ToString(currencies.Rows[0][0]);
                    bool incomplete = false;
                    DataTable accounts = null;
                    List<DashboardValuePoint> currentStocks = null;
                    foreach (var definition in definitions)
                    {
                        cancellationToken.ThrowIfCancellationRequested();
                        var item = new DashboardConfiguredValue { Definition = definition.Clone(), Note = definition.Description };
                        result.ConfiguredItems.Add(item);
                        TryRead(delegate
                        {
                            if (definition.SourceKind == "Tanks")
                            {
                                if (result.FuelStocks == null) ReadCurrentStocks(context, result);
                                item.Unit = "لتر";
                                item.Points = result.FuelStocks.Select(t => new DashboardValuePoint { Label = t.Name,
                                    Value = t.Liters, Capacity = t.Capacity, Detail = t.MaterialName }).ToList();
                                if (string.IsNullOrWhiteSpace(item.Note)) item.Note = "الرصيد الحالي للخزانات";
                            }
                            else if (definition.SourceKind == "Stock")
                            {
                                if (currentStocks == null) currentStocks = ReadCurrentInventory(context);
                                item.Unit = "لتر";
                                item.Points = currentStocks.Select(ClonePoint).ToList();
                                if (string.IsNullOrWhiteSpace(item.Note)) item.Note = "رصيد المخزون الحالي بحسب المادة والمخزن";
                            }
                            else if (definition.SourceKind == "Accounts")
                            {
                                if (accounts == null) accounts = context.Read("SELECT ID,AccountNumber,FatherNumber,FatherID,AccountName,AccountType FROM dbo.tblAccounts WHERE 1=1" + AccountVisibility.And("ID"));
                                item.Unit = result.Currency;
                                item.Points = ReadConfiguredAccountBalances(context, accounts, definition.AccountIds);
                                if (string.IsNullOrWhiteSpace(item.Note)) item.Note = "رصيد الحسابات حتى " + BusinessDate.Display(period.End);
                            }
                            else ReadBuiltinItem(context, result, item);
                            foreach (var point in item.Points)
                                if (point.Value.HasValue) point.Value = definition.ApplySign(point.Value.Value);
                            item.Value = item.Points.Any(p => !p.Value.HasValue) ? (decimal?)null : item.Points.Sum(p => p.Value ?? 0m);
                            int metricIndex;
                            if (definition.SourceKind == "Builtin" && TryMetricIndex(definition.BuiltinKey, out metricIndex))
                            {
                                result.Metrics[metricIndex].Value = item.Value;
                                result.Metrics[metricIndex].Title = definition.Title;
                                result.Metrics[metricIndex].Note = item.Note;
                                result.Metrics[metricIndex].Unit = item.Unit;
                            }
                        }, delegate { incomplete = true; item.Value = null; item.Points.Clear(); item.Note = "تعذر قراءة المصدر"; });
                    }
                    if (accounts != null) accounts.Dispose();
                    // A permission edit during the read must never publish an obsolete grant.
                    var latestAccess = DashboardConfigurationRepository.GetUserAccess(user);
                    if (!latestAccess.ShowDashboard)
                    {
                        var denied = EmptyConfigured(period, "لم يُسمح بعرض الإحصائية لهذا المستخدم");
                        denied.Loaded = true; return denied;
                    }
                    result.ConfiguredItems.RemoveAll(item => !latestAccess.EnabledItemIds.Contains(item.Definition.Id));
                    ScrubHiddenSources(result);
                    cancellationToken.ThrowIfCancellationRequested();
                    result.Loaded = true; result.UpdatedAt = DateTime.Now;
                    result.Status = period.Caption + (string.IsNullOrEmpty(result.Currency) ? "" : " • " + result.Currency)
                        + (incomplete ? " • بعض المصادر غير متاحة" : "");
                }
                return result;
            }
            catch (OperationCanceledException) { throw; }
            catch
            {
                cancellationToken.ThrowIfCancellationRequested();
                // Fail closed: an unavailable permission store clears prior values as well.
                result = EmptyConfigured(period, "تعذر تحميل الإحصائية؛ تحقق من الاتصال بقاعدة البيانات");
                result.Loaded = true;
                return result;
            }
        }

        internal static bool TryMetricIndex(string key, out int index)
        {
            index = -1;
            return key != null && key.StartsWith("metric:", StringComparison.Ordinal)
                && int.TryParse(key.Substring(7), out index) && index >= 0 && index < 8;
        }

        private static List<DashboardItemDefinition> FilterLegacyDefaultAccess(QueryContext context, List<DashboardItemDefinition> definitions)
        {
            using (var admin = context.Read("SELECT COUNT_BIG(*) FROM dbo.tbl_PermissionsGroup_users WHERE UserID=@user AND GroupID=1"))
                if (Number(admin.Rows[0][0]) > 0) return definitions;
            using (var groups = context.Read("SELECT COUNT_BIG(*) FROM dbo.tbl_PermissionsGroup_users WHERE UserID=@user AND GroupID=@permissionGroup",
                new SqlParameter("@permissionGroup", SqlDbType.Int) { Value = Program.Perm_groupID }))
                if (Number(groups.Rows[0][0]) == 0) return new List<DashboardItemDefinition>();
            using (var permissions = context.Read(@"SELECT p.ObjectName AS FormName,p.thevalues AS ControlName,r.RolStatu AS Allowed
                FROM dbo.tblPermissions p INNER JOIN dbo.tblRols r ON r.PermissionID=p.ID WHERE r.GroupID=@permissionGroup",
                new SqlParameter("@permissionGroup", SqlDbType.Int) { Value = Program.Perm_groupID }))
            {
                bool sales = CanRead(Program.Perm_groupID, permissions, "شاشةالمبيعات3ToolStripMenuItem", "frmDailySalse3", "المحطاتToolStripMenuItem")
                    || CanRead(Program.Perm_groupID, permissions, "تقريرعامالحركةاليوميةToolStripMenuItem", "frmGeneralReport", "تقاريرالمحطةToolStripMenuItem");
                bool stock = CanRead(Program.Perm_groupID, permissions, "تقريرالمخزونToolStripMenuItem", "frmStoreReport", "تقاريرالمحطةToolStripMenuItem");
                bool pumps = CanRead(Program.Perm_groupID, permissions, "تهيئةنظامالمحطاتToolStripMenuItem", "frmPumps", "المحطاتToolStripMenuItem");
                bool cash = CanRead(Program.Perm_groupID, permissions, "نقديةالصندوقToolStripMenuItem", "frm_FoundAmounts", "ts6");
                bool accounts = CanRead(Program.Perm_groupID, permissions, "كشفحسابToolStripMenuItem", "frmAccountsReports", "ts6");
                return definitions.Where(d =>
                {
                    if (d.SourceKind == "Accounts") return accounts;
                    if (d.SourceKind == "Stock" || d.SourceKind == "Tanks") return stock;
                    int index;
                    if (TryMetricIndex(d.BuiltinKey, out index)) return index == 2 ? stock : index == 0 || index == 1 || index == 3 ? sales : accounts;
                    switch (d.BuiltinKey)
                    {
                        case "section:sales": case "section:shifts": return sales;
                        case "section:tanks": return stock;
                        case "section:pumps": return pumps;
                        case "section:payments": return cash;
                        case "section:debts": return accounts;
                        default: return false;
                    }
                }).ToList();
            }
        }

        private static DashboardValuePoint ClonePoint(DashboardValuePoint point)
        { return new DashboardValuePoint { Label = point.Label, Value = point.Value, Capacity = point.Capacity, Detail = point.Detail, Date = point.Date }; }

        private static void ReadBuiltinItem(QueryContext context, DashboardSnapshot result, DashboardConfiguredValue item)
        {
            var definition = item.Definition;
            int index;
            if (TryMetricIndex(definition.BuiltinKey, out index))
            {
                string predicate;
                switch (index)
                {
                    case 0: predicate = "a.AccountNumber=(SELECT SalesAccountNumber FROM dbo.tblBasicSystemSettings WHERE ID=1)"; break;
                    case 1: predicate = "a.AccountNumber=(SELECT CostOfSalesAccountNumber FROM dbo.tblBasicSystemSettings WHERE ID=1)"; break;
                    case 2: predicate = "a.AccountNumber LIKE '1237%'"; break;
                    case 3: predicate = "v.exchangeAmount<0 AND v.docType=N'فاتورة مرتجع مبيعات'"; break;
                    case 4: predicate = "a.AccountNumber LIKE '123%' AND a.AccountNumber NOT LIKE '1238%' AND a.AccountNumber NOT LIKE '1237%' AND a.AccountNumber NOT LIKE '1233%'"; break;
                    case 5: predicate = "a.AccountNumber LIKE '1238%'"; break;
                    case 6: predicate = "a.AccountNumber LIKE '4%'" + (context.IncludeAllRevenueExpenses ? "" : " AND a.AccountNumber<>COALESCE((SELECT SalesAccountNumber FROM dbo.tblBasicSystemSettings WHERE ID=1),'') AND a.AccountNumber<>'432'"); break;
                    default: predicate = "a.AccountNumber LIKE '3%'" + (context.IncludeAllRevenueExpenses ? "" : " AND a.AccountNumber<>COALESCE((SELECT CostOfSalesAccountNumber FROM dbo.tblBasicSystemSettings WHERE ID=1),'')"); break;
                }
                using (var table = context.Read("SELECT COALESCE(SUM(CONVERT(decimal(28,8),v.exchangeAmount)),0) AS Amount FROM dbo.vewMain2 v "
                    + "INNER JOIN dbo.tblAccounts a ON a.ID=v.AccountID WHERE " + predicate + (context.PeriodFilter("v.theDate") + AccountVisibility.And("v.AccountID"))))
                    item.Points.Add(new DashboardValuePoint { Label = definition.Title, Value = Number(table.Rows[0]["Amount"]) });
                item.Unit = result.Currency;
                if (string.IsNullOrWhiteSpace(item.Note))
                {
                    string[] notes = { "صافي أرصدة المبيعات", "تكلفة المواد المباعة", "قيمة أرصدة المخزون", "قيمة مردود المبيعات",
                        "أرصدة العملاء", "الأرصدة الدائنة للموردين", "صافي الإيرادات", "صافي المصروفات" };
                    item.Note = notes[index];
                }
                return;
            }
            switch (definition.BuiltinKey)
            {
                case "section:sales":
                    if (result.DailySales == null) ReadWeeklySales(context, result);
                    item.Unit = "لتر";
                    item.Points = result.DailySales.Select(v => new DashboardValuePoint { Label = BusinessDate.Display(v.Date), Date = v.Date, Value = v.Liters }).ToList(); break;
                case "section:tanks":
                    if (result.FuelStocks == null) ReadCurrentStocks(context, result);
                    item.Unit = "لتر";
                    item.Points = result.FuelStocks.Select(v => new DashboardValuePoint { Label = v.Name, Value = v.Liters, Capacity = v.Capacity, Detail = v.MaterialName }).ToList(); break;
                case "section:pumps":
                    if (result.Pumps == null) ReadPumps(context, result);
                    item.Unit = "لتر";
                    item.Points = result.Pumps.Select(v => new DashboardValuePoint { Label = v.Name, Value = v.Reading, Detail = v.Fuel + " • " + v.Status }).ToList(); break;
                case "section:shifts":
                    if (result.Operations == null) ReadShifts(context, result);
                    item.Unit = "وردية";
                    item.Points = result.Operations.Select(v => new DashboardValuePoint { Label = v.Title, Value = v.Status == "مفتوحة" ? 1m : 0m, Detail = v.Subtitle + " • " + v.Status }).ToList(); break;
                case "section:payments":
                case "section:debts":
                    ReadConfiguredFinancialSections(context, result, definition.BuiltinKey == "section:payments");
                    item.Unit = result.Currency;
                    item.Points = definition.BuiltinKey == "section:payments"
                        ? result.Payments.Select(v => new DashboardValuePoint { Label = v.Name, Value = v.Amount }).ToList()
                        : result.DebtAges.Select(v => new DashboardValuePoint { Label = v.Name, Value = v.Amount }).ToList(); break;
                default: throw new ArgumentException("Unknown dashboard source.");
            }
        }

        private static void ReadCurrentStocks(QueryContext context, DashboardSnapshot result)
        {
            using (var table = context.Read(@"SELECT t.id AS TankId,t.tankName,m.materialName,t.capacityLiters,ISNULL(q.balance,0) AS Liters
                FROM dbo.tblStation_Tanks t LEFT JOIN dbo.tblMaterials m ON m.id=t.materialID
                LEFT JOIN (SELECT tankID,materialID,SUM(CASE WHEN direction=1 THEN quantityLiters ELSE -quantityLiters END) AS balance
                FROM dbo.tblStation_TankMovements GROUP BY tankID,materialID) q ON q.tankID=t.id AND q.materialID=t.materialID ORDER BY t.tankName,t.id"))
                result.FuelStocks = table.Rows.Cast<DataRow>().Select(r => new DashboardFuelStock { TankId = Convert.ToInt64(r["TankId"]),
                    Name = Convert.ToString(r["tankName"]), MaterialName = Convert.ToString(r["materialName"]), Liters = Number(r["Liters"]),
                    Capacity = r["capacityLiters"] == DBNull.Value ? (decimal?)null : Number(r["capacityLiters"]) }).ToList();
        }

        private static List<DashboardValuePoint> ReadCurrentInventory(QueryContext context)
        {
            // Signed quantities are the same source used by the existing stock report.
            using (var table = context.Read(@"SELECT m.materialName,a.AccountName AS StorageName,SUM(CONVERT(decimal(28,8),ed.quitity)) AS Quantity
                FROM dbo.tblStation_EntriesDetails ed INNER JOIN dbo.tblEntries en ON en.ID=ed.EntryID
                INNER JOIN dbo.tblMaterials m ON m.ID=ed.materialID LEFT JOIN dbo.tblAccounts a ON a.ID=ed.storageID
                WHERE 1=1" + AccountVisibility.And("ed.storageID") + @"
                GROUP BY m.materialName,a.AccountName
                UNION ALL SELECT m.materialName,N'أمانات • '+a.AccountName,SUM(CONVERT(decimal(28,8),s.quantity))
                FROM dbo.tblAmanatStore s INNER JOIN dbo.tblMaterials m ON m.ID=s.materialID INNER JOIN dbo.tblAccounts a ON a.ID=s.accountID
                WHERE 1=1" + AccountVisibility.And("s.accountID") + @"
                GROUP BY m.materialName,a.AccountName HAVING SUM(s.quantity)<>0"))
                return table.Rows.Cast<DataRow>().Select(r => new DashboardValuePoint { Label = Convert.ToString(r["materialName"]),
                    Detail = Convert.ToString(r["StorageName"]), Value = Number(r["Quantity"]) }).ToList();
        }

        private static List<DashboardValuePoint> ReadConfiguredAccountBalances(QueryContext context, DataTable accounts, IEnumerable<long> selected)
        {
            var roots = new HashSet<long>(selected ?? Enumerable.Empty<long>());
            var existing = new HashSet<long>(accounts.Rows.Cast<DataRow>().Select(r => Convert.ToInt64(r["ID"])));
            if (roots.Any(id => !existing.Contains(id))) throw new InvalidOperationException("أحد الحسابات المحددة لم يعد موجودًا؛ عدّل اختيار الحسابات.");
            HashSet<long> ids = DashboardItemOptions.ResolveAccountIds(accounts, roots);
            if (ids.Count == 0) return new List<DashboardValuePoint>();
            var amounts = new Dictionary<long, decimal>();
            // Keep every account in a unique set and stay below SQL Server's parameter limit.
            foreach (var batch in ids.OrderBy(id => id).Select((id, position) => new { id, position }).GroupBy(p => p.position / 1000))
            {
                var parameters = batch.Select((entry, i) => new SqlParameter("@account" + i, SqlDbType.BigInt) { Value = entry.id }).ToArray();
                using (var table = context.Read("SELECT v.AccountID,COALESCE(SUM(CONVERT(decimal(28,8),v.exchangeAmount)),0) AS Amount "
                    + "FROM dbo.vewMain2 v WHERE v.AccountID IN (" + string.Join(",", parameters.Select(p => p.ParameterName)) + ") AND "
                    + context.BeforeEndFilter("v.theDate") + " GROUP BY v.AccountID", parameters))
                    foreach (DataRow row in table.Rows) amounts[Convert.ToInt64(row["AccountID"])] = Number(row["Amount"]);
            }
            return accounts.Rows.Cast<DataRow>().Where(row => ids.Contains(Convert.ToInt64(row["ID"])))
                .OrderBy(row => Convert.ToString(row["AccountNumber"]), StringComparer.Ordinal)
                .Select(row => { long id = Convert.ToInt64(row["ID"]); decimal amount;
                    return new DashboardValuePoint { Label = Convert.ToString(row["AccountName"]), Detail = Convert.ToString(row["AccountNumber"]),
                        Value = amounts.TryGetValue(id, out amount) ? amount : 0m }; }).ToList();
        }

        private static void ReadConfiguredFinancialSections(QueryContext context, DashboardSnapshot result, bool payments)
        {
            if (payments && result.Payments != null || !payments && result.DebtAges != null) return;
            using (var table = context.Read(@"SELECT v.AccountID,LTRIM(RTRIM(a.AccountNumber)) AS AccountNumber,
                CASE WHEN DATEDIFF(day,v.theDate,@asOf)<=30 THEN 0 WHEN DATEDIFF(day,v.theDate,@asOf)<=60 THEN 1 ELSE 2 END AS AgeBand,
                -SUM(CONVERT(decimal(28,8),v.exchangeAmount)) AS Balance FROM dbo.vewMain2 v INNER JOIN dbo.tblAccounts a ON a.ID=v.AccountID WHERE "
                + (payments ? "a.AccountNumber LIKE '121%'" : "a.AccountNumber LIKE '123%' AND a.AccountNumber NOT LIKE '1238%' AND a.AccountNumber NOT LIKE '1237%' AND a.AccountNumber NOT LIKE '1233%'")
                + (context.PeriodFilter("v.theDate") + AccountVisibility.And("v.AccountID")) + @" GROUP BY v.AccountID,LTRIM(RTRIM(a.AccountNumber)),
                CASE WHEN DATEDIFF(day,v.theDate,@asOf)<=30 THEN 0 WHEN DATEDIFF(day,v.theDate,@asOf)<=60 THEN 1 ELSE 2 END"))
            {
                if (payments) ReadLiquidity(context, result, table.Rows.Cast<DataRow>().ToList());
                else
                {
                    string[] names = { "0 - 30 يوم", "31 - 60 يوم", "أكثر من 60 يوم" };
                    result.DebtAges = Enumerable.Range(0, 3).Select(i => new DashboardDebtAge { Name = names[i],
                        Amount = table.Rows.Cast<DataRow>().Where(r => Convert.ToInt32(r["AgeBand"]) == i).Sum(r => Number(r["Balance"])) }).ToList();
                }
            }
        }

        private static void ScrubHiddenSources(DashboardSnapshot result)
        {
            var keys = new HashSet<string>(result.ConfiguredItems.Select(i => i.Definition.BuiltinKey));
            for (int i = 0; i < 8; i++) if (!keys.Contains("metric:" + i)) result.Metrics[i].Value = null;
            if (!keys.Contains("section:sales")) result.DailySales = null;
            if (!keys.Contains("section:tanks")) result.FuelStocks = null;
            if (!keys.Contains("section:pumps")) result.Pumps = null;
            if (!keys.Contains("section:payments")) result.Payments = null;
            if (!keys.Contains("section:shifts")) result.Operations = null;
            if (!keys.Contains("section:debts")) result.DebtAges = null;
        }
    }
}
