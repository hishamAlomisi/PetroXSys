param(
 [string]$Runtime=(Join-Path $PSScriptRoot '../../artifacts/Release'),
 [string]$Output=$PSScriptRoot
)
$ErrorActionPreference='Stop'
$taskCompiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
$taskExe=Join-Path $PSScriptRoot 'ConfiguredRenderingRegression.exe'
& $taskCompiler /nologo /target:exe /platform:x86 ('/out:'+[IO.Path]::GetFullPath($taskExe)) /reference:System.Data.dll /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Web.Extensions.dll ([IO.Path]::GetFullPath((Join-Path $PSScriptRoot 'ConfiguredRenderingRegression.cs')))
if($LASTEXITCODE -ne 0){throw 'Configured rendering regression compilation failed.'}
& $taskExe ([IO.Path]::GetFullPath($Runtime)) ([IO.Path]::GetFullPath($Output)) *> (Join-Path $PSScriptRoot 'configured-render.log')
if($LASTEXITCODE -ne 0){Get-Content -LiteralPath (Join-Path $PSScriptRoot 'configured-render.log') -Tail 45;throw 'Configured rendering regression failed.'}
Get-Content -LiteralPath (Join-Path $PSScriptRoot 'configured-render.log')
