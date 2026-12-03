param([string]$Runtime=(Join-Path $PSScriptRoot '../../artifacts/Release'))
$ErrorActionPreference='Stop'
$compiler=Join-Path $env:WINDIR 'Microsoft.NET/Framework/v4.0.30319/csc.exe'
$exe=Join-Path ([IO.Path]::GetTempPath()) ('PetroX-RecordForms-'+[guid]::NewGuid().ToString('N')+'.exe')
try {
    & $compiler /nologo /target:exe /platform:x86 /main:RecordFormsRegression "/out:$exe" /reference:System.Core.dll /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.Data.dll /reference:System.Web.Extensions.dll (Join-Path $PSScriptRoot 'DisplayRegression.cs') (Join-Path $PSScriptRoot 'RecordFormsRegression.cs')
    if($LASTEXITCODE){throw 'Could not compile the record form checks'}
    & $exe (Resolve-Path -LiteralPath $Runtime).Path
    if($LASTEXITCODE){throw 'Record form checks failed'}
} finally {if(Test-Path -LiteralPath $exe){Remove-Item -LiteralPath $exe}}
