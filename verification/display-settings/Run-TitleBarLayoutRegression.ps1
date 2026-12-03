param([string]$Runtime=(Join-Path $PSScriptRoot '../../artifacts/Release'),[string]$Output=(Join-Path $PSScriptRoot 'title-bar-qa'),[string]$Assembly)
$ErrorActionPreference='Stop'
New-Item -ItemType Directory -Path $Output -Force | Out-Null
$taskExe=Join-Path $PSScriptRoot 'TitleBarLayoutRegression.exe'
& (Join-Path $env:WINDIR 'Microsoft.NET/Framework/v4.0.30319/csc.exe') /nologo /target:exe /platform:x86 ('/out:'+$taskExe) /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.Core.dll (Join-Path $PSScriptRoot 'TitleBarLayoutRegression.cs')
if($LASTEXITCODE -ne 0){throw 'Title bar layout regression compilation failed.'}
$taskArguments=@([IO.Path]::GetFullPath($Runtime),[IO.Path]::GetFullPath($Output))
if($Assembly){$taskArguments += [IO.Path]::GetFullPath($Assembly)}
& $taskExe @taskArguments *> (Join-Path $Output 'run.log')
if($LASTEXITCODE -ne 0){Get-Content -LiteralPath (Join-Path $Output 'run.log') -Tail 20;throw 'Title bar layout regression failed.'}
Get-Content -LiteralPath (Join-Path $Output 'run.log') -Tail 4
