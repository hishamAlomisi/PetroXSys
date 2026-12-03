$ErrorActionPreference = 'Stop'
$release = Resolve-Path (Join-Path $PSScriptRoot '../../artifacts/Release')
$fixture = Join-Path $PSScriptRoot 'AccountCeilingRegression.cs'
$binary = Join-Path ([IO.Path]::GetTempPath()) ('PetroXCeilingTest-' + [guid]::NewGuid().ToString('N') + '.exe')
$csc = Join-Path $env:WINDIR 'Microsoft.NET/Framework/v4.0.30319/csc.exe'
try {
    & sqllocaldb create PetroXCeilingQA -s
    if ($LASTEXITCODE) { throw 'Could not start the isolated LocalDB instance.' }
    & $csc /nologo /target:exe /platform:x86 "/out:$binary" "/reference:$release/dataAcess.dll" /reference:System.Data.dll /reference:System.Core.dll $fixture
    if ($LASTEXITCODE) { throw 'Regression build failed.' }
    & $binary $release.Path
    if ($LASTEXITCODE) { throw 'Regression failed.' }
} finally {
    if (Test-Path -LiteralPath $binary) { Remove-Item -LiteralPath $binary }
}
