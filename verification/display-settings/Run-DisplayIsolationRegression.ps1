param([string]$Runtime=(Join-Path $PSScriptRoot '../../artifacts/Release'),[string]$Output=(Join-Path $PSScriptRoot '../../../../display-isolation'))
$ErrorActionPreference='Stop'
$taskExe=Join-Path $PSScriptRoot 'DisplayIsolationRegression.exe'
& (Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe') /nologo /target:exe /platform:x86 ('/out:'+$taskExe) /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.Core.dll (Join-Path $PSScriptRoot 'DisplayIsolationRegression.cs')
if($LASTEXITCODE -ne 0){throw 'Display isolation compilation failed.'}
& $taskExe ([IO.Path]::GetFullPath($Runtime)) ([IO.Path]::GetFullPath($Output)) *> (Join-Path $PSScriptRoot 'isolation.log')
if($LASTEXITCODE -ne 0){Get-Content -LiteralPath (Join-Path $PSScriptRoot 'isolation.log');throw 'Display isolation regression failed.'}
Get-Content -LiteralPath (Join-Path $PSScriptRoot 'isolation.log')
