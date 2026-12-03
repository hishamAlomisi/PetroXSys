param([string]$Server='.',[string]$Runtime=(Join-Path $PSScriptRoot '../../artifacts/Release'),[string]$Output=(Join-Path $env:TEMP 'PetroX-multiple-receipt'))
$ErrorActionPreference='Stop'
$taskWorkspace=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$taskFolder=Join-Path $taskWorkspace ('verification/multi-receipt-sql-'+[guid]::NewGuid().ToString('N'))
$taskExe=Join-Path $env:TEMP ('PetroX-MultiReceipt-Sql-'+[guid]::NewGuid().ToString('N')+'.exe')
$taskCompiler=Join-Path $env:WINDIR 'Microsoft.NET/Framework/v4.0.30319/csc.exe'
New-Item -ItemType Directory -Path $Output -Force | Out-Null
try {
    & $taskCompiler /nologo /platform:x86 /target:exe ('/out:'+$taskExe) ('/reference:'+(Join-Path $Runtime 'dataAcess.dll')) /reference:System.dll /reference:System.Core.dll /reference:System.Data.dll /reference:System.Windows.Forms.dll (Join-Path $PSScriptRoot 'MultiReceiptSqlRegression.cs') (Join-Path $PSScriptRoot 'NavigationOrderSqlRegression.cs')
    if($LASTEXITCODE -ne 0){throw 'SQL regression compilation failed.'}
    & $taskExe ([IO.Path]::GetFullPath($Runtime)) $Server $taskFolder $taskWorkspace ([IO.Path]::GetFullPath($Output)) *> (Join-Path $Output 'multiple-receipt-sql.log')
    $taskCode=$LASTEXITCODE;Get-Content -LiteralPath (Join-Path $Output 'multiple-receipt-sql.log') -Tail 35
    if($taskCode -ne 0){throw 'SQL regression failed.'}
} finally {
    if(Test-Path -LiteralPath $taskExe){Remove-Item -LiteralPath $taskExe}
    if((Test-Path -LiteralPath $taskFolder) -and -not (Get-ChildItem -LiteralPath $taskFolder -Force)){Remove-Item -LiteralPath $taskFolder}
}
