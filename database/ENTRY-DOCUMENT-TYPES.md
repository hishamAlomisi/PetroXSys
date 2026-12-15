# أنواع مستندات القيود

تستخدم مرشحات المستندات `dataAcess.EntryDocumentTypes`، ويأتي عنصر
`<<كافة المستندات>>` أولاً. الأسماء هي قيم `tblEntries.DocType` الفعلية،
بعد إزالة المسافات الخارجية والتكرار. لا تغيّر المرشحات بيانات القيود المحفوظة.
يصحّح [تحديث سند القيد بين الفروع](BRANCH-JOURNAL.md) نوع المستند في رأسَي القيد القديم المكتمل فقط.

| مسار الإضافة | أسماء المستندات |
| --- | --- |
| `forms/ReceiptStore.cs` وإجراءات `sp_AddReciveFound` | قبض عملاء |
| `forms/frmSpending.cs` وإجراءات `sp_AddSpeandingFound` | صرف عملاء |
| `forms/MultiReceiptStore.cs`، البارامتر `@type` | سند قبض متعدد، سند صرف متعدد |
| `forms/BranchSpendingStore.cs`، مسارا الصرف والقبض المشتركان | سند صرف بين الفروع، سند قبض بين الفروع، قيد بعيد |
| `forms/BranchJournalStore.cs` | سند قيد بين الفروع لتفاصيل فرع الإصدار، وقيد بعيد لتفاصيل الفرع المقابل |
| `forms/frmSimpleTies.cs`، `forms/frm_Emploies.cs`، `sp_AddSimpleTise` | قيد بسيط |
| `forms/frmMixTies.cs`، `BL/cls_getAccounts.cs`، `sp_MixesTies` و`sp_AddMixTise` ونداءاتهما | قيد مزدوج، رصيد افتتاحي |
| `forms/frmFirstAmounts.cs` | رصيد افتتاحي |
| `sp_AddFundInventory` في `Maintenance/002-branch-data.sql` و`004-branch-procedure-writes.sql` | جرد الصندوق |
| `forms/frmBuyCurrencies.cs`، `forms/frmSellCurrencies.cs` | شراء العملات، بيع العملات |
| إجراءات العملات في `BL/newDataBase.cs` و`BL/salsePoints_databaseTables.cs` و`Maintenance/002` و`004` و`005-configured-currency-accounts.sql` | شراء عملة، بيع عملة |
| `PL/frmDailySalse2.cs`، `PL/frmDailySalse3.cs` | عمليات البيع اليومية |
| `PL/frmReturnsMaterials.cs` | فاتورة مرتجع مبيعات |
| `PL/frmBuies.Posting.cs` | فاتورة مشتريات |
| `PL/frmSpecialBuies.cs`، الثابت `IncomingDocumentType` | فاتورة مشتريات مشتقات |
| `PL/frmImportMaterials.cs` | فاتورة توريد مشتقات |
| `PL/frmSettlement.cs` | تسوية المخزون |
| `PL/frmChangePrices.cs` | فارق تغيير اسعار البيع |
| `PL/frmFirstAmountMaterials.cs` | رصيد افتتاحي مشتقات نفطية |

شملت المراجعة استعلامات الإضافة المباشرة، ومولّد
`queries/insertQuery.q2_insertEntries` وجميع نداءاته، وبارامترات
`SqlCommand`، والإجراءات المخزنة ومصادر إنشائها وترقيتها.
كل الإضافات الموجودة حالياً تسمي الأعمدة، ويحتل `DocType` المرتبة الثالثة
في قوائم الأعمدة والقيم. تمرر إجراءات القيود المركبة `@process_type`؛
تحدد نداءاتها قيمتي قيد مزدوج ورصيد افتتاحي.

المرشحات المشتركة: نقدية الصناديق، اليومية، سجل العمليات، مستندات الصناديق،
كشف الحساب، وقائمة مستندات إشعارات الحسابات. يحتفظ كشف الحساب أيضاً
بإضافة أسماء الجرد الموجودة في قاعدة البيانات لتوافق الإصدارات المثبتة.
تستخدم مرشحات اليومية ونقدية الصناديق مطابقة اسم المستند بالكامل؛ تعامل
SQL Server المسافات النهائية القديمة على أنها متساوية في هذه المقارنة.

عند إضافة مسار ترحيل ينتج نوع مستند جديد، أضف قيمته إلى `EntryDocumentTypes.Names`.
