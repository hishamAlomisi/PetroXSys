# Account statement tree placement

The account statement exposes **تضمين شجرة الحسابات** to the left of both tab titles. It defaults to checked. Checked mode keeps the existing tree inside the centered field card. Unchecked mode moves that same control into a full-height right column occupying 20% of the host tab, while the field card and records occupy the remaining 80%. The field card aligns to the right of that remaining area.

The preference is saved immediately in `%LOCALAPPDATA%/PetroX/AccountStatementLayout.xml` and restored when the statement is opened again. Missing, invalid or unreadable preferences use embedded mode. Saving uses a temporary file and atomic replacement. A save failure is reported to the user.

The tree instance, checked accounts, expanded branches, report filters, selected record and loaded ledger remain intact when changing the option. The detached tree follows the page's design scale and scrolls inside its own viewport. The records continue to scroll inside their grid.

## Verification

Build: `./Build.ps1 -Configuration Release`

Run: `./verification/menu-layout/Run-MenuLayoutRegression.ps1 -AccountStatementOnly -Output verification/menu-layout/account-statement-tree`

Result: **1,077 passed, 0 failed**.

Coverage includes both tabs and tree positions at 900×680, 1280×720 and 1600×900, fonts of 7, 9 and 14 points, and design scales of 70%, 80% and 100%. Settings tests use an isolated fixture file, reopen the form and start separate verification processes for each saved value. Populated layout checks use 120 synthetic accounts and records, including independent tree/grid scrolling and preserved selections, action dispatch and permissions.

`DatabaseAccess=false`; `UserSettingsModified=false`. The verifier never reads or changes the user's saved tree preference.

The `statement-embedded-tab-*.png` and `statement-detached-tab-*.png` files show synthetic populated screens at 80% design scale. The `account-statement-*.png` files capture empty layouts at 100%.
