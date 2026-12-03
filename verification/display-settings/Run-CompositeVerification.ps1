param([string]$Output=(Join-Path $PSScriptRoot 'latest-composite'),[switch]$SkipBuild)
$ErrorActionPreference='Stop'
$taskSource=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$taskRuntime=Join-Path $taskSource 'artifacts/Release'
if(-not $SkipBuild){& (Join-Path $taskSource 'Build.ps1') -Configuration Release}
New-Item -ItemType Directory -Path $Output -Force | Out-Null
$taskRuns=@(
 @{Name='Display';Script='Run-DisplayRegression.ps1'},
 @{Name='DisplayIsolation';Script='Run-DisplayIsolationRegression.ps1'},
 @{Name='FieldColumns';Script='Run-FieldColumnRegression.ps1'},
 @{Name='SpacingSettings';Script='Run-SpacingSettingsRegression.ps1'},
 @{Name='CompositeEvents';Script='Run-CompositeEventRegression.ps1'},
 @{Name='FieldSpacing';Script='Run-FieldSpacingRegression.ps1'},
 @{Name='CaptionPaint';Script='Run-CaptionPaintRegression.ps1'},
 @{Name='NaturalFieldHeight';Script='Run-NaturalFieldHeightRegression.ps1'},
 @{Name='TitleBarLayout';Script='Run-TitleBarLayoutRegression.ps1'},
 @{Name='HeaderLayout';Script='Run-HeaderLayoutRegression.ps1'},
 @{Name='PeriodStatement';Script='Run-PeriodStatementRegression.ps1'},
 @{Name='NativeDateRendering';Script='Run-NativeDateRenderingRegression.ps1'}
)
foreach($taskRun in $taskRuns){
 $taskCaseOutput=Join-Path $Output $taskRun.Name
 New-Item -ItemType Directory -Path $taskCaseOutput -Force | Out-Null
 Write-Output ('Verifying '+$taskRun.Name)
 $taskCaseLog=Join-Path $taskCaseOutput 'run.log'
 & (Join-Path $PSScriptRoot $taskRun.Script) -Runtime $taskRuntime -Output $taskCaseOutput *> $taskCaseLog
 Get-Content -LiteralPath $taskCaseLog -Tail 5
}
