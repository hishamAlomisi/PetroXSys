using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace dataAcess
{
    public sealed partial class OperationHistory
    {
        // Key by the immutable journal ID, since document numbers may repeat across document types.
        // The lock covers both reads, even if a posting procedure deletes and recreates the detail rows.
        public static OperationHistory CaptureEntry(SqlTransaction transaction, long entry, long? detail = null)
        {
            if (entry == 0) return null;
            string owner = BranchDatabase.IsInstalled ? " AND e.BranchID=dbo.PetroXCurrentBranchID()" : "";
            using var command = new SqlCommand("SELECT e.DocType FROM dbo.tblEntries e WITH(UPDLOCK,HOLDLOCK) WHERE e.ID=@id" + owner,
                transaction.Connection, transaction);
            command.Parameters.Add("@id", SqlDbType.BigInt).Value = entry;
            string type = Convert.ToString(command.ExecuteScalar()).Trim();
            if (type.Length == 0) throw new InvalidOperationException("تعذر العثور على القيد في الفرع الحالي.");
            string sql;
            switch (type)
            {
                case "قيد بسيط":
                case "سند قيد بسيط":
                    type = "سند قيد بسيط";
                    sql = @"SELECT s.ID [الرقم],ABS(s.Amount) [المبلغ],c.CurrencyName [العملة],
                        a.AccountName [من حساب],b.AccountName [إلى حساب],e.TheDate [التاريخ],s.Notes [ملاحظات],
                        u.UserName [المستخدم],s.Prints [الطبعات],s.EnterTime [وقت الإدخال],e.ID [رقم القيد],
                        a.AccountNumber [رقم الحساب المدين],b.AccountNumber [رقم الحساب الدائن]
                        FROM dbo.tblSimpleTies s WITH(UPDLOCK,HOLDLOCK) JOIN dbo.tblEntries e ON e.ID=s.EntryID
                        LEFT JOIN dbo.tblCurrencies c ON c.ID=s.CurrencyID LEFT JOIN dbo.tblAccounts a ON a.ID=s.FromAccountID
                        LEFT JOIN dbo.tblAccounts b ON b.ID=s.ToAccountID LEFT JOIN dbo.tblUsers u ON u.ID=s.UserID WHERE e.ID=@id";
                    break;
                case "قبض عملاء": case "سند قبض عملاء":
                    type = "سند قبض عملاء";
                    sql = forms.ReceiptStore.Query + " WHERE e.ID=@id";
                    break;
                case "صرف عملاء":
                case "سند صرف عملاء":
                    type = "سند صرف عملاء";
                    sql = @"SELECT s.ID [الرقم],s.ThePay [الصرف],ABS(s.PayAmount) [مبلغ الصرف],c.CurrencyName [عملة الصرف],
                        ABS(s.AccountAmount) [مبلغ الحساب],ac.CurrencyName [عملة الحساب],a.AccountName [اسم الحساب],
                        e.TheDate [التاريخ],s.Notes [ملاحظات],s.Monawalat [مناولة],b.AccountName [الصندوق],
                        u.UserName [المستخدم],s.Prints [الطبعات],s.EnterTime [وقت الإدخال],e.ID [رقم القيد],a.AccountNumber [رقم الحساب]
                        FROM dbo.tblSpending s WITH(UPDLOCK,HOLDLOCK) JOIN dbo.tblEntries e ON e.ID=s.EntryID
                        LEFT JOIN dbo.tblCurrencies c ON c.ID=s.PayCurrencyID LEFT JOIN dbo.tblCurrencies ac ON ac.ID=s.AccountCurrencyID
                        LEFT JOIN dbo.tblAccounts a ON a.ID=s.FromAccountID LEFT JOIN dbo.tblAccounts b ON b.ID=s.ToAccountID
                        LEFT JOIN dbo.tblUsers u ON u.ID=s.UserID WHERE e.ID=@id";
                    break;
                case "شراء العملات": case "شراء عملة": case "بيع العملات": case "بيع عملة":
                    string table = type.StartsWith("شراء", StringComparison.Ordinal) ? "tblBuyCurrencies" : "tblSellCurrencies";
                    sql = $@"SELECT s.ID [الرقم],s.SourceAmount [المبلغ],c.CurrencyName [العملة],a.AccountName [حساب المبلغ],
                        s.TargetAmount [القيمة],tc.CurrencyName [عملة القيمة],e.TheDate [التاريخ],s.Notes [ملاحظات],
                        s.CashCustomerName [اسم زبون النقد],s.Price [السعر],s.Purpose [الغرض],s.Source [المصدر],
                        u.UserName [المستخدم],s.Prints [الطبعات],
                        s.EnterTime [وقت الإدخال],e.ID [رقم القيد],a.AccountNumber [رقم الحساب]
                        FROM dbo.{table} s WITH(UPDLOCK,HOLDLOCK) JOIN dbo.tblEntries e ON e.ID=s.EntryID
                        LEFT JOIN dbo.tblCurrencies c ON c.ID=s.SourceCurrencyID LEFT JOIN dbo.tblCurrencies tc ON tc.ID=s.TargetCurrencyID
                        LEFT JOIN dbo.tblAccounts a ON a.ID=s.AccountNumber LEFT JOIN dbo.tblUsers u ON u.ID=s.UserID WHERE e.ID=@id";
                    break;
                case "جرد الصندوق": case "جرد الصناديق":
                    sql = @"SELECT e.ID [الرقم],s.TheDate [التاريخ],a.AccountName [الصندوق],c.CurrencyName [العملة],
                        s.Amount [رصيد النظام],s.Inventory [رصيد الجرد],s.Difference [الفارق],b.AccountName [حساب الجرد],
                        s.Notes [ملاحظات],u.UserName [المستخدم],s.EnterTime [وقت الإدخال],e.Debited [الترحيل]
                        FROM dbo.tblFundsInventory s WITH(UPDLOCK,HOLDLOCK) JOIN dbo.tblEntries e ON e.ID=s.EntryID
                        LEFT JOIN dbo.tblCurrencies c ON c.ID=s.CurrencyID LEFT JOIN dbo.tblAccounts a ON a.ID=s.InventoryAccountID
                        LEFT JOIN dbo.tblAccounts b ON b.ID=s.FundAccountID LEFT JOIN dbo.tblUsers u ON u.ID=s.UserID WHERE e.ID=@id";
                    break;
                default:
                    string rowFilter = detail.HasValue ? " AND d.ID=" + detail.Value.ToString(CultureInfo.InvariantCulture) : "";
                    sql = @"SELECT COALESCE(NULLIF(e.DocID,0),e.ID) [الرقم],e.TheDate [التاريخ],e.Notes [ملاحظات],
                        e.Debited [الترحيل],e.ID [رقم القيد],u.UserName [المستخدم],e.EnterTime [وقت الإدخال]
                        FROM dbo.tblEntries e LEFT JOIN dbo.tblUsers u ON u.ID=e.UserID WHERE e.ID=@id" +
                        (detail.HasValue ? " AND EXISTS (SELECT 1 FROM dbo.tblEntriesDetails d WITH(UPDLOCK,HOLDLOCK) WHERE d.ParentID=@id" + rowFilter + ")" : "") +
                        ";" + InvoiceDetails(type) +
                        @"SELECT a.AccountName [حساب القيد],a.AccountNumber [رقم الحساب],d.Amount [مبلغ القيد],
                        c.CurrencyName [عملة القيد],d.MCAmount [المقابل],d.Notes [بيان القيد]
                        FROM dbo.tblEntriesDetails d WITH(UPDLOCK,HOLDLOCK) LEFT JOIN dbo.tblAccounts a ON a.ID=d.AccountID
                        LEFT JOIN dbo.tblCurrencies c ON c.ID=d.CurrencyID WHERE d.ParentID=@id" +
                        rowFilter + " ORDER BY d.ID;";
                    break;
            }
            return Capture(transaction, type, entry, sql);
        }

        private static string InvoiceDetails(string type)
        {
            const string tank = @"SELECT t.tankName [الخزان],m.quantityLiters [توزيع اللترات]
                FROM dbo.tblStation_IncomingTankAllocation x JOIN dbo.tblStation_Tanks t ON t.ID=x.tankID
                JOIN dbo.tblStation_TankMovements m ON m.ID=x.movementID WHERE x.entryID=@id ORDER BY x.tankID;";
            const string payment = @"SELECT h.billTotal [الإجمالي],h.payAmount [المدفوع],h.PaidAmount [المتبقي],
                c.CurrencyName [العملة],h.pushType [طريقة الدفع],a.AccountName [حساب الدفع],h.note [ملاحظات الفاتورة],
                f.AccountName [حساب الفارق],";
            const string paymentAccounts = @" LEFT JOIN dbo.tblAccounts a ON a.ID=h.pushAccountID
                LEFT JOIN dbo.tblAccounts f ON f.ID=h.deffAccountID LEFT JOIN dbo.tblCurrencies c ON c.ID=h.currencyID WHERE h.EntryID=@id;";
            switch (type)
            {
                case "فاتورة مرتجع مبيعات":
                    return payment + @"CASE WHEN EXISTS (SELECT 1 FROM dbo.tblStation_EntriesDetails m
                        JOIN dbo.tblEntriesDetails d ON d.ParentID=m.EntryID AND d.AccountID=m.storageID
                        WHERE m.EntryID=h.EntryID AND d.Notes LIKE N'مقابل فاتورة مرتجع بيع رقم %')
                        THEN N'نعم' ELSE N'لا' END [توزيع المرتجع] FROM dbo.tblStation_ReturnEntries h" + paymentAccounts +
                        @"SELECT m.materialName [المادة],d.quantity [الكمية],d.salePrice [سعر البيع],d.buyPrice [سعر الشراء],
                        d.totalSaleAmount [قيمة البيع],d.totalBuyAmount [قيمة الشراء] FROM dbo.tblStation_ReturnDetails d
                        LEFT JOIN dbo.tblMaterials m ON m.ID=d.materialID WHERE d.EntryID=@id ORDER BY d.ID;" +
                        tank.Replace("IncomingTankAllocation", "ReturnTankAllocation");
                case "عمليات البيع اليومية":
                    // Compile the optional payment query only on databases with the payment detail migration.
                    // Legacy kind 3 follows DailySalesPaymentJournal.RestoreWithDetails's signed difference rule.
                    const string allocations = @"SELECT CASE p.PaymentKind
                        WHEN 0 THEN N'نقد' WHEN 1 THEN N'محافظ وبنوك' WHEN 2 THEN N'آجل'
                        WHEN 3 THEN CASE WHEN d.Amount>0 THEN N'قبوضات نقدية' ELSE N'حسابات أخرى' END
                        WHEN 4 THEN N'قبوضات نقدية' WHEN 5 THEN N'حسابات أخرى'
                        ELSE CONVERT(nvarchar(8),p.PaymentKind) END [نوع الدفعة],p.LineNote [ملاحظة الدفعة],
                        a.AccountName [حساب الدفعة],ABS(d.Amount) [قيمة الدفعة]
                        FROM dbo.tblDailySalesPaymentDetails p JOIN dbo.tblEntriesDetails d ON d.ID=p.DetailID
                        LEFT JOIN dbo.tblAccounts a ON a.ID=d.AccountID WHERE d.ParentID=@id ORDER BY d.ID;";
                    return payment + @"w.workTime [الوردية] FROM dbo.tblStation_Entries h
                        LEFT JOIN dbo.tblWorkTimes w ON w.id=h.thetimeID" + paymentAccounts +
                        @"SELECT p.pumpName [المضخة],m.materialName [المادة],w.workerName [العامل],
                        d.perRead [القراءة السابقة],d.currentRead [القراءة الحالية],d.deff [الفرق],d.price [السعر],
                        d.totalAmount [القيمة],d.amanat [الأمانات] FROM dbo.tblStation_DailySalse d
                        JOIN dbo.tblStation_Entries h ON h.ID=d.st_EntryID LEFT JOIN dbo.tblPumps p ON p.ID=d.pumpID
                        LEFT JOIN dbo.tblMaterials m ON m.ID=d.materialID LEFT JOIN dbo.tblWorkers w ON w.ID=d.workerID
                        WHERE h.EntryID=@id ORDER BY d.pumpID,d.ID;
                        IF OBJECT_ID(N'dbo.tblDailySalesPaymentDetails',N'U') IS NOT NULL
                        AND COL_LENGTH(N'dbo.tblDailySalesPaymentDetails',N'DetailID') IS NOT NULL
                        AND COL_LENGTH(N'dbo.tblDailySalesPaymentDetails',N'PaymentKind') IS NOT NULL
                        AND COL_LENGTH(N'dbo.tblDailySalesPaymentDetails',N'LineNote') IS NOT NULL
                        EXEC sys.sp_executesql N'" + allocations.Replace("'", "''") + "',N'@id bigint',@id=@id;";
                case "فاتورة مشتريات": case "فاتورة توريد مشتقات":
                    string source = type == "فاتورة مشتريات" ? "tblBuiesEntries" : "tblImportEntries";
                    return $@"SELECT h.billTotal [الإجمالي],h.puyAmount [المدفوع],h.PaidAmount [المتبقي],c.CurrencyName [العملة],
                        h.pushType [طريقة الدفع],a.AccountName [حساب الدفع],s.AccountName [المورد],h.driverName [السائق],
                        h.trakNumber [رقم الناقلة],h.moredNote [ملاحظات المورد],h.receiverName [المستلم]
                        FROM dbo.{source} h LEFT JOIN dbo.tblAccounts a ON a.ID=h.pushAccountID
                        LEFT JOIN dbo.tblAccounts s ON s.ID=h.moredAccountID LEFT JOIN dbo.tblCurrencies c ON c.ID=h.currencyID
                        WHERE h.EntryID=@id;
                        SELECT m.materialName [المادة],d.quantity [الكمية],d.price [السعر],d.total [القيمة]
                        FROM dbo.{source}Details d JOIN dbo.{source} h ON h.ID=d.BuyEntryID
                        LEFT JOIN dbo.tblMaterials m ON m.ID=d.materialID WHERE h.EntryID=@id ORDER BY d.ID;" + tank;
                case "فاتورة مشتريات مشتقات":
                    return @"SELECT m.materialName [المادة],s.AccountName [المورد],a.AccountName [حساب دفع الفاتورة],c.CurrencyName [العملة],
                        h.quantity [الكمية],h.materialAmount [قيمة المادة],h.invoiceTotalAmount [الإجمالي],h.payAmount [المدفوع],
                        h.paidAmount [المتبقي],h.ajoorTotal [الأجور],h.buyPrice [سعر الشراء],h.salePrice [سعر البيع],
                        h.ajoorPushType [طريقة حساب الأجور],fees.AccountName [حساب دفع الأجور],
                        h.perQuantity [الكمية السابقة],h.perSalePrice [السعر السابق]
                        FROM dbo.tblBuyMaterials h LEFT JOIN dbo.tblAccounts a ON a.ID=h.invoicePushAccountID
                        LEFT JOIN dbo.tblAccounts fees ON fees.ID=h.ajoorPushAccountID
                        LEFT JOIN dbo.tblAccounts s ON s.ID=h.moredAccountID LEFT JOIN dbo.tblCurrencies c ON c.ID=h.currencyID
                        LEFT JOIN dbo.tblMaterials m ON m.ID=h.materialID WHERE h.EntryID=@id;
                        SELECT a.AccountName [حساب الأجر],d.amount [الأجر],c.CurrencyName [عملة الأجر],d.notes [بيان الأجر]
                        FROM dbo.tblAjoor d LEFT JOIN dbo.tblAccounts a ON a.ID=d.accountID
                        LEFT JOIN dbo.tblCurrencies c ON c.ID=d.currencyID WHERE d.EntryID=@id ORDER BY d.accountID,d.currencyID,d.amount;" + tank;
                case "رصيد افتتاحي مشتقات نفطية":
                    return @"SELECT m.materialName [المادة],h.quantity [الكمية],h.buyPrice [سعر الشراء],h.amount [القيمة],
                        a.AccountName [الحساب] FROM dbo.tblFirstAmountMaterials h LEFT JOIN dbo.tblMaterials m ON m.ID=h.materialID
                        LEFT JOIN dbo.tblAccounts a ON a.ID=h.firstAccountID WHERE h.EntryID=@id;" + tank;
                case "تسوية المخزون":
                    return @"SELECT m.materialName [المادة],h.sysQuantity [كمية النظام],h.currentQuantity [الكمية الحالية],
                        h.deffQuantity [الفرق],a.AccountName [حساب الفارق] FROM dbo.tblSettlement h
                        LEFT JOIN dbo.tblMaterials m ON m.ID=h.materialID LEFT JOIN dbo.tblAccounts a ON a.ID=h.deffAccountID
                        WHERE h.EntryID=@id;" + tank;
                case "فارق تغيير اسعار البيع":
                    return @"SELECT m.materialName [المادة],h.quantity [الكمية],h.currentprice [السعر السابق],h.newPrice [السعر الجديد],
                        h.deffPrice [فارق السعر],h.deffAmount [فارق القيمة],h.deptAmount [القيمة المعتمدة],
                        approved.AccountName [حساب المبلغ],h.paidAmount [الباقي],balance.AccountName [حساب الباقي],
                        a.AccountName [جهة الإشعار],c.CurrencyName [العملة] FROM dbo.tblChangePrice h
                        LEFT JOIN dbo.tblMaterials m ON m.ID=h.materialID LEFT JOIN dbo.tblAccounts a ON a.ID=h.moredID
                        LEFT JOIN dbo.tblAccounts approved ON approved.ID=h.deptAccountID
                        LEFT JOIN dbo.tblAccounts balance ON balance.ID=h.paidAccount
                        LEFT JOIN dbo.tblCurrencies c ON c.ID=h.currencyId WHERE h.EntryID=@id;";
                default: return "";
            }
        }

        public static string RunEntryChange(string sql, long entry, string action = "حذف", long? detail = null)
        {
            try
            {
                using var db = dataAccessLayer.CreateConnection();
                BranchDatabase.Open(db);
                using var transaction = db.BeginTransaction(IsolationLevel.Serializable);
                var history = CaptureEntry(transaction, entry, detail) ?? throw new InvalidOperationException("اختر قيداً صحيحاً.");
                using var command = BranchDatabase.WriteCommand(sql, db, transaction);
                command.ExecuteNonQuery();
                history.Complete(action);
                transaction.Commit();
                return "ok";
            }
            catch (Exception ex) { return ex.Message; }
        }
    }
}
