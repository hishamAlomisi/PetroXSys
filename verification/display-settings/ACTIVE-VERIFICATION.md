# Reusable composite field verification

Run `Run-CompositeVerification.ps1` after building the solution, or let the script build Release first.

The active suite covers the reusable field controls and automatic migration:

- DisplayRegression: saved settings, styling, preview and all registered designer forms.
- DisplayIsolationRegression: login/settings isolation, button rendering and grid colors.
- FieldColumnRegression: per-column caption/input widths, mixed one/two-field rows, table spans, accounts/users/receipt geometry, font reset, DPI and independent field frames.
- SpacingSettingsRegression: margin/padding dialog, directional/unified editing, XML migration, alignment, preview and font-style reset.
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
