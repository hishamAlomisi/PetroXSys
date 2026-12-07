param(
    [string]$Runtime=(Join-Path $PSScriptRoot '../../artifacts/Release'),
    [string]$Output=(Join-Path $PSScriptRoot 'login-modern')
)
$ErrorActionPreference='Stop'
New-Item -ItemType Directory -Path $Output -Force | Out-Null
$taskExe=Join-Path $env:TEMP ('PetroX-LoginDesign-'+[guid]::NewGuid().ToString('N')+'.exe')
$taskCompiler=Join-Path $env:WINDIR 'Microsoft.NET/Framework/v4.0.30319/csc.exe'
$taskWpf=Join-Path (Split-Path $taskCompiler) 'WPF'
$taskReferences=@('WindowsBase','PresentationCore','PresentationFramework','WindowsFormsIntegration') | ForEach-Object { '/reference:'+(Join-Path $taskWpf ($_+'.dll')) }
try {
    & $taskCompiler /nologo /target:exe /platform:x86 ('/out:'+$taskExe) /reference:System.Core.dll /reference:System.Data.dll /reference:System.Xaml.dll /reference:System.Windows.Forms.dll /reference:System.Drawing.dll @taskReferences (Join-Path $PSScriptRoot 'LoginDesignRegression.cs')
    if($LASTEXITCODE -ne 0){throw 'Login design verification compilation failed.'}
    & $taskExe ([IO.Path]::GetFullPath($Runtime)) ([IO.Path]::GetFullPath($Output)) *> (Join-Path $Output 'login-regression.log')
    $taskExit=$LASTEXITCODE
    Get-Content -LiteralPath (Join-Path $Output 'login-regression.log') -Tail 30
    if($taskExit -ne 0){throw 'Login design verification failed.'}
} finally {
    if(Test-Path -LiteralPath $taskExe){Remove-Item -LiteralPath $taskExe}
}
