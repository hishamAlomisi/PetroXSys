[CmdletBinding(DefaultParameterSetName='All')]
param(
    [string]$Runtime=(Join-Path $PSScriptRoot '../../artifacts/Release'),
    [string]$Output,
    [Parameter(ParameterSetName='Statements')][switch]$StatementsOnly,
    [Parameter(ParameterSetName='AccountStatement')][switch]$AccountStatementOnly,
    [Parameter(ParameterSetName='DateFilters')][switch]$DateFiltersOnly,
    [Parameter(ParameterSetName='NativeScreens')][switch]$NativeScreensOnly,
    [Parameter(ParameterSetName='Journals')][switch]$JournalsOnly,
    [Parameter(ParameterSetName='StatementDocuments')][switch]$StatementDocumentsOnly,
    [Parameter(ParameterSetName='NavigationOrders')][switch]$NavigationOrdersOnly,
    [Parameter(ParameterSetName='Vouchers')][switch]$VouchersOnly,
    [Parameter(ParameterSetName='CurrencyVouchers')][switch]$CurrencyVouchersOnly,
    [Parameter(ParameterSetName='QuickSales')][switch]$QuickSalesOnly,
    [Parameter(ParameterSetName='AccountInformation')][switch]$AccountInformationOnly,
    [Parameter(ParameterSetName='StationEntries')][switch]$StationEntriesOnly,
    [Parameter(ParameterSetName='PurchaseHistory')][switch]$PurchaseHistoryOnly,
    [Parameter(ParameterSetName='SinglePumpHistory')][switch]$SinglePumpHistoryOnly,
    [Parameter(ParameterSetName='NotesFilters')][switch]$NotesFiltersOnly,
    [Parameter(ParameterSetName='ReceiptZoom')][switch]$ReceiptZoomOnly
)
$ErrorActionPreference='Stop'
if(!$Output){$Output=Join-Path $PSScriptRoot $(if($ReceiptZoomOnly){'design-scale-80'}elseif($VouchersOnly){'voucher-layout'}else{'latest'})}
New-Item -ItemType Directory -Path $Output -Force | Out-Null
$taskExe=Join-Path $env:TEMP ('PetroX-MenuLayout-'+[guid]::NewGuid().ToString('N')+'.exe')
$taskCompiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
$taskWpf=Join-Path (Split-Path $taskCompiler) 'WPF'
$taskWpfReferences=@('WindowsBase','PresentationFramework','PresentationCore','WindowsFormsIntegration') | ForEach-Object {"/reference:$taskWpf/$_.dll"}
$taskFiles=@('MenuLayoutRegression.cs','VoucherLayoutRegression.cs','CustomerVoucherRegression.cs','CurrencyVoucherRegression.cs','QuickSalesLayoutRegression.cs','PersonalInformationLayoutRegression.cs','StationEntryLayoutRegression.cs','PurchaseHistoryLayoutRegression.cs','SinglePumpHistoryLayoutRegression.cs','NotesFilterLayoutRegression.cs','JournalEntryLayoutRegression.cs','StatementDocumentRegression.cs','NavigationOrderRegression.cs','AccountStatementWpfRegression.cs','DateFilterRegression.cs','NativeScreenRollbackRegression.cs') | ForEach-Object {Join-Path $PSScriptRoot $_}
$taskArguments=@([IO.Path]::GetFullPath($Runtime),[IO.Path]::GetFullPath($Output))
if($StatementsOnly){$taskArguments+='--statements'}
if($AccountStatementOnly){$taskArguments+='--account-statement'}
if($DateFiltersOnly){$taskArguments+='--date-filters'}
if($NativeScreensOnly){$taskArguments+='--native-screens'}
if($VouchersOnly){$taskArguments+='--vouchers'}
if($CurrencyVouchersOnly){$taskArguments+='--currency-vouchers'}
if($QuickSalesOnly){$taskArguments+='--quick-sales'}
if($AccountInformationOnly){$taskArguments+='--account-information'}
if($StationEntriesOnly){$taskArguments+='--station-entries'}
if($PurchaseHistoryOnly){$taskArguments+='--purchase-history'}
if($SinglePumpHistoryOnly){$taskArguments+='--single-pump-history'}
if($NotesFiltersOnly){$taskArguments+='--notes-filters'}
if($ReceiptZoomOnly){$taskArguments+='--receipt-zoom'}
if($JournalsOnly){$taskArguments+='--journals'}
if($StatementDocumentsOnly){$taskArguments+='--statement-documents'}
if($NavigationOrdersOnly){$taskArguments+='--navigation-orders'}
try {
    & $taskCompiler /nologo /target:exe /platform:x86 ('/out:'+$taskExe) ('/reference:'+(Join-Path $Runtime 'dataAcess.dll')) /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.Core.dll /reference:System.Data.dll /reference:System.Xaml.dll @taskWpfReferences @taskFiles
    if($LASTEXITCODE -ne 0){throw 'Menu layout regression compilation failed.'}
    $taskLog=Join-Path $Output 'menu-layout-regression.log'
    & $taskExe @taskArguments *> $taskLog
    $taskCode=$LASTEXITCODE
    Get-Content -LiteralPath $taskLog -Tail 30
    if($taskCode -ne 0){throw ('Menu layout regression failed; see '+$taskLog)}
} finally {
    if(Test-Path -LiteralPath $taskExe){Remove-Item -LiteralPath $taskExe}
}
