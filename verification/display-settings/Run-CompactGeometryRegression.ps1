param(
 [string]$Runtime=(Join-Path $PSScriptRoot '../../artifacts/Release'),
 [string]$Output=$PSScriptRoot
)
$ErrorActionPreference='Stop'
$geometryCompiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
$geometryExe=Join-Path $PSScriptRoot 'CompactGeometryRegression.exe'
& $geometryCompiler /nologo /target:exe /platform:x86 ('/out:'+[IO.Path]::GetFullPath($geometryExe)) /reference:System.Data.dll /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Web.Extensions.dll ([IO.Path]::GetFullPath((Join-Path $PSScriptRoot 'CompactGeometryRegression.cs')))
if($LASTEXITCODE -ne 0){throw 'Compact geometry regression compilation failed.'}
& $geometryExe ([IO.Path]::GetFullPath($Runtime)) ([IO.Path]::GetFullPath($Output)) *> (Join-Path $PSScriptRoot 'compact-geometry.log')
if($LASTEXITCODE -ne 0){Get-Content -LiteralPath (Join-Path $PSScriptRoot 'compact-geometry.log') -Tail 45;throw 'Compact geometry regression failed.'}
Get-Content -LiteralPath (Join-Path $PSScriptRoot 'compact-geometry.log')
