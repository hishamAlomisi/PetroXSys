param([string]$Runtime=(Join-Path $PSScriptRoot '../../artifacts/Release'),[string]$Output=$PSScriptRoot)
$ErrorActionPreference='Stop'
$taskCompiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
$taskExe=Join-Path $PSScriptRoot 'PlainFieldsRegression.exe'
& $taskCompiler /nologo /target:exe /platform:x86 ('/out:'+[IO.Path]::GetFullPath($taskExe)) /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll ([IO.Path]::GetFullPath((Join-Path $PSScriptRoot 'PlainFieldsRegression.cs')))
if($LASTEXITCODE -ne 0){throw 'Plain field verification compilation failed.'}
& $taskExe ([IO.Path]::GetFullPath($Runtime)) ([IO.Path]::GetFullPath($Output)) *> (Join-Path $PSScriptRoot 'plain-fields.log')
if($LASTEXITCODE -ne 0){Get-Content -LiteralPath (Join-Path $PSScriptRoot 'plain-fields.log') -Tail 40;throw 'Plain field verification failed.'}
Get-Content -LiteralPath (Join-Path $PSScriptRoot 'plain-fields.log')
