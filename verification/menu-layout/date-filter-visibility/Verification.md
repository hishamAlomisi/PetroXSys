# Date filter visibility verification

Date: December 5, 2026.

The account statement's two WPF tabs now collapse the entire end-date field unless the selected bound mode is `between`. The first date remains present. The same range rule is shared by the native period component and native report filters; the recognized Arabic captions are `خلال فترة`, `خلال الفترة من`, and the corresponding `من إلى` variants. Day, until-day, month, year, and unrelated period captions hide the second date.

The change retains the original controls, selected date values, data sources, query values, and existing business event handlers. WPF selection handling uses the selected query value rather than ComboBox.Text, which can still contain the previous caption during SelectionChanged.

## Focused results

- Release build: succeeded with `./Build.ps1 -Configuration Release`.
- Executable: `E:\PetroXSys\artifacts\Release\PetroX.exe`.
- `-DateFiltersOnly`: 558 checks passed, zero failed; covers 21 date pairs across 19 native report screens, reordered modes, both supported range captions, unchanged date values, and existing source editor identities.
- `-AccountStatementOnly`: 2160 checks passed, zero failed; covers both WPF tabs, embedded and detached account trees, visible and collapsed end dates, retained date values, layout at 900/1280/1600 pixel widths, fonts 7/9/14, and design scales 70/80/100 percent.
- Total focused checks: 2718 passed, zero failed.
- No user database was loaded or modified. No user display or account-tree preferences were modified; persistence fixtures use verification-only paths.

Commands, run from the checkout:

```powershell
./verification/menu-layout/Run-MenuLayoutRegression.ps1 -DateFiltersOnly -Output verification/menu-layout/date-filter-visibility
./verification/menu-layout/Run-MenuLayoutRegression.ps1 -AccountStatementOnly -Output verification/menu-layout/date-filter-statement
```

Representative rendered images were inspected in `verification/menu-layout/date-filter-statement`: `account-statement-wpf-tab-0.png`, `account-statement-range-tab-0.png`, and `account-statement-detached-tab-1.png`. Additional images cover the other tab and detached range mode.

## Broader legacy layout check

`-StatementsOnly` still reports geometry failures exclusively in the pre-existing native `frm_AccountingReport` layout. An isolated baseline temporarily restored the previous report-filter policy, rebuilt, and ran the same suite. The new policy was then restored and the final Release executable rebuilt.

- Previous report-filter policy: 264 geometry failures.
- Updated report-filter policy: 256 geometry failures.
- New geometry failures relative to baseline: zero.
- Eight previous end-date reachability failures disappear because the end date is correctly hidden outside range mode.

The baseline and current logs/results are retained in `date-filter-native-baseline` and `date-filter-native-layout`. The legacy layout defects and the broader migration of remaining hybrid screens to WPF remain separate unfinished work; this update completes the date-filter visibility requirement.
