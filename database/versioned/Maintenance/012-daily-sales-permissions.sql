-- The desktop updater also synchronizes the full catalog during migration 011.
-- Include the parent chain for installations applying the SQL scripts directly.
-- Grants are opt-in. A profile with every previous action checked still has no
-- grant for either new key. Reapplying the script preserves later assignments.
SET XACT_ABORT ON;

INSERT dbo.tblPermissionCatalog(PermissionKey, ParentKey, Caption, SortIndex)
SELECT v.PermissionKey, v.ParentKey, v.Caption, v.SortIndex
FROM (VALUES
    (N'all', NULL, N'كافة الصلاحيات', 0),
    (N'menu.Station', N'all', N'نظام المحطات', 2),
    (N'screen.frmDailySalse3', N'menu.Station', N'فاتورة المبيعات اليومية', 0),
    (N'screen.frmDailySalse3.EditPrice', N'screen.frmDailySalse3', N'تعديل السعر', 7),
    (N'screen.frmDailySalse3.SelectWorker', N'screen.frmDailySalse3', N'اختيار العامل', 8)
) AS v(PermissionKey, ParentKey, Caption, SortIndex)
WHERE NOT EXISTS (SELECT 1 FROM dbo.tblPermissionCatalog p WHERE p.PermissionKey=v.PermissionKey COLLATE Latin1_General_100_BIN2);

UPDATE dbo.tblPermissionCatalog SET SortIndex=9
WHERE PermissionKey=N'screen.frmDailySalse3.DifferentDate' AND SortIndex=7;
