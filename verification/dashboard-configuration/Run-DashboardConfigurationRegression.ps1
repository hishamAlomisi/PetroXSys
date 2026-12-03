param(
 [string]$Runtime=(Join-Path $PSScriptRoot '../../artifacts/Release'),
 [string]$Output=$PSScriptRoot
)
$ErrorActionPreference='Stop'
$Runtime=[IO.Path]::GetFullPath($Runtime)
$taskCompiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
$taskExe=Join-Path $PSScriptRoot 'DashboardConfigurationRegression.exe'
& $taskCompiler /nologo /target:exe /platform:x86 ('/out:'+[IO.Path]::GetFullPath($taskExe)) ('/reference:'+(Join-Path $Runtime 'PetroX.exe')) ('/reference:'+(Join-Path $Runtime 'dataAcess.dll')) /reference:System.Data.dll /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll ([IO.Path]::GetFullPath((Join-Path $PSScriptRoot 'DashboardConfigurationRegression.cs')))
if($LASTEXITCODE -ne 0){throw 'Dashboard configuration regression compilation failed.'}
& $taskExe $Runtime ([IO.Path]::GetFullPath($Output)) *> (Join-Path $PSScriptRoot 'configuration-ui.log')
if($LASTEXITCODE -ne 0){Get-Content -LiteralPath (Join-Path $PSScriptRoot 'configuration-ui.log') -Tail 45;throw 'Dashboard configuration regression failed.'}
Get-Content -LiteralPath (Join-Path $PSScriptRoot 'configuration-ui.log')
