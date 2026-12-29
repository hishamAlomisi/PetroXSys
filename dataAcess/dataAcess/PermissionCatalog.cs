using System;
using System.Collections.Generic;

namespace dataAcess
{
    public sealed class PermissionNode
    {
        public string Key { get; }
        public string Caption { get; }
        public IReadOnlyList<PermissionNode> Children { get; }
        internal PermissionNode(string key, string caption, params PermissionNode[] children)
        {
            Key = key;
            Caption = caption;
            Children = Array.AsReadOnly(children);
        }
    }

    // Keys are persisted. Captions and the order of siblings may change independently of grants.
    public static class PermissionCatalog
    {
        private static readonly Dictionary<string, string> labels = new Dictionary<string, string>(StringComparer.Ordinal);
        private static readonly Dictionary<string, string> aliases = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["frm_RecivingFound"] = "frmRecivingFound",
            ["frm_SpeandingFound"] = "frmSpending",
            ["frm_SimpleTies"] = "frmSimpleTies",
            ["frm_sell_currencies"] = "frmSellCurrencies",
            ["frm_buy_currencies"] = "frmBuyCurrencies",
            ["frm_MixesTies"] = "frmMixTies",
            ["frm_StartsAmount"] = "frmFirstAmounts",
            ["frm_TankConsumptionHistory"] = "frm_TankConsumptionStart",
            ["frm_AddAccountsToGroups"] = "frm_AccountsGroups",
        };

        internal static string ScreenKey(string screen)
            => "screen." + (aliases.TryGetValue(screen, out string current) ? current : screen);

        // These operations also require a branch grant for a system administrator.
        public static bool RequiresExplicitGrant(string key)
            => key == "screen.frmDailySalse3.EditPrice" || key == "screen.frmDailySalse3.SelectWorker";

        internal static string Caption(string screen, string action)
        {
            string key = ScreenKey(screen) + (action == null ? "" : "." + action);
            return labels.TryGetValue(key, out string caption) ? caption : (action ?? screen);
        }

        private static PermissionNode Menu(string key, string caption, params PermissionNode[] children)
            => new PermissionNode("menu." + key, caption, children);

        private static PermissionNode Screen(string screen, string caption, string actions = null, bool dated = false)
        {
            string key = ScreenKey(screen);
            labels.Add(key, caption);
            var children = new List<PermissionNode>();
            if (actions == null) ModernActions.ByScreen.TryGetValue(screen, out actions);
            if (dated) actions += "|DifferentDate=الإضافة بتاريخ مختلف";
            if (!string.IsNullOrEmpty(actions))
            {
                foreach (string action in actions.Split('|'))
                {
                    var pair = action.Split('=');
                    string child = key + "." + pair[0];
                    labels.Add(child, pair[1]);
                    children.Add(new PermissionNode(child, pair[1]));
                }
            }
            return new PermissionNode(key, caption, children.ToArray());
        }

        public static PermissionNode Root { get; } = new PermissionNode("all", "كافة الصلاحيات",
            Menu("File", "ملف",
                Screen("NewDatabase", "قاعدة بيانات جديدة"),
                Screen("ConnectDatabase", "الاتصال بقاعدة البيانات"),
                Screen("Backup", "نسخ احتياطي للبيانات"),
                Screen("Restore", "استعادة نسخة احتياطية"),
                Screen("CurrentDatabase", "قاعدة البيانات الحالية"),
                Screen("ServerType", "استخدام كجهاز رئيسي -جهاز فرعي")),
            Menu("Accounts", "إدارة الحسابات",
                Screen("frm_accounts", "دليل الحسابات", "Add=إضافة|Edit=تعديل|Delete=حذف|PrintAll=طباعة الكل|PrintSelected=طباعة المحدد"),
                Screen("frm_PersonalInfo", "معلومات الحسابات", "Add=إضافة|Edit=تعديل|Delete=حذف|PrintAll=طباعة الكل|PrintSelected=طباعة المحدد"),
                Screen("frm_AccountNotifications", "إشعارات الحسابات", "Add=إضافة|Edit=تعديل|Delete=حذف|AddPhone=إضافة هاتف|RemovePhone=حذف هاتف"),
                Screen("frm_BranchDirectory", "إدارة الفروع"),
                Screen("frm_AccountsMatching", "مطابقة الارصدة", "Delete=حذف|Save=حفظ", dated: true),
                Screen("frm_AccountsCeiling", "تسقيف الحسابات", "Add=إضافة|Edit=تعديل|Delete=حذف|Bulk=إنزال الحسابات|ExceedCeiling=السماح بتجاوز سقف الحساب", dated: true),
                Screen("frm_ProtectedAccountException", "استثاء الحسابات المحمية بمجموعات", "Add=إضافة|Edit=تعديل|Delete=حذف"),
                Screen("frm_AccountsGroups", "مجموعات الحسابات", "Add=إضافة|Edit=تعديل|Delete=حذف|Members=إضافة الحسابات إلى المجموعة"),
                Screen("frm_DocumentFound", "دليل الصناديق", "Add=إضافة|Edit=تعديل|Delete=حذف"),
                Screen("frm_Document_inventory", "جرد الصناديق", "Add=إضافة|Edit=تعديل|Delete=حذف|Post=ترحيل الفارق|Unpost=إلغاء الترحيل|PrintAll=طباعة الكل|PrintSelected=طباعة المحدد", dated: true)),
            Menu("Station", "نظام المحطات",
                Screen("frmDailySalse3", "فاتورة المبيعات اليومية", dated: true),
                Screen("frmReturnsMaterials", "فاتورة مرتجع مبيعات", dated: true),
                Screen("frmSettlement", "شاشة تسوية المخزون", "Add=إضافة|Edit=تعديل|Delete=حذف", dated: true),
                Screen("frmSpecialBuies", "فاتورة المشتريات", "Add=إضافة|Edit=تعديل|Cancel=إلغاء الفاتورة|Print=طباعة الفاتورة|Distribution=توزيع الخزانات|Fees=إضافة اجور اخرى", dated: true),
                Screen("frmImportMaterials", "فاتورة توريد مشتقات نفطية", "New=جديد|Add=حفظ الفاتورة|Edit=تعديل الفاتورة|Cancel=إلغاء الفاتورة|AddDetail=إضافة صف|EditDetail=تعديل صف|DeleteDetail=حذف صف|Print=طباعة الفاتورة|Distribution=توزيع الخزانات", dated: true),
                Screen("frmBuies", "فاتورة المشتريات بدون اجور", "New=جديد|Add=حفظ الفاتورة|Edit=تعديل الفاتورة|Cancel=إلغاء الفاتورة|AddDetail=إضافة صف|EditDetail=تعديل صف|DeleteDetail=حذف صف|Print=طباعة الفاتورة|Distribution=توزيع الخزانات", dated: true),
                Screen("frmChangePrices", "تغيير سعر البيع للمواد", "Add=إضافة|Edit=تعديل|Delete=حذف", dated: true),
                Screen("frmFirstAmountMaterials", "الارصدة الافتتاحية للمواد", "Add=إضافة|Edit=تعديل|Delete=حذف|Distribution=توزيع الخزانات", dated: true),
                Screen("frmDailySalse2", "فاتورة بيع لمضخة واحدة", "New=جديد|Add=حفظ الفاتورة|Edit=تعديل الفاتورة|Cancel=إلغاء الفاتورة|AddDetail=إضافة صف|EditDetail=تعديل صف|DeleteDetail=حذف صف|Print=طباعة الفاتورة", dated: true),
                Screen("frmPumps", "تهيئة المواد والمضخات والعمال", "EditMaterial=تعديل مادة|DeleteMaterial=حذف مادة|AddMaterial=إضافة مادة|DeletePump=حذف مضخة|EditPump=تعديل مضخة|AddPump=إضافة مضخة|AddWorker=إضافة عامل|DeleteWorker=حذف عامل|EditWorker=تعديل عامل|DeleteLink=حذف ربط|AddLink=إضافة ربط|EditLink=تعديل ربط"),
                Screen("frm_TanksSetup", "تهيئة الخزانات", "Add=إضافة|Edit=تعديل|Delete=حذف|Fetch=جلب كمية المخزون|ExceedTank=السماح بتجاوز كميات الخزانات"),
                Screen("frm_TankTransfer", "تفريغ من خزان لآخر", "Add=تفريغ|Edit=تعديل|Delete=حذف", dated: true),
                Screen("frmStationMaterialIssue", "صرف كميات بين الفروع", "Add=إضافة|Edit=تعديل|Delete=حذف|Print=طباعة|Search=بحث|Refresh=تحديث|Exit=خروج", dated: true),
                Screen("frmStationMaterialReceipt", "توريد كميات بين الفروع", "Add=إضافة|Edit=تعديل|Delete=حذف|Print=طباعة|Search=بحث|Refresh=تحديث|Exit=خروج", dated: true),
                Screen("frm_TankConsumptionStart", "بدء الاستهلاك من خزان", "Add=حفظ|SelectAll=تحديد الكل|History=سجل الربط|EditHistory=تعديل الربط|DeleteHistory=حذف الربط", dated: true),
                Screen("TankBalance", "موازنة الخزانات")),
            Menu("Trust", "الأمانات",
                Screen("frmIncomMaterials", "اضافة كمية امانات جديدة", dated: true),
                Screen("frmSpendMaterial", "صرف كمية من الامانات", "Add=إضافة|Edit=تعديل|Delete=حذف", dated: true),
                Screen("frmAmanatReport", "تقارير الامانات", "Refresh=تحديث|PrintAll=طباعة الكل|PrintSelected=طباعة المحدد")),
            Menu("StationReports", "تقارير المحطات",
                Screen("frmReports", "تقرير حركة المبيعات", "Refresh=تحديث|PrintAll=طباعة الكل|PrintSelected=طباعة المحدد"),
                Screen("frmBuyReports", "تقرير حركة المشتريات", "Refresh=تحديث|PrintAll=طباعة الكل|PrintSelected=طباعة المحدد"),
                Screen("frmGeneralReport", "تقرير عام الحركة اليومية", "Refresh=تحديث|PrintAll=طباعة الكل|PrintSelected=طباعة المحدد"),
                Screen("frmStoreReport", "تقرير المخزون", "Refresh=تحديث|PrintAll=طباعة الكل|PrintSelected=طباعة المحدد"),
                Screen("frmAjoorReprt", "تقرير اجور وتكاليف شراء المشتقات", "Refresh=تحديث|PrintAll=طباعة الكل|PrintSelected=طباعة المحدد"),
                Screen("frm_TankQuantityReport", "تقرير كميات الخزانات", "Show=عرض|Refresh=تحديث|Print=طباعة|CancelBalance=إلغاء الموازنة")),
            Menu("Currency", "بيع وشراء العملات",
                Screen("frmBuyCurrencies", "شراء العملات", dated: true),
                Screen("frmSellCurrencies", "بيع العملات", dated: true),
                Screen("frm_SellsAndBuyReports", "تقارير البيع والشراء", "Refresh=تحديث|PrintAll=طباعة الكل|Account=حساب واحد|Detail=تفصيلي|Accounts=مجموعة الحسابات|Total=إجمالي"),
                Screen("frm_currencies", "دليل العملات", "Add=إضافة|Edit=تعديل|Delete=حذف")),
            Menu("Vouchers", "السندات",
                Screen("frmRecivingFound", "سند قبض عملاء", dated: true),
                Screen("frmSpending", "سند صرف عملاء", dated: true),
                Menu("BranchVouchers", "سندات الفروع",
                    Screen("frmBranchSpending", "سند صرف بين الفروع", dated: true),
                    Screen("frmBranchReceiving", "سند قبض بين الفروع", dated: true),
                    Screen("frmBranchJournal", "سند قيد بين الفروع", dated: true)),
                Screen("frmMultiReceipt", "سند قبض متعدد", dated: true),
                Screen("frmMultiSpending", "سند صرف متعدد", dated: true),
                Screen("frmSimpleTies", "القيود البسيطة", dated: true),
                Screen("frmMixTies", "القيود المزدوجة", "New=قيد جديد|Add=إضافة|Edit=تعديل|Delete=حذف|Cancel=إلغاء القيد|Post=ترحيل القيد|Unpost=إلغاء الترحيل|Print=طباعة", dated: true),
                Screen("frmFirstAmounts", "رصيد افتتاحي", "New=قيد جديد|Add=إضافة|Edit=تعديل|Delete=حذف|Cancel=إلغاء القيد|Post=ترحيل القيد|Unpost=إلغاء الترحيل|Print=طباعة", dated: true)),
            Menu("Reports", "تقارير دورية",
                Screen("frmAccountsReports", "تقرير كشف حساب", dated: true),
                Screen("frm_FoundAmounts", "نقدية الصناديق", "Refresh=تحديث|PrintAll=طباعة الكل|PrintSelected=طباعة المحدد"),
                Screen("frm_ProfessorNoteBook", "تقرير دفتر الاستاذ العام", "Refresh=تحديث|PrintAll=طباعة الكل|PrintSelected=طباعة المحدد"),
                Screen("frm_MonthAmounts", "تقرير الأرصدة الشهرية للحسابات", "Refresh=تحديث|PrintAll=طباعة الكل"),
                Screen("frm_History", "محفوظات العمليات", "Refresh=تحديث"),
                Screen("frm_CurrenciesExchDeffReport", "تقرير حسابات الفوارق", "Refresh=تحديث|PrintAll=طباعة الكل|PrintSelected=طباعة المحدد")),
            Menu("Financial", "تقارير مالية",
                Screen("frm_TrialBalance", "ميزان المراجعة", "Refresh=تحديث|PrintAll=طباعة الكل|PrintSelected=طباعة المحدد"),
                Screen("frm_arbahLock", "حساب الأرباح والخسائر", "Refresh=تحديث|PrintAll=طباعة الكل|Closing=قيود الاقفال|Difference=فوارق صرف العملات"),
                Screen("frm_MoniesCenterMenu", "قائمة المركز المالي", "Refresh=تحديث|PrintAll=طباعة الكل"),
                Screen("frm_ExchangeDefrent", "فوارق صرف العملات", "Post=ترحيل قيد الفوارق|Show=عرض", dated: true),
                Screen("frm_ConstLocks", "قيود الإقفال", "Refresh=تحديث|PrintAll=طباعة الكل|PrintSelected=طباعة المحدد|Lock=إقفال|Profit=حساب الأرباح والخسائر|Difference=فوارق صرف العملات", dated: true)),
            Menu("Security", "الحماية",
                Screen("frm_UsersGroups", "ادارة مجموعات المستخدمين", "Add=إضافة|Edit=تعديل|Delete=حذف"),
                Screen("frm_Users", "ادارة المستخدمين", "Add=إضافة|Edit=تعديل|Delete=حذف|ResetPassword=اعادة تصفير كلمة المرور|ViewOthers=عرض سجلات المستخدمين الآخرين"),
                Screen("frm_UserBranches", "ربط المستخدمين بالفروع"),
                Screen("frm_permissions", "ادارة الصلاحيات", "Save=حفظ الصلاحيات|UseGroup=الرجوع إلى صلاحيات المجموعة"),
                Screen("frm_ChangePassword", "تغيير كلمة المرور", "Save=تغيير كلمة المرور")),
            Menu("Settings", "تهيئة",
                Screen("frm_BasicSystemSettings", "التهيئة الأساسية للنظام", "Save=حفظ"),
                Screen("frm_ReportHeaderSettings", "إعدادات ترويسة التقارير", "Save=حفظ|Reset=استخدام ترويسة الإدارة"),
                Screen("frm_DisplaySettings", "إعدادات العرض", "Save=حفظ|ScreenColor=لون الشاشة|GridColor=لون الجدول|FieldColor=لون حدود الحقول|Foreground=لون النص|Background=لون الخلفية|Spacing=التباعد|Reset=استعادة الإعدادات الافتراضية"),
                Screen("frm_DashboardItems", "تهيئة عناصر الإحصائية", "New=جديد|Add=إضافة|Edit=تعديل|Delete=حذف|Pick=اختيار الحسابات"),
                Screen("frm_DashboardPermissions", "صلاحيات الإحصائية", "Save=حفظ|EditItem=تعديل العنصر"),
                Screen("frmDakhl", "الاعدادات", "Save=حفظ|Server=اعدادات السيرفر"),
                Screen("frm_BranshesAccounts", "حسابات مجموعات المستخدمين", "Add=إضافة|Edit=تعديل|Delete=حذف"),
                Screen("UpdateDatabase", "تحديث البيانات"),
                Screen("frm_dashboard", "لوحة الإحصائيات")),
            Menu("Misc", "أخرى",
                Screen("frm_Emploies", "دليل الموظفين", "Add=إضافة|Edit=تعديل|Delete=حذف|Post=ترحيل قيد الرواتب|Review=فحص الرواتب", dated: true),
                Screen("PersonalInformation", "معلومات شخصية", "Add=إضافة|Edit=تعديل|Delete=حذف|PrintAll=طباعة الكل|PrintSelected=طباعة المحدد"),
                Screen("frm_LockProsesses", "قفل العمليات", "Add=قفل العمليات|Delete=حذف الإقفال", dated: true)),
            Menu("OtherPermissions", "صلاحيات أخرى"));
    }
}
