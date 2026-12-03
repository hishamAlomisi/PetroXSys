param([string]$Runtime=(Join-Path $PSScriptRoot '../../artifacts/Release'),[string]$Output=(Join-Path $PSScriptRoot 'period-statement-qa'))
$ErrorActionPreference='Stop'
New-Item -ItemType Directory -Path $Output -Force | Out-Null
$taskCompiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
$taskExe=Join-Path $PSScriptRoot 'PeriodStatementRegression.exe'
& $taskCompiler /nologo /target:exe /platform:x86 ('/out:'+$taskExe) /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.Core.dll /reference:System.Data.dll /reference:System.Web.Extensions.dll (Join-Path $PSScriptRoot 'PeriodStatementRegression.cs')
if($LASTEXITCODE -ne 0){throw 'Period/statement verification compilation failed.'}
& $taskExe ([IO.Path]::GetFullPath($Runtime)) ([IO.Path]::GetFullPath($Output)) *> (Join-Path $Output 'run.log')
if($LASTEXITCODE -ne 0){Get-Content -LiteralPath (Join-Path $Output 'run.log');throw 'Period/statement verification failed.'}
Get-Content -LiteralPath (Join-Path $Output 'run.log')
