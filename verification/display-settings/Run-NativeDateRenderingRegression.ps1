param([string]$Runtime=(Join-Path $PSScriptRoot '../../artifacts/Release'),[string]$Output=(Join-Path $PSScriptRoot 'latest-native-date-rendering'),[switch]$DirectionProbe)
$ErrorActionPreference='Stop'
New-Item -ItemType Directory -Path $Output -Force | Out-Null
$taskCompiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
$taskExe=Join-Path $PSScriptRoot 'NativeDateRenderingRegression.exe'
& $taskCompiler /nologo /target:exe /platform:x86 ('/out:'+$taskExe) /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll (Join-Path $PSScriptRoot 'NativeDateRenderingRegression.cs')
if($LASTEXITCODE -ne 0){throw 'Native date rendering regression compilation failed.'}
$taskArguments=@([IO.Path]::GetFullPath($Runtime),[IO.Path]::GetFullPath($Output))
if($DirectionProbe){$taskArguments+='--direction-probe'}
& $taskExe @taskArguments *> (Join-Path $PSScriptRoot 'native-date-rendering.log')
if($LASTEXITCODE -ne 0){Get-Content -LiteralPath (Join-Path $PSScriptRoot 'native-date-rendering.log') -Tail 35;throw 'Native date rendering regression failed.'}
Get-Content -LiteralPath (Join-Path $PSScriptRoot 'native-date-rendering.log')
