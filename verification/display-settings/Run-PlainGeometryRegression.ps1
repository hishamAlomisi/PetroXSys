param(
 [string]$Runtime=(Join-Path $PSScriptRoot '../../artifacts/Release'),
 [string]$Output=$PSScriptRoot
)
$ErrorActionPreference='Stop'
$plainGeometryCompiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
$plainGeometryExe=Join-Path $PSScriptRoot 'PlainGeometryRegression.exe'
& $plainGeometryCompiler /nologo /target:exe /platform:x86 ('/out:'+[IO.Path]::GetFullPath($plainGeometryExe)) /reference:System.Data.dll /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Web.Extensions.dll ([IO.Path]::GetFullPath((Join-Path $PSScriptRoot 'PlainGeometryRegression.cs')))
if($LASTEXITCODE -ne 0){throw 'Plain geometry regression compilation failed.'}
& $plainGeometryExe ([IO.Path]::GetFullPath($Runtime)) ([IO.Path]::GetFullPath($Output)) *> (Join-Path $PSScriptRoot 'plain-geometry.log')
if($LASTEXITCODE -ne 0){Get-Content -LiteralPath (Join-Path $PSScriptRoot 'plain-geometry.log') -Tail 45;throw 'Plain geometry regression failed.'}
Get-Content -LiteralPath (Join-Path $PSScriptRoot 'plain-geometry.log')
