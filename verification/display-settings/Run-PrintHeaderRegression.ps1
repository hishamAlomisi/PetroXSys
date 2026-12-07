param([string]$Runtime=(Join-Path $PSScriptRoot '../../artifacts/Release'),[string]$Portrait='E:\Header.png',[string]$Landscape='E:\WideHeader.png',[string]$Output=(Join-Path $env:TEMP 'PetroX-print-headers'))
$ErrorActionPreference='Stop'
$taskRuntime=(Resolve-Path -LiteralPath $Runtime).Path
$taskRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$taskWork=Join-Path $env:TEMP ('PetroX-print-header-test-'+[Guid]::NewGuid().ToString('N'))
$null=New-Item -ItemType Directory -Path $taskWork
$taskExe=Join-Path $taskWork 'PrintHeaderRegression.exe'
$taskCompiler=Join-Path $env:WINDIR 'Microsoft.NET/Framework/v4.0.30319/csc.exe'
try {
    foreach($name in @('dataAcess.dll','Microsoft.ReportViewer.Common.dll','Microsoft.ReportViewer.WinForms.dll','Microsoft.ReportViewer.ProcessingObjectModel.dll','Microsoft.SqlServer.Types.dll')){Copy-Item -LiteralPath (Join-Path $taskRuntime $name) -Destination $taskWork}
    Copy-Item -LiteralPath (Join-Path $taskRuntime 'PetroX.exe.config') -Destination ($taskExe+'.config')
    & $taskCompiler /nologo /target:exe /platform:x86 ("/out:$taskExe") /reference:System.Core.dll /reference:System.Data.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Xml.Linq.dll ("/reference:$taskRuntime/dataAcess.dll") ("/reference:$taskRuntime/Microsoft.ReportViewer.WinForms.dll") (Join-Path $PSScriptRoot 'PrintHeaderRegression.cs')
    if($LASTEXITCODE){throw 'Print header checks did not compile'}
    & $taskExe $taskRoot $Output $Portrait $Landscape
    if($LASTEXITCODE){throw 'Print header checks failed'}
} finally {
    $taskResolved=(Resolve-Path -LiteralPath $taskWork).Path
    if([IO.Path]::GetDirectoryName($taskResolved) -ne [IO.Path]::GetFullPath($env:TEMP).TrimEnd('\') -or [IO.Path]::GetFileName($taskResolved) -notmatch '^PetroX-print-header-test-[0-9a-f]{32}$'){throw 'Unexpected temporary cleanup path'}
    Remove-Item -LiteralPath $taskResolved -Recurse -Force
}
