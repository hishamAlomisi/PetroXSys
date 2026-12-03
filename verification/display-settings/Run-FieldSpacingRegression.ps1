param([string]$Runtime=(Join-Path $PSScriptRoot '../../artifacts/Release'),[string]$Output=$PSScriptRoot)
$ErrorActionPreference='Stop'
$taskCompiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
$taskExe=Join-Path $PSScriptRoot 'FieldSpacingRegression.exe'
New-Item -ItemType Directory -Path $Output -Force | Out-Null
& $taskCompiler /nologo /target:exe /platform:x86 ('/out:'+[IO.Path]::GetFullPath($taskExe)) /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll ([IO.Path]::GetFullPath((Join-Path $PSScriptRoot 'FieldSpacingRegression.cs')))
if($LASTEXITCODE -ne 0){throw 'Field spacing regression compilation failed.'}
& $taskExe ([IO.Path]::GetFullPath($Runtime)) ([IO.Path]::GetFullPath($Output)) *> (Join-Path $PSScriptRoot 'field-spacing.log')
if($LASTEXITCODE -ne 0){Get-Content -LiteralPath (Join-Path $PSScriptRoot 'field-spacing.log') -Tail 40;throw 'Field spacing regression failed.'}
Get-Content -LiteralPath (Join-Path $PSScriptRoot 'field-spacing.log')
