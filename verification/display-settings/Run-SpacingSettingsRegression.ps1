param(
 [string]$Runtime=(Join-Path $PSScriptRoot '../../artifacts/Release'),
 [string]$Output=$PSScriptRoot
)
$ErrorActionPreference='Stop'
$taskCompiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
$taskExe=Join-Path $PSScriptRoot 'SpacingSettingsRegression.exe'
& $taskCompiler /nologo /target:exe /platform:x86 ('/out:'+[IO.Path]::GetFullPath($taskExe)) /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Xml.Linq.dll ([IO.Path]::GetFullPath((Join-Path $PSScriptRoot 'SpacingSettingsRegression.cs')))
if($LASTEXITCODE -ne 0){throw 'Spacing settings verification compilation failed.'}
& $taskExe ([IO.Path]::GetFullPath($Runtime)) ([IO.Path]::GetFullPath($Output)) *> (Join-Path $PSScriptRoot 'spacing-settings-regression.log')
if($LASTEXITCODE -ne 0){Get-Content -LiteralPath (Join-Path $PSScriptRoot 'spacing-settings-regression.log') -Tail 35;throw 'Spacing settings verification failed.'}
Get-Content -LiteralPath (Join-Path $PSScriptRoot 'spacing-settings-regression.log')
