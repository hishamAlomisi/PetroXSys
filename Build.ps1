param([ValidateSet('Debug','Release')][string]$Configuration='Release')
$ErrorActionPreference='Stop'
$taskVSWhere=Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
$taskMSBuild=$null
if(Test-Path -LiteralPath $taskVSWhere){$taskMSBuild=& $taskVSWhere -latest -products '*' -requires Microsoft.Component.MSBuild -find 'MSBuild\**\Bin\MSBuild.exe' | Select-Object -First 1}
if(-not $taskMSBuild){throw 'Install Visual Studio 2022 with .NET desktop development and .NET Framework 4.8 developer pack.'}
$taskCheckout=Get-Item -LiteralPath $PSScriptRoot
$taskSolutionRoot=$taskCheckout.FullName
if($taskCheckout.LinkType -eq 'Junction' -and $taskCheckout.Target){
    # Resolve relative project dependencies against the checkout behind the junction.
    $taskSolutionRoot=@($taskCheckout.Target)[0]
}
$taskLog=Join-Path $PSScriptRoot ('build-'+$Configuration.ToLowerInvariant()+'.log')
& $taskMSBuild (Join-Path $taskSolutionRoot 'PetroX.sln') /restore /t:Build /m:2 /nologo /v:minimal ('/p:Configuration='+$Configuration) /p:RestoreIgnoreFailedSources=true *> $taskLog
if($LASTEXITCODE -ne 0){Get-Content -LiteralPath $taskLog -Tail 25;throw ('Build failed; see '+$taskLog)}
[pscustomobject]@{Succeeded=$true;Output=(Join-Path $PSScriptRoot ('artifacts/'+$Configuration));Log=$taskLog} | ConvertTo-Json
