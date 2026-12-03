param([string]$Runtime=(Join-Path $PSScriptRoot '../../artifacts/Release'),[string]$Output=(Join-Path $PSScriptRoot 'latest-date-focus'))
$ErrorActionPreference='Stop'
New-Item -ItemType Directory -Path $Output -Force | Out-Null
$taskCompiler=Join-Path $env:WINDIR 'Microsoft.NET/Framework/v4.0.30319/csc.exe'
$taskExe=Join-Path $PSScriptRoot 'DateFocusRegression.exe'
& $taskCompiler /nologo /target:exe /platform:x86 ('/out:'+$taskExe) /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll (Join-Path $PSScriptRoot 'DateFocusRegression.cs')
if($LASTEXITCODE -ne 0){throw 'Date focus regression compilation failed.'}
& $taskExe ([IO.Path]::GetFullPath($Runtime)) ([IO.Path]::GetFullPath($Output)) *> (Join-Path $PSScriptRoot 'date-focus.log')
if($LASTEXITCODE -ne 0){Get-Content -LiteralPath (Join-Path $PSScriptRoot 'date-focus.log') -Tail 30;throw 'Date focus regression failed.'}
Get-Content -LiteralPath (Join-Path $PSScriptRoot 'date-focus.log')
