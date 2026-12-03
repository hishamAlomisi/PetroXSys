param(
    [string]$Runtime=(Join-Path $PSScriptRoot '../../artifacts/Release'),
    [string]$Output=(Join-Path $PSScriptRoot 'date-selection'),
    [switch]$WpfOnly
)
$ErrorActionPreference='Stop'
$taskCompiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
$taskWpf=Join-Path (Split-Path $taskCompiler) 'WPF'
$taskReferences=@('WindowsBase','PresentationFramework','PresentationCore','WindowsFormsIntegration') |
    ForEach-Object {"/reference:$taskWpf/$_.dll"}
$taskFiles=@(Get-ChildItem -LiteralPath $PSScriptRoot -Filter 'DateSelectionRegression*.cs' | Select-Object -ExpandProperty FullName)
$taskExe=Join-Path $env:TEMP ('PetroX-DateSelection-'+[guid]::NewGuid().ToString('N')+'.exe')
$taskArguments=@([IO.Path]::GetFullPath($Runtime),[IO.Path]::GetFullPath($Output))
if($WpfOnly){$taskArguments+='--wpf-only'}
try {
    & $taskCompiler /nologo /target:exe /platform:x86 ("/out:"+$taskExe) /reference:System.Xaml.dll /reference:System.Windows.Forms.dll /reference:System.Drawing.dll @taskReferences @taskFiles
    if($LASTEXITCODE -ne 0){throw 'Date selection regression compilation failed.'}
    & $taskExe @taskArguments
    if($LASTEXITCODE -ne 0){throw 'Date selection regression failed.'}
}
finally {
    if(Test-Path -LiteralPath $taskExe){Remove-Item -LiteralPath $taskExe}
}
