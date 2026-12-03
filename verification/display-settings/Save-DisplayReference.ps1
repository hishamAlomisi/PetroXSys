param(
    [string]$Runtime = (Join-Path $PSScriptRoot '../../artifacts/Release'),
    [string]$Output = (Join-Path $PSScriptRoot 'reference'),
    [switch]$SkipBitmaps,
    [switch]$GregorianCalendar
)

$ErrorActionPreference = 'Stop'
$Runtime = [IO.Path]::GetFullPath($Runtime)
$Output = [IO.Path]::GetFullPath($Output)
$product = Join-Path $Runtime 'PetroX.exe'
if (!(Test-Path -LiteralPath $product -PathType Leaf)) {
    throw "Build the original Release before capturing its display reference. Missing $product"
}
if (Test-Path -LiteralPath (Join-Path $Output 'reference.json')) {
    throw "A reference already exists at $Output. Select a different output directory."
}

$temp = Join-Path ([IO.Path]::GetTempPath()) ('petrox-display-reference-' + [Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $temp -ErrorAction Stop | Out-Null
try {
    $compiler = Join-Path $env:WINDIR 'Microsoft.NET/Framework/v4.0.30319/csc.exe'
    $wpf = Join-Path (Split-Path $compiler) 'WPF'
    $references = @('WindowsBase', 'PresentationFramework', 'PresentationCore', 'WindowsFormsIntegration') |
        ForEach-Object { "/reference:$wpf/$_.dll" }
    $probe = Join-Path $temp 'DisplayReference.exe'
    & $compiler /nologo /target:exe /platform:x86 ('/out:' + $probe) @references /reference:System.dll /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Configuration.dll /reference:System.Web.Extensions.dll /reference:System.Xaml.dll (Join-Path $PSScriptRoot 'DisplayReference.cs')
    if ($LASTEXITCODE -ne 0) { throw 'Display reference compilation failed.' }
    $probeArgs = @($Runtime, $Output)
    if ($SkipBitmaps) { $probeArgs += '--skip-bitmaps' }
    if ($GregorianCalendar) { $probeArgs += '--gregorian-calendar' }
    & $probe @probeArgs
    if ($LASTEXITCODE -ne 0) { throw "Display reference capture failed. Output directory is $Output" }
}
finally {
    Remove-Item -LiteralPath (Join-Path $temp 'DisplayReference.exe') -Force -ErrorAction SilentlyContinue
    Remove-Item -LiteralPath $temp -ErrorAction SilentlyContinue
}
