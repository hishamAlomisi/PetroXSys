Compact display settings verification

Run Run-DisplayRegression.ps1 after building the source in Release configuration.
It uses .NET Framework's 32-bit C# compiler and runs the harness on an STA thread.

verification.json records the assertions from the latest successful run. The
harness also constructs all 107 forms in the DPI reference registry. The smoke test
preserves original controls and checks category fonts on included application
controls. Dashboard, settings editor, and ReportViewer-owned controls have their
own rendering and are excluded from global category styling as implemented.

Checks include retained quick-sale reference fonts, the requested mint labels,
button font/color editing, independent grid background and field border colors,
isolated atomic XML persistence and compatibility with older seven-category files,
corrupt configuration recovery, unreadable-size validation, ordinary and custom
focus colors, configured colors on leave, semantic computed warning colors,
dynamic controls, grid editing, repeated grid palettes, independent grid style
ownership, transparent title reset, tab captions, RTL settings editor visibility,
dirty drafts and preview changes, saved 7-point button fonts, and 18-point
category fonts while retaining all original controls on five legacy forms.
An 800x340 embedded settings case checks that all footer actions remain within
the visible client area, use no padding or margin, and retain their text glyphs
compared with an unclipped raster reference.

Legacy designers are initialized without running the business constructor.
Audited modern forms are constructed with fixtures and are not shown. Screenshot
capture strips legacy Load/Shown delegates before showing with zero opacity.
No database reads or writes, no messages, and no user's display preference file
were accessed by the verification harness.

Separate DPI geometry simulation results are provided in the DPI verification
directory. Those tests simulate 96/120/144/192 DPI without changing Windows
display settings. They do not constitute physical multi-device display testing.

registered-forms.json contains the per-form smoke results. regression.log contains
execution output. Screenshots include the settings rows, field/button/grid
preview, header preview, and the compact embedded settings case.

Run the other Run-*.ps1 scripts in this directory for table-field decoration,
plain Panel/GroupBox fields, compact geometry, plain geometry, and display
isolation. Plain geometry checks cover readable captions, non-overlapping
buttons and fields, paragraph wrapping, original row membership and multiline
spans, and stable positions and sizes after repeated font changes. Isolation
also checks an open settings tab while the outer shell reapplies the palette.
The latest complete delivery results and screenshots are stored in latest/.
