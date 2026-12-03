param([string]$Runtime=(Join-Path $PSScriptRoot '../../artifacts/Release'),[string]$Output=(Join-Path $PSScriptRoot 'header-layout-qa'))
$ErrorActionPreference='Stop'
New-Item -ItemType Directory -Path $Output -Force | Out-Null
$taskExe=Join-Path $PSScriptRoot 'HeaderLayoutRegression.exe'
& (Join-Path $env:WINDIR 'Microsoft.NET/Framework/v4.0.30319/csc.exe') /nologo /target:exe /platform:x86 ('/out:'+$taskExe) /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.Core.dll (Join-Path $PSScriptRoot 'HeaderLayoutRegression.cs')
if($LASTEXITCODE -ne 0){throw 'Header layout verification compilation failed.'}
& $taskExe ([IO.Path]::GetFullPath($Runtime)) ([IO.Path]::GetFullPath($Output)) *> (Join-Path $Output 'run.log')
if($LASTEXITCODE -ne 0){Get-Content -LiteralPath (Join-Path $Output 'run.log');throw 'Header layout verification failed.'}
Get-Content -LiteralPath (Join-Path $Output 'run.log')
