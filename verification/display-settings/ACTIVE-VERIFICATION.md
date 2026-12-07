# Reusable composite field verification

Run `Run-CompositeVerification.ps1` after building the solution, or let the script build Release first.

The active suite covers the reusable field controls and automatic migration:

- DisplayRegression: saved settings, styling, preview and all registered designer forms.
- DisplayIsolationRegression: login/settings isolation, button rendering and grid colors.
- FieldColumnRegression: per-column caption/input widths, mixed one/two-field rows, table spans, accounts/users/receipt geometry, font reset, DPI and independent field frames.
- SpacingSettingsRegression: margin/padding dialog, directional/unified editing, XML migration, alignment, preview, font-style reset and screen design percentage editing, validation, cloning and XML/shared JSON persistence.
- CompositeEventRegression: preservation of original native controls, event delegates and live data binding; all registered forms; nested quantity/action host.
- FieldSpacingRegression: native input insets and literal caption alignment for standalone input helpers.
- CaptionPaintRegression: single native caption painting for Label/LabelX, transparent and opaque backgrounds, RTL/LTR, alignment, fonts, partial invalidation, screen/print parity and original Paint events.
- NaturalFieldHeightRegression: normal editor heights independent of multiline notes, content-sized field/action containers and the remaining space allocated to the grid.
- TitleBarLayoutRegression: compact full-height New/Exit buttons pinned to the right/left edges, equal-width native date/type editors beside Exit, bottom alignment, clear title text, resize/font/DPI stability and preserved original events across the 12 title bars with embedded controls.
- NativeDateRenderingRegression: consistent native date layout when focus changes, with keyboard segments, formats, calendar, checkbox and themed colors preserved.
- HeaderLayoutRegression: one header row with proportionally reduced menu fonts, icons, logo, search and clock; no overflow or overlap from 900 to 1920 pixels, with font-size restoration after resizing.
- PeriodStatementRegression: content-sized selector and full-date editors in one shared frame, conditional inline end date, preserved original controls and events, and account-statement geometry at multiple sizes and fonts.

`latest-composite/` contains results for the delivered build. The older compact/plain decorator regression files and `latest/` reports describe the previous architecture, whose native editors remained direct children of the original containers. They are retained as historical reference; their old parent/cell assertions are superseded by the composite migration checks above.

Tests create designer-only forms and synthetic bound data, without loading business data or invoking database handlers.

Screen design percentage applies to record pages and ordinary screens, including labels, inputs, action buttons, grids and spacing. The default is 80%, including older settings without the saved value; 100% restores the original design. The main shell and its menus remain at their existing size. Record pages apply the saved scale before loading or first paint.

After a Release build, run `verification/menu-layout/Run-MenuLayoutRegression.ps1 -ReceiptZoomOnly` to verify 80%, 70% and 100%, initial scale before loading or painting, shared scaling on record pages, field/action geometry and the ledger filling the remaining viewport. Run `Run-SpacingSettingsRegression.ps1` for the settings editor and persistence checks. Both suites avoid the user's database and saved preferences.

Customer Spending and Simple Journal now use an explicit WPF voucher template with the existing Receipt RecordPage, InputField, RecordFilter, action styles and ledger styles. Each keeps its original field order: Spending retains its handling field, and Simple Journal retains the blank opposite its multiline notes. Native data controls and business handlers remain in a hidden source container with two-way bindings; permission updates restrict WPF targets without detaching original delegates. The generic WPF conversion remains removed. Other menu pages retain their existing layouts, and screen design percentage remains available with the existing default of 80%.

Run `verification/menu-layout/Run-MenuLayoutRegression.ps1 -VouchersOnly -Output verification/menu-layout/customer-voucher-wpf` for Receipt parity at 70%, 80% and 100%, multiple viewport/font sizes, pre-display compression, content-sized containers, field order, original action dispatch and availability, two-way editors/catalog refresh, permissions, row selection and pinned resets. This uses synthetic records and suppresses business loading. Run `Run-CompositeEventRegression.ps1 -RegistryOnly -Output verification/menu-layout/customer-voucher-events` to audit the active menu's registered designer forms for original control references, event delegates, bindings and Arabic captions without invoking business loading or database handlers. The full composite suite also contains field-adoption geometry assertions for a different display path.

## Selective rollback, December 5, 2026

The later generic WPF screen conversion has been removed at the user's request. Ordinary screens again use their existing native record layout and original controls. Quick Sales and Sales Returns again host their original native grids. The legacy Accounting Report layout changes made as part of that conversion have also been reverted. Customer vouchers retain their earlier explicit WPF templates and subsequent unrelated fixes.

The account statement retains its current WPF fields, date order and conditional end date, together with the persisted embedded-tree option and twenty-percent detached tree. Login design and behavior, grid context-menu alignment/wrapping/automatic width and persistence, number/print presentation, input focus highlighting, message-button fitting, and the ninety-percent basic settings card with two equal field columns are retained.

Use `verification/menu-layout/Run-MenuLayoutRegression.ps1 -NativeScreensOnly -Output verification/menu-layout/native-rollback` to verify restored native controls, removed generic hosts, original Quick Sales/Returns grids, settings geometry and message-button fitting without business loading. The old `-WpfScreensOnly` conversion checks have been replaced by these rollback checks. Recheck retained features with `-AccountStatementOnly`, `-DateFiltersOnly`, grid-command regression, login-design regression, registry event regression and number-formatting regression. These checks use isolated preferences and synthetic records without accessing the user's database.

The Release build and all seven rollback/retained-feature suites passed. Results: 298 native rollback checks across 85 registered native forms, 2,187 account-statement checks, 558 date-filter checks, native/WPF grid-command checks, 102 login checks, 245 event-registry checks, and 204 number/compiled-print-function checks. The event registry retained 2,138 original controls and 2,967 original delegates across 61 active menu forms. Aggregate status is in `verification/menu-layout/selective-rollback-results.json`. Actual print rendering was not rerun. Visual inspection covered the restored Users and Basic Settings screens and both account-statement tree positions.
