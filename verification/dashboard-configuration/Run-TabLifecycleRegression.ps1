param([string]$Runtime=(Join-Path $PSScriptRoot '../../artifacts/Release'))
$ErrorActionPreference='Stop'
$taskCompiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
$taskExe=Join-Path $PSScriptRoot 'TabLifecycleRegression.exe'
& $taskCompiler /nologo /target:exe /platform:x86 ('/out:'+$taskExe) /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.Core.dll (Join-Path $PSScriptRoot 'TabLifecycleRegression.cs')
if($LASTEXITCODE -ne 0){throw 'Tab lifecycle compilation failed.'}
& $taskExe ([IO.Path]::GetFullPath($Runtime)) *> (Join-Path $PSScriptRoot 'tab-lifecycle.log')
if($LASTEXITCODE -ne 0){Get-Content -LiteralPath (Join-Path $PSScriptRoot 'tab-lifecycle.log');throw 'Tab lifecycle regression failed.'}
Get-Content -LiteralPath (Join-Path $PSScriptRoot 'tab-lifecycle.log')
