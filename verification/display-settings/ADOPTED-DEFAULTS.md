# Adopted presentation defaults

The fixed baseline in `dataAcess/PresentationDefaults.xml` captures the saved
settings from 2026-12-06: display revision 81 (80% screen design scale), nine
grid layouts and 70 navigation fields across four screens. It contains no
connection credentials or accounting data. Later user saves never change it.

Display Restore Default creates a fresh copy of the adopted display settings.
Grid Restore uses the adopted widths, alignment, wrapping, visibility and
automatic sizing. Automatic columns still measure their current content.
Grid changes, including Restore, remain drafts until the existing Save command.
Private columns controlled by the screen remain private. Layout overrides stay
per user; the fixed baseline also applies to new users. Navigation reset uses
the adopted order, skips unavailable fields and appends new fields.

The database updater packages 26 migrations. Added scripts:

- `Accounting/005-daily-sales-payment-details.sql`: the payment detail table,
  primary key, entry-detail foreign key and payment-kind constraint previously
  created only by daily-sales posting.
- `System/009-account-search-options.sql`: the account-search preference column
  previously created only by the basic system settings screen.
- `System/010-adopted-presentation-defaults.sql`: the immutable XML baseline and
  missing display/navigation defaults. The updater repeats this seed after
  migration execution; existing preferences and custom navigation are retained.

The schema review compared current runtime schema creation with the embedded
migration package for display settings, navigation, basic settings, dashboard,
notifications, tanks, allocations and daily sales. Existing notification update
triggers are already included in the packaged notification installer. Historical
migrations were left unchanged to preserve receipt checksums. Legacy database
creation modules and temporary accounting tables are outside this feature audit.
The packaged-resource inventory covers all 17 current feature tables and five
guarded column additions found in those schema creators.

Verification:

    .\Build.ps1 -Configuration Release
    .\verification\display-settings\Run-AdoptedDefaultsRegression.ps1
    .\verification\menu-layout\Run-MenuLayoutRegression.ps1 -NavigationOrdersOnly
    .\verification\menu-layout\Run-RecordAppearanceRegression.ps1 -GridCommandsOnly

The adopted-defaults harness uses temporary settings folders and synthetic grids.
Its optional `-UserConfig` argument reads connection authentication privately,
connects to master and creates a uniquely named QA database. It tests repeated
seeding, missing data repair, custom preference preservation and reset fallback,
then drops only that QA database. It never opens the configured user database.

Validated on 2026-12-06: Release build succeeded; 1,971 adopted-default and
isolated SQL checks, 91 navigation checks, 1,125 receipt geometry checks,
324 number/RDLC rendering checks, native/WPF grid command checks and record
editor checks passed. The geometry assertion accepts WPF automatic row height
(`NaN`) and measures its finite minimum height when checking the outer zoom.
