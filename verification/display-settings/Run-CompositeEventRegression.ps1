param([string]$Runtime=(Join-Path $PSScriptRoot '../../artifacts/Release'),[string]$Output=$PSScriptRoot)
$ErrorActionPreference='Stop'
$taskCompiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
$taskExe=Join-Path $PSScriptRoot 'CompositeEventRegression.exe'
New-Item -ItemType Directory -Path $Output -Force | Out-Null
& $taskCompiler /nologo /target:exe /platform:x86 /main:CompositeEventRegression ('/out:'+[IO.Path]::GetFullPath($taskExe)) /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Web.Extensions.dll ([IO.Path]::GetFullPath((Join-Path $PSScriptRoot 'CompositeEventRegression.cs'))) ([IO.Path]::GetFullPath((Join-Path $PSScriptRoot 'DisplayRegression.cs')))
if($LASTEXITCODE -ne 0){throw 'Composite event regression compilation failed.'}
& $taskExe ([IO.Path]::GetFullPath($Runtime)) ([IO.Path]::GetFullPath($Output)) *> (Join-Path $PSScriptRoot 'composite-events.log')
if($LASTEXITCODE -ne 0){Get-Content -LiteralPath (Join-Path $PSScriptRoot 'composite-events.log') -Tail 40;throw 'Composite event regression failed.'}
Get-Content -LiteralPath (Join-Path $PSScriptRoot 'composite-events.log')
