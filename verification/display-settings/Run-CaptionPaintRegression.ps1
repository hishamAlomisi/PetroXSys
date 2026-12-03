param([string]$Runtime=(Join-Path $PSScriptRoot '../../artifacts/Release'),[string]$Output=(Join-Path $PSScriptRoot 'latest-caption-paint'))
$ErrorActionPreference='Stop'
New-Item -ItemType Directory -Path $Output -Force | Out-Null
$taskCompiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
$taskExe=Join-Path $PSScriptRoot 'CaptionPaintRegression.exe'
& $taskCompiler /nologo /target:exe /platform:x86 ('/out:'+$taskExe) /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll (Join-Path $PSScriptRoot 'CaptionPaintRegression.cs')
if($LASTEXITCODE -ne 0){throw 'Caption paint regression compilation failed.'}
& $taskExe ([IO.Path]::GetFullPath($Runtime)) ([IO.Path]::GetFullPath($Output)) *> (Join-Path $PSScriptRoot 'caption-paint.log')
if($LASTEXITCODE -ne 0){Get-Content -LiteralPath (Join-Path $PSScriptRoot 'caption-paint.log') -Tail 35;throw 'Caption paint regression failed.'}
Get-Content -LiteralPath (Join-Path $PSScriptRoot 'caption-paint.log')
