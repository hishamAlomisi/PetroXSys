param([string]$Runtime=(Join-Path $PSScriptRoot '../../artifacts/Release'),[string]$UserConfig)
$ErrorActionPreference='Stop'
$taskRuntime=(Resolve-Path -LiteralPath $Runtime).Path
$taskExe=Join-Path $taskRuntime ('PetroX-AdoptedDefaults-'+[guid]::NewGuid().ToString('N')+'.exe')
$taskCompiler=Join-Path $env:WINDIR 'Microsoft.NET/Framework/v4.0.30319/csc.exe'
try {
    & $taskCompiler /nologo /target:exe /platform:x86 ("/out:$taskExe") /reference:System.dll /reference:System.Core.dll /reference:System.Data.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Xml.Linq.dll ("/reference:$taskRuntime/dataAcess.dll") (Join-Path $PSScriptRoot 'AdoptedDefaultsRegression.cs')
    if($LASTEXITCODE){throw 'Adopted default checks did not compile'}
    Copy-Item -LiteralPath (Join-Path $taskRuntime 'PetroX.exe.config') -Destination ($taskExe+'.config')
    if($UserConfig){& $taskExe $taskRuntime $UserConfig}else{& $taskExe $taskRuntime}
    if($LASTEXITCODE){throw 'Adopted default checks failed'}
} finally {
    foreach($taskFile in @($taskExe,($taskExe+'.config'))){if(Test-Path -LiteralPath $taskFile){Remove-Item -LiteralPath $taskFile}}
}
