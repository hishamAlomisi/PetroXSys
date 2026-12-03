param([string]$Runtime=(Join-Path $PSScriptRoot '../../artifacts/Release'),[string]$Output=(Join-Path $env:TEMP 'PetroX-multiple-receipt'))
$ErrorActionPreference='Stop'
New-Item -ItemType Directory -Path $Output -Force | Out-Null
$taskRun=Join-Path $env:TEMP ('PetroX-MultiReceipt-'+[guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $taskRun | Out-Null
$taskExe=Join-Path $taskRun 'Regression.exe'
$taskLibraries=Get-ChildItem -LiteralPath $Runtime -Filter 'Microsoft.ReportViewer.*.dll' | ForEach-Object {Copy-Item -LiteralPath $_.FullName -Destination $taskRun;Join-Path $taskRun $_.Name}
$taskCompiler=Join-Path $env:WINDIR 'Microsoft.NET/Framework/v4.0.30319/csc.exe'
$taskWpf=Join-Path (Split-Path $taskCompiler) 'WPF'
$taskReferences=@('WindowsBase','PresentationFramework','PresentationCore') | ForEach-Object { '/reference:'+(Join-Path $taskWpf ($_.ToString()+'.dll')) }
$taskReferences+=@('dataAcess','Microsoft.ReportViewer.WinForms','Microsoft.ReportViewer.Common') | ForEach-Object {'/reference:'+(Join-Path $Runtime ($_.ToString()+'.dll'))}
try {
    & $taskCompiler /nologo /target:exe /platform:x86 ('/out:'+$taskExe) /reference:System.dll /reference:System.Core.dll /reference:System.Data.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Xaml.dll @taskReferences (Join-Path $PSScriptRoot 'MultiReceiptRegression.cs')
    if($LASTEXITCODE -ne 0){throw 'Multiple receipt regression compilation failed.'}
    & $taskExe ([IO.Path]::GetFullPath($Runtime)) ([IO.Path]::GetFullPath($Output)) *> (Join-Path $Output 'multiple-receipt-regression.log')
    $taskCode=$LASTEXITCODE
    Get-Content -LiteralPath (Join-Path $Output 'multiple-receipt-regression.log') -Tail 24
    if($taskCode -ne 0){throw 'Multiple receipt regression failed.'}
} finally {
    foreach($taskFile in @($taskExe)+@($taskLibraries)){if(Test-Path -LiteralPath $taskFile){Remove-Item -LiteralPath $taskFile}}
    if(Test-Path -LiteralPath $taskRun){Remove-Item -LiteralPath $taskRun}
}
