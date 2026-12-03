param(
 [string]$Runtime=(Join-Path $PSScriptRoot '../../artifacts/Release'),
 [string]$Server='.\SQL2008R2',
 [string]$Output=$PSScriptRoot
)
$ErrorActionPreference='Stop'
$Runtime=[IO.Path]::GetFullPath($Runtime)
$taskCompiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
$taskExe=Join-Path $PSScriptRoot 'DashboardSourceRegression.exe'
& $taskCompiler /nologo /target:exe /platform:x86 ('/out:'+[IO.Path]::GetFullPath($taskExe)) ('/reference:'+(Join-Path $Runtime 'PetroX.exe')) ('/reference:'+(Join-Path $Runtime 'dataAcess.dll')) /reference:System.Data.dll /reference:System.Core.dll /reference:System.Web.Extensions.dll ([IO.Path]::GetFullPath((Join-Path $PSScriptRoot 'DashboardSourceRegression.cs')))
if($LASTEXITCODE -ne 0){throw 'Dashboard source regression compilation failed.'}
$taskLog=Join-Path $PSScriptRoot ('source-load-'+$Server.Replace('\','-').Replace('.','local')+'.log')
& $taskExe $Runtime $Server ([IO.Path]::GetFullPath($Output)) *> $taskLog
if($LASTEXITCODE -ne 0){Get-Content -LiteralPath $taskLog -Tail 45;throw 'Dashboard source regression failed.'}
Get-Content -LiteralPath $taskLog
