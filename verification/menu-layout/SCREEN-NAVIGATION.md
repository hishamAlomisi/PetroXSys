# Screen field navigation

Right-click the input card to open Navigation Order or Restore Default Order.
The dialog lists field captions, supports moving the selected item up/down,
and writes only after Save. Close and Escape discard the draft, including a
draft reset. Restore followed by Save removes the screen's custom order.

Orders are shared per screen in the connected database, like the existing
application display settings. The saving user and UTC time are recorded.
Keys use the actual form type and stable editor names rather than translated
captions. Internal controls in account/date editors remain a single field.
Missing controls are skipped and newly introduced fields are appended.
Disabled/hidden controls are skipped during traversal. Actions remain after
fields and editable grids retain their normal cell navigation. Without a
saved order, navigation uses the fixed adopted order captured on 2026-12-06
for currency purchases, receipts, journal entries and spending. Other screens
retain their original navigation. Restore followed by Save removes the custom
order and immediately applies that screen's adopted order.

Database Update in the connection/settings screen discovers the embedded
System/008-screen-navigation-order.sql migration automatically. It creates
dbo.tblScreenNavigationOrder idempotently through SchemaMigrationRunner.
System/010-adopted-presentation-defaults.sql seeds missing adopted orders and
display preferences. Database Update also repeats its missing-only seed after
migrations, so existing custom settings are preserved even on later updates.
The same update package retains Accounting/004-multiple-receipts.sql, including
its new tables and permission data. No accounting rows are changed by the
navigation migration. Existing databases without the navigation table continue
using defaults; saving asks the user to run Database Update first.

Verification commands:

    .\Build.ps1 -Configuration Release
    .\verification\menu-layout\Run-MenuLayoutRegression.ps1 -NavigationOrdersOnly -Output "$env:TEMP\PetroX-navigation-order"
    .\verification\menu-layout\Run-MultiReceiptSqlRegression.ps1

The UI harness uses designer-only screens and an in-memory persistence fixture.
The SQL harness creates and drops its own uniquely named database; it never
reads application connection settings or opens the user's database.
