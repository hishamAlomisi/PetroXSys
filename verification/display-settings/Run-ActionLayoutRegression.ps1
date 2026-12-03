param([string]$Runtime=(Join-Path $PSScriptRoot '../../artifacts/Release'),[string]$Output=(Join-Path $PSScriptRoot 'action-layout'))
$ErrorActionPreference='Stop'
$taskExe=Join-Path $PSScriptRoot 'ActionLayoutRegression.exe'
& (Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe') /nologo /target:exe /platform:x86 ('/out:'+$taskExe) /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.Core.dll (Join-Path $PSScriptRoot 'ActionLayoutRegression.cs')
if($LASTEXITCODE -ne 0){throw 'Action layout verification compilation failed.'}
New-Item -ItemType Directory -Path $Output -Force | Out-Null
$taskLog=Join-Path $Output 'run.log'
& $taskExe ([IO.Path]::GetFullPath($Runtime)) ([IO.Path]::GetFullPath($Output)) *> $taskLog
if($LASTEXITCODE -ne 0){Get-Content -LiteralPath $taskLog;throw 'Action layout verification failed.'}
Get-Content -LiteralPath $taskLog
