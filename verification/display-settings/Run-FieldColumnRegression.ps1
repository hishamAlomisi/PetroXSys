param([string]$Runtime=(Join-Path $PSScriptRoot '../../artifacts/Release'),[string]$Output=$PSScriptRoot)
$ErrorActionPreference='Stop'
$fieldCompiler=Join-Path $env:WINDIR 'Microsoft.NET/Framework/v4.0.30319/csc.exe'
$fieldExecutable=Join-Path $PSScriptRoot 'FieldColumnRegression.exe'
& $fieldCompiler /nologo /target:exe /platform:x86 ('/out:'+$fieldExecutable) /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll (Join-Path $PSScriptRoot 'FieldColumnRegression.cs')
if($LASTEXITCODE -ne 0){throw 'Field column regression compilation failed'}
& $fieldExecutable ([IO.Path]::GetFullPath($Runtime)) ([IO.Path]::GetFullPath($Output)) *> (Join-Path $PSScriptRoot 'field-column.log')
if($LASTEXITCODE -ne 0){Get-Content -LiteralPath (Join-Path $PSScriptRoot 'field-column.log') -Tail 40;throw 'Field column regression failed'}
Get-Content -LiteralPath (Join-Path $PSScriptRoot 'field-column.log')
