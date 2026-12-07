param([string]$Runtime=(Join-Path $PSScriptRoot '../../artifacts/Release'),[string]$Output=(Join-Path $PSScriptRoot 'record-appearance'),[switch]$ShellMenuOnly,[switch]$GridCommandsOnly,[switch]$PurchaseOnly)
$ErrorActionPreference='Stop'
$bin=(Resolve-Path -LiteralPath $Runtime).Path
$exe=Join-Path $env:TEMP ('PetroX-RecordAppearance-'+[guid]::NewGuid().ToString('N')+'.exe')
try {
    $compiler=Join-Path $env:WINDIR 'Microsoft.NET/Framework/v4.0.30319/csc.exe'
    $wpf=Join-Path (Split-Path $compiler) 'WPF'
    $references=@('WindowsBase','PresentationFramework','PresentationCore','WindowsFormsIntegration') | ForEach-Object {"/reference:$wpf/$_.dll"}
    & $compiler /nologo /target:exe /platform:x86 /main:RecordAppearanceRegression "/out:$exe" @references /reference:System.Xaml.dll /reference:System.Core.dll /reference:System.Data.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Web.Extensions.dll "/reference:$bin/dataAcess.dll" "/reference:$bin/DevComponents.DotNetBar2.dll" "/reference:$bin/special layout.dll" (Join-Path $PSScriptRoot '../display-settings/DisplayRegression.cs') (Join-Path $PSScriptRoot 'EntryFieldPinRegression.cs') (Join-Path $PSScriptRoot 'GridCommandsRegression.cs') (Join-Path $PSScriptRoot 'RecordAppearanceRegression.cs')
    if($LASTEXITCODE){throw 'Could not compile record appearance checks'}
    if ($GridCommandsOnly) { & $exe $bin $Output --grid-commands } elseif ($ShellMenuOnly) { & $exe $bin $Output --shell-menu } elseif ($PurchaseOnly) { & $exe $bin $Output --purchase } else { & $exe $bin $Output }
    if($LASTEXITCODE){throw 'Record appearance checks failed'}
} finally {if(Test-Path -LiteralPath $exe){Remove-Item -LiteralPath $exe}}
