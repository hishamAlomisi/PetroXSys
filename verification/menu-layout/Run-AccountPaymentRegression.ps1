param(
    [string]$Runtime=(Join-Path $PSScriptRoot '../../artifacts/Release'),
    [string]$Output=(Join-Path $PSScriptRoot 'account-payment')
)
$ErrorActionPreference='Stop'
$taskBin=(Resolve-Path -LiteralPath $Runtime).Path
$taskCompiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
$taskWpf=Join-Path (Split-Path $taskCompiler) 'WPF'
$taskReferences=@('WindowsBase','PresentationFramework','PresentationCore','WindowsFormsIntegration') |
    ForEach-Object {"/reference:$taskWpf/$_.dll"}
$taskExe=Join-Path $env:TEMP ('PetroX-AccountPayment-'+[guid]::NewGuid().ToString('N')+'.exe')
try {
    & $taskCompiler /nologo /target:exe /platform:x86 ("/out:"+$taskExe) /reference:System.Xaml.dll /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.Data.dll @taskReferences "/reference:$taskBin/PetroX.exe" "/reference:$taskBin/dataAcess.dll" "/reference:$taskBin/DevComponents.DotNetBar2.dll" (Join-Path $PSScriptRoot 'AccountPaymentRegression.cs')
    if($LASTEXITCODE -ne 0){throw 'Account and payment regression compilation failed.'}
    & $taskExe $taskBin ([IO.Path]::GetFullPath($Output))
    if($LASTEXITCODE -ne 0){throw 'Account and payment regression failed.'}
} finally {
    if(Test-Path -LiteralPath $taskExe){Remove-Item -LiteralPath $taskExe}
}
