param([switch]$Setup,[string]$Output,[string]$Runtime=(Join-Path $PSScriptRoot '../../artifacts/Release'),
    [string[]]$Forms=@('frmRecivingFound','frmSpending','frmSimpleTies'),[int]$Iterations=9,[int]$BlockedIterations=5,
    [switch]$Lifecycle,[switch]$LegacyAutoLoad,[switch]$AccountStatement,[switch]$PrepareStatement,[switch]$Purchase,[switch]$PurchaseWithFees)
$ErrorActionPreference='Stop'
$runtimePath=(Resolve-Path -LiteralPath $Runtime).Path
$probePath=Join-Path $env:TEMP ('PetroX-OpeningProbe-'+[guid]::NewGuid().ToString('N')+'.exe')
$compiler=Join-Path $env:WINDIR 'Microsoft.NET/Framework/v4.0.30319/csc.exe'
$wpf=Join-Path (Split-Path $compiler) 'WPF'
$references=@('WindowsBase','PresentationFramework','PresentationCore') | ForEach-Object {"/reference:$wpf/$_.dll"}
$references+='/reference:System.Xaml.dll'
$previousTimingSetting=$env:PETROX_OPENING_TIMINGS
try {
    & $compiler /nologo /target:exe /platform:x86 "/out:$probePath" @references /reference:System.Data.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll "/reference:$runtimePath/dataAcess.dll" "/reference:$runtimePath/special layout.dll" "/reference:$runtimePath/DevComponents.DotNetBar2.dll" (Join-Path $PSScriptRoot 'OpeningProbe.cs')
    if($LASTEXITCODE){throw 'Opening probe compilation failed.'}
    if($Setup){
        & $probePath $runtimePath setup (Join-Path $PSScriptRoot 'Fixture.sql')
        if($LASTEXITCODE){throw 'Fixture setup failed.'}
        return
    }
    if ($PrepareStatement) {
        & $probePath $runtimePath prepare-statement
        if ($LASTEXITCODE) { throw 'Statement fixture setup failed.' }
        return
    }
    if(!$Output){throw 'Supply an output log path.'}
    $env:PETROX_OPENING_TIMINGS='1'
    if ($PurchaseWithFees) {
        & $probePath $runtimePath purchase-with-fees | Tee-Object -FilePath $Output
        if ($LASTEXITCODE) { throw 'Purchase with fees opening probe failed.' }
        return
    }
    if ($Purchase) {
        & $probePath $runtimePath purchase $Iterations | Tee-Object -FilePath $Output
        if ($LASTEXITCODE) { throw 'Purchase opening probe failed.' }
        return
    }
    if ($AccountStatement) {
        & $probePath $runtimePath account-statement $Iterations | Tee-Object -FilePath $Output
        if ($LASTEXITCODE) { throw 'Account statement opening probe failed.' }
        return
    }
    if (!$LegacyAutoLoad -and !$Lifecycle) {
        & $probePath $runtimePath reference | Tee-Object -FilePath $Output
        if ($LASTEXITCODE) { throw 'Reference data probe failed.' }
        foreach ($form in $Forms) {
            & $probePath $runtimePath $form 2 on-demand | Tee-Object -FilePath $Output -Append
            if ($LASTEXITCODE) { throw "On-demand probe failed for $form." }
        }
        return
    }
    foreach($form in $Forms){
        if($Lifecycle){
            & $probePath $runtimePath $form 3 lifecycle | Tee-Object -FilePath $Output -Append
            if($LASTEXITCODE){throw "Opening lifecycle probe failed for $form."}
            continue
        }
        & $probePath $runtimePath $form $Iterations | Tee-Object -FilePath $Output -Append
        if($LASTEXITCODE){throw "Opening probe failed for $form."}
        if($BlockedIterations -gt 0){
            & $probePath $runtimePath $form $BlockedIterations blocked | Tee-Object -FilePath $Output -Append
            if($LASTEXITCODE){throw "Blocked opening probe failed for $form."}
        }
    }
    if($Lifecycle){return}
    & $probePath $runtimePath styles >> $Output
    if($LASTEXITCODE){throw 'Resource probe failed.'}
} finally {
    $env:PETROX_OPENING_TIMINGS=$previousTimingSetting
    if(Test-Path -LiteralPath $probePath){Remove-Item -LiteralPath $probePath}
}
