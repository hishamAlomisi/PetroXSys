param([string]$Runtime=(Join-Path $PSScriptRoot '../../artifacts/Release'),[switch]$RenderPrint)
$ErrorActionPreference='Stop'
$taskBin=(Resolve-Path -LiteralPath $Runtime).Path
$taskExe=Join-Path $taskBin ('PetroX-NumberFormatting-'+[guid]::NewGuid().ToString('N')+'.exe')
$taskCompiler=Join-Path $env:WINDIR 'Microsoft.NET/Framework/v4.0.30319/csc.exe'
try {
    & $taskCompiler /nologo /target:exe /platform:x86 "/out:$taskExe" /reference:System.Core.dll /reference:System.Data.dll /reference:System.IO.Compression.dll /reference:System.Xml.Linq.dll "/reference:$taskBin/dataAcess.dll" "/reference:$taskBin/Microsoft.ReportViewer.WinForms.dll" "/reference:$taskBin/Microsoft.ReportViewer.Common.dll" (Join-Path $PSScriptRoot 'NumberFormattingRegression.cs')
    if($LASTEXITCODE){throw 'Could not compile number formatting checks'}
    Copy-Item -LiteralPath (Join-Path $taskBin 'PetroX.exe.config') -Destination ($taskExe+'.config')
    $taskOriginalPath=$env:PATH
    $taskOriginalRender=$env:PETROX_VERIFY_RENDER_PRINT
    try {$env:PATH=$taskBin+';'+$env:PATH;if($RenderPrint){$env:PETROX_VERIFY_RENDER_PRINT='1'}; & $taskExe $taskBin; if($LASTEXITCODE){throw 'Number formatting checks failed'}}
    finally {$env:PATH=$taskOriginalPath;$env:PETROX_VERIFY_RENDER_PRINT=$taskOriginalRender}
} finally {
    foreach($taskFile in @($taskExe,($taskExe+'.config'))){if(Test-Path -LiteralPath $taskFile){Remove-Item -LiteralPath $taskFile}}
}
