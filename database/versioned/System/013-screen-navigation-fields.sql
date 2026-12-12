SET XACT_ABORT ON;

IF OBJECT_ID(N'dbo.tblScreenNavigationOrder', N'U') IS NULL RETURN;

DECLARE @currencyPrefix nvarchar(100)=N'wpf:currencyVoucherScreen/record/';
DECLARE @customerPrefix nvarchar(100)=N'wpf:customerVoucherScreen/record/';
DECLARE @receiptPrefix nvarchar(100)=N'wpf:receiptScreen/record/';
DECLARE @vouchers TABLE (ScreenKey nvarchar(180) PRIMARY KEY, Prefix nvarchar(100));
INSERT @vouchers VALUES
    (N'dataAcess.forms.frmBuyCurrencies', @currencyPrefix),
    (N'dataAcess.forms.frmSellCurrencies', @currencyPrefix),
    (N'dataAcess.forms.frmSimpleTies', @customerPrefix),
    (N'dataAcess.forms.frmSpending', @customerPrefix),
    (N'dataAcess.forms.frmRecivingFound', @receiptPrefix);

DECLARE @aliases TABLE (Prefix nvarchar(100), Editor nvarchar(50), CurrentPath nvarchar(60));
INSERT @aliases VALUES
    (@currencyPrefix,N'txtAmount',N'Amount'), (@currencyPrefix,N'cmbAccount',N'Account'),
    (@currencyPrefix,N'txtNote',N'Notes'), (@currencyPrefix,N'cmbCurrencies',N'Currency'),
    (@currencyPrefix,N'txtPrice',N'Price'), (@currencyPrefix,N'cmbValueCurrency',N'ValueCurrency'),
    (@currencyPrefix,N'txtValueAmount',N'ValueAmount'), (@currencyPrefix,N'dtpDate',N'EntryDate'),
    (@currencyPrefix,N'cmbCustomer',N'Customer'),
    (@customerPrefix,N'txtAmount',N'MoneyRow/Amount'), (@customerPrefix,N'cmbCurrencies',N'MoneyRow/Currency'),
    (@customerPrefix,N'cmbFromAccount',N'FirstAccountField/FirstAccount'), (@customerPrefix,N'cmbFund',N'FirstAccountField/FirstAccount'),
    (@customerPrefix,N'cmbToAccount',N'SecondAccountField/SecondAccount'), (@customerPrefix,N'cmbAccount',N'SecondAccountField/SecondAccount'),
    (@customerPrefix,N'txtNote',N'Notes'), (@customerPrefix,N'dtpDate',N'EntryDate'),
    (@customerPrefix,N'txtMnawlat',N'HandlerField/Handler'),
    (@receiptPrefix,N'txtAmount',N'MoneyRow/Amount'), (@receiptPrefix,N'cmbCurrencies',N'MoneyRow/Currency'),
    (@receiptPrefix,N'cmbFund',N'Fund'), (@receiptPrefix,N'cmbAccount',N'Account'),
    (@receiptPrefix,N'txtNote',N'Notes'), (@receiptPrefix,N'dtpDate',N'EntryDate'),
    (@receiptPrefix,N'txtMnawlat',N'Handler');

-- Retain the saved positions when an editor moved from WinForms to its WPF voucher.
;WITH Candidates AS
(
    SELECT n.ScreenKey,n.FieldKey,v.Prefix+a.CurrentPath AS CurrentKey,
           ROW_NUMBER() OVER (PARTITION BY n.ScreenKey,v.Prefix+a.CurrentPath ORDER BY n.SortOrder) AS Priority
    FROM dbo.tblScreenNavigationOrder n
    JOIN @vouchers v ON v.ScreenKey=n.ScreenKey
    JOIN @aliases a ON a.Prefix=v.Prefix
    WHERE n.FieldKey LIKE N'native:%' AND (n.FieldKey=N'native:'+a.Editor OR n.FieldKey LIKE N'%/'+a.Editor)
)
UPDATE n SET FieldKey=c.CurrentKey
FROM dbo.tblScreenNavigationOrder n
JOIN Candidates c ON c.ScreenKey=n.ScreenKey AND c.FieldKey=n.FieldKey AND c.Priority=1
WHERE NOT EXISTS (SELECT 1 FROM dbo.tblScreenNavigationOrder saved
                  WHERE saved.ScreenKey=c.ScreenKey AND saved.FieldKey=c.CurrentKey);

DELETE n
FROM dbo.tblScreenNavigationOrder n
CROSS APPLY (VALUES (SUBSTRING(n.FieldKey,CHARINDEX(N':',n.FieldKey)+1,240))) keyPath(Path)
CROSS APPLY (VALUES (LOWER(REPLACE(RIGHT(keyPath.Path,CHARINDEX(N'/',REVERSE(keyPath.Path)+N'/')-1),N'_',N'')))) editor(Name)
WHERE (n.ScreenKey LIKE N'Station[_]System.%' OR n.ScreenKey LIKE N'dataAcess.%')
AND
(
    (n.FieldKey NOT LIKE N'native:%' AND n.FieldKey NOT LIKE N'wpf:%')
    OR editor.Name IN (N'cmbshow',N'cmbshowby',N'cmbperiod',N'cmboneshowtype',N'dtp2',N'dtp1',N'dtpto1',N'dtpshow',
                       N'dtpsale',N'dtpsale2',N'dtpselected',N'dtpselected2',N'dtponeselected',N'dtponeselected2',
                       N'showdate',N'filterdate',N'modecontrol',N'datecontrol',N'historyenddate',N'historymode',N'historydate',
                       N'chkuser',N'chkwithmydata',N'useronly')
    OR editor.Name LIKE N'cmbshowtype%'
    OR n.FieldKey LIKE N'%voucherDataSources/%'
    OR (n.FieldKey LIKE N'native:%' AND
        ((editor.Name LIKE N'btn%' AND editor.Name NOT IN (N'btnallaccounts',N'btnoneaccount',N'btntotales',N'btndetails'))
         OR editor.Name LIKE N'button%' OR editor.Name LIKE N'lookup%'))
    OR (n.FieldKey LIKE N'native:%' AND EXISTS (SELECT 1 FROM @vouchers v WHERE v.ScreenKey=n.ScreenKey))
    OR (n.FieldKey LIKE N'wpf:%' AND editor.Name IN (N'branch',N'number') AND
        EXISTS (SELECT 1 FROM @vouchers v WHERE v.ScreenKey=n.ScreenKey))
    OR (n.ScreenKey=N'dataAcess.forms.frmSimpleTies' AND editor.Name=N'handler')
    OR (n.ScreenKey=N'Station_System.PL.frm_Users' AND editor.Name=N'cmbusergroup')
    OR (n.ScreenKey=N'Station_System.PL.frm_AccountsCeiling' AND editor.Name IN (N'cmbgroup',N'cmbaccountsgroups'))
);

;WITH Duplicates AS
(
    SELECT *,ROW_NUMBER() OVER (PARTITION BY ScreenKey,LOWER(FieldKey) ORDER BY SortOrder) AS DuplicateRank
    FROM dbo.tblScreenNavigationOrder
    WHERE ScreenKey LIKE N'Station[_]System.%' OR ScreenKey LIKE N'dataAcess.%'
)
DELETE FROM Duplicates WHERE DuplicateRank>1;
