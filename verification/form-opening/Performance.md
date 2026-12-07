# Form opening performance

The Release benchmark opened each form in the application's existing tab control on an STA thread with WinForms cross-thread checks enabled. It used a dedicated SQL Server LocalDB instance seeded with 12,000 synthetic accounts and 12,000 records per ledger, of which 1,000 matched the opening date. It used the supplied checkout at `E:\PetroXSys` because `D:\TestApp\PetroXSys` was unavailable.

## Opening time

Times are milliseconds from the opening request through `Shown` and the first dispatcher-idle drain. Cold runs use a fresh process after seeding the application's lookup tables. Warm figures are the medians of three subsequent openings. Each benchmark ran the same type enumeration in the harness, so the values exclude the additional benefit of removing that enumeration from the menu handler.

| Screen | Cold before | Cold after | Warm before | Warm after |
| --- | ---: | ---: | ---: | ---: |
| Customer receipt | 1,736 | 1,220 | 469 | 477 |
| Customer spending voucher | 3,693 | 1,248 | 3,082 | 610 |
| Simple journal entry | 6,118 | 1,336 | 5,389 | 835 |

In a separate warm test, a transaction held the receipt table lock for 650 ms from just before opening. SQL execution took 587 ms before the fix and 594 ms afterward. The form reached first dispatcher idle in 1,076 ms before and 234 ms afterward. Records were available at 797 ms afterward. The same test on spending reached first dispatcher idle in 3,054 ms before and 462 ms afterward, with records available at 802 ms.

## Measured causes and fixes

- The spending voucher spent a warm median of 2,538 ms binding its lookup lists and the simple journal spent 5,014 ms. Profiling the intermediate build showed that binding a large account list in each hidden WinForms picker cost about 700 ms per picker in a representative run. Filtering and copying the table took 17–24 ms per list and projecting it into a WPF account picker took 9–14 ms. The fix configures the native display and value members before assigning rows, skips native autocomplete for the hidden lists, and projects the completed binding into WPF once. The final warm medians for the full lookup stage were 206 ms for spending and 409 ms for simple journal.
- The receipt's uncontended warm SQL execution took about 8 ms. The lock test showed that waiting for SQL could hold up the entire opening. Initial ledger reads for all three screens now use dedicated connections and asynchronous opening. Receipt uses asynchronous command execution and materializes the table on a worker. Spending and journal run the existing adapter fill on a worker to retain its table schema and merge behavior. Bindings run on the UI thread. A newer refresh, search result, document navigation, or form disposal supersedes any pending opening read.
- WinForms construction, WPF XAML, ElementHost creation, display application, card fitting, Load, Shown, and the render/message drain were measured separately. On representative warm voucher runs, `RecordDisplay.Apply` took about 4–6 ms and its first `FitCard` took about 3–4 ms. Later fit calls were usually below 0.2 ms. The layout calculations remain in place. Record styles now share a dictionary per WPF dispatcher instead of creating separate copies in the page, view, and filter. Each view keeps its local resources and uses the existing templates.
- The menu now constructs the supplied type directly. The first assembly type scan cost about 9–12 ms in the baseline. For restricted users, the opening query applies the existing user-only permission before requesting records. The account permission query also uses a SQL-compatible alias for its existing exception filter.

## Verification

- Built with `./Build.ps1 -Configuration Release`.
- The customer-voucher suite passed 3,928 checks and the receipt-zoom suite passed 1,125 checks. The fixtures exercise multiple viewport sizes, 9- and 14-point fonts, display scaling, and design zoom. They run without the application database.
- Receipt and spending reference captures matched pixel for pixel. The journal capture differed at two pixels on the text insertion caret.
- All three SQL-backed forms passed close, draft input, and statement selection checks while opening. The restricted fixture account received its expected 500 records per screen. Statement navigation now scrolls the visible WPF ledger when the corresponding WinForms grid is hidden.
- The multiple-receipt suite reported the same three host-sizing failures with the original and shared resource declarations.
- A broader record-appearance check stops at an outdated ledger-document fixture. The expected list omits the existing multiple-receipt document type.
- The standalone statement-document suite reaches its date-editor checks and stops at a reflection call using four arguments to the existing five-argument `RecordNativeStyle.Apply` method.

## Reproduction

Create a separate LocalDB instance named `PetroXOpeningProbe`, start it, and run `Run-OpeningProbe.ps1 -Setup` once. The fixture creates uniquely named database files in the temporary directory. Run `Run-OpeningProbe.ps1 -Output <log-path>` against the current Release. Set `PETROX_PROBE_USER=4` to repeat the same checks with the restricted account. Use `-LegacyAutoLoad -Iterations 4 -BlockedIterations 2` or `-Lifecycle` with the corresponding earlier build to reproduce the original measurements above. Use different output paths for separate builds. The application timing scopes are opt-in through `PETROX_OPENING_TIMINGS=1`.

## Opening with records loaded on demand

The account, currency, branch, material, shift, worker, pump and permission lookups used by the updated screens are reused within the database session. Forms receive their own tables for binding and filtering. The account tree is derived from the shared account table. Successful account changes refresh the account and fund lists and invalidate the derived tree and directory views.

The three voucher screens opened with empty ledgers even when an exclusive SQL lock was held until the form reached first dispatcher idle. Each screen opened the requested entry from the statement, and the restricted user could not open another user's entry. An explicit refresh returned 1,000 rows for the administrator and 500 for the restricted user. The fixture also confirmed that account edits stay local to each table copy and that refresh propagates account insertion, rename and deletion to account lists and branch trees.

Each range is the two observations from the administrator and restricted-user runs. The figures measure time to first dispatcher idle. The warm observation holds the SQL lock until first idle. The current run and the original benchmark above used different run conditions.

| Screen | Cold opening | Warm opening with ledger locked |
| --- | ---: | ---: |
| Customer receipt | 933–1,111 ms | 285–388 ms |
| Customer spending voucher | 1,063–1,143 ms | 772–785 ms |
| Simple journal entry | 1,240–1,278 ms | 844–876 ms |

The voucher and receipt-zoom geometry suites passed 5,053 checks on the Release build. Geometry and SQL tests used synthetic fixtures.

## Account statement WPF conversion

The main tab host opened the account statement four times against the same isolated LocalDB fixture with 12,000 accounts. Times measure first dispatcher idle from the opening request. The warm figures are the median of the three subsequent openings.

| Measurement | Previous screen | WPF screen |
| --- | ---: | ---: |
| Cold first paint and input | 5.14 s | 1.20 s |
| Warm first paint and input | 4.81 s | 0.23 s |
| Warm account tree ready | 4.81 s | 0.40 s |

Run `Run-OpeningProbe.ps1 -PrepareStatement` once after the common fixture setup. Run `Run-OpeningProbe.ps1 -AccountStatement -Iterations 4 -Output <log-path>` for the statement measurements. Use `-Runtime` to measure an earlier build with the same fixture.

The database-free `Run-MenuLayoutRegression.ps1 -AccountStatementOnly` suite passed 153 checks across both tabs at three viewport sizes and three font sizes. Its synthetic data covers period controls, tree and account selection, permissions, the document command, and the rows passed to selected printing. The 3,928 customer voucher geometry checks also passed. The broader statement-document suite reported ten failures in its receipt fixture, which provides records only in memory and bypasses the receipt's initialization. The isolated SQL probe passed receipt document selection and refresh. Posting a match and rendering printed reports require an accounting fixture beyond these checks.
