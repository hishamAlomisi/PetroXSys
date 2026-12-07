# Modern login verification

Date: 2026-12-05

The login screen follows the supplied modern login reference. The background and empty card are embedded directly from `b.png`; the embedded asset has the same SHA-256 hash as the supplied file. Username, password, actions and title-bar controls are actual WPF controls, rendered in a single ElementHost. Tajawal fonts are packaged with the application.

The original WinForms data sources remain hidden. Username selections, editable text, user-group values, password state and action events are synchronized with those sources. Authentication, connection recovery and saved-user business logic remain in the original login handlers. The database/server status line remains available below the actions.

## Validation

- `./Build.ps1 -Configuration Release`: succeeded.
- Executable: `E:\PetroXSys\artifacts\Release\PetroX.exe`.
- `./verification/display-settings/Run-LoginDesignRegression.ps1`: 95 passed, 0 failed.
- Geometry checked at client sizes 1536 x 1024, 1152 x 768, 960 x 640, 768 x 512 and 1280 x 720, plus a bound-data case. Captures use WPF device-independent coordinates, so their pixel dimensions can differ from the form's client dimensions at non-100% Windows scaling.
- Reviewed rendered captures against the reference, including the bound Arabic username, smallest size and wide aspect ratio. Fields and actions remain inside the card, retain their relative proportions and do not overlap.
- Verified two-way username catalog/group binding, Arabic text alignment, editable usernames, masked passwords, enabled/read-only states and the database status label.
- Verified routing to the original action events, Enter, Escape, opening/closing the real username drop-down, correct popup width, disabled actions, minimize and close. Action observers replace the authentication handlers only inside the test and are removed afterward.
- Verified that record display preferences do not change the visible login layout.
- Updated the existing RecordFormsRegression login assertions for the WPF surface and preserved hidden sources; the combined regression harness compiles successfully. The full record-form suite was not run for this login change.

The verification-only login constructor skips data initialization and Load-time database access. Tests use synthetic users and passwords and do not load or modify the user's database or settings. A real database login was not exercised.

The initial window preserves the reference aspect ratio and fits within 90% of the current monitor's working area. Arbitrary wider host sizes preserve the artwork proportions using navy side margins.
