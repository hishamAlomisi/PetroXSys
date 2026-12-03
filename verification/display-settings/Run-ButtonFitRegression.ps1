param([string]$Runtime=(Join-Path $PSScriptRoot '../../artifacts/Release'),[string]$Output=(Join-Path $PSScriptRoot 'button-fit'))
$ErrorActionPreference='Stop'
$taskExe=Join-Path $PSScriptRoot 'ButtonFitRegression.exe'
& (Join-Path $env:WINDIR 'Microsoft.NET/Framework/v4.0.30319/csc.exe') /nologo /target:exe /platform:x86 ('/out:'+$taskExe) /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.Core.dll (Join-Path $PSScriptRoot 'ButtonFitRegression.cs')
if($LASTEXITCODE -ne 0){throw 'Button fit verification compilation failed.'}
New-Item -ItemType Directory -Path $Output -Force | Out-Null
$taskLog=Join-Path $Output 'run.log'
& $taskExe ([IO.Path]::GetFullPath($Runtime)) ([IO.Path]::GetFullPath($Output)) *> $taskLog
Get-Content -LiteralPath $taskLog
if($LASTEXITCODE -ne 0){throw 'Button fit verification failed.'}
