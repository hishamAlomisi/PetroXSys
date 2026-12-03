param([string]$Runtime=(Join-Path $PSScriptRoot '../../artifacts/Release'),[string]$Output=(Join-Path $PSScriptRoot 'menu-layout-qa'),[switch]$Legacy,[string]$Only='')
$ErrorActionPreference='Stop'
New-Item -ItemType Directory -Path $Output -Force | Out-Null
$taskExe=Join-Path $PSScriptRoot 'MenuPageLayoutRegression.exe'
& (Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe') /nologo /target:exe /platform:x86 ('/out:'+$taskExe) /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.Core.dll (Join-Path $PSScriptRoot 'MenuPageLayoutRegression.cs')
if($LASTEXITCODE -ne 0){throw 'Menu layout regression compilation failed.'}
$suiteMode=if($Legacy){'legacy'}else{'modern'}
& $taskExe ([IO.Path]::GetFullPath($Runtime)) ([IO.Path]::GetFullPath($Output)) $suiteMode $Only *> (Join-Path $Output 'run.log')
$taskExitCode=$LASTEXITCODE
Set-Content -LiteralPath (Join-Path $Output 'exit-code.txt') -Value $taskExitCode
if($taskExitCode -ne 0){Get-Content -LiteralPath (Join-Path $Output 'run.log');throw "Menu layout regression failed (native exit code $taskExitCode)."}
Get-Content -LiteralPath (Join-Path $Output 'run.log')
