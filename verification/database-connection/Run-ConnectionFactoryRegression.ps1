param([string]$Runtime = (Join-Path $PSScriptRoot '../../artifacts/Release'))

$ErrorActionPreference = 'Stop'
$taskRuntime = (Resolve-Path -LiteralPath $Runtime).Path
$taskCompiler = Join-Path $env:WINDIR 'Microsoft.NET/Framework/v4.0.30319/csc.exe'
$taskExe = Join-Path $env:TEMP ('PetroX-ConnectionFactory-' + [guid]::NewGuid().ToString('N') + '.exe')
try {
    & $taskCompiler /nologo /target:exe /platform:x86 ("/out:$taskExe") /reference:System.Data.dll ("/reference:" + (Join-Path $taskRuntime 'dataAcess.dll')) (Join-Path $PSScriptRoot 'ConnectionFactoryRegression.cs')
    if ($LASTEXITCODE -ne 0) { throw 'Connection factory regression compilation failed.' }
    & $taskExe $taskRuntime
    if ($LASTEXITCODE -ne 0) { throw 'Connection factory regression failed.' }
}
finally {
    if (Test-Path -LiteralPath $taskExe) { Remove-Item -LiteralPath $taskExe }
}
