# سند قبض متعدد

The voucher menu places this screen between separators after customer payments.
It uses the existing receipt page, heading, account search, date editor, display
preferences, main tabs, permissions and report viewer conventions.

The versioned migration is Accounting/004-multiple-receipts.sql. The main window
prepares this single migration before loading permissions. The database setup
updater also includes it. An installation failure disables this menu item and
exposes the error in its tooltip.

Headers live in tblEntries with DocType = سند قبض متعدد and Debited = 0.
tblMultiReceiptHeaders stores the fund, optional branch and concurrency token.
The independent source line table is dbo.[سند صرف متعدد], retaining the physical
table name requested by the user. This is a receipt screen; it does not write
tblReceiving or reuse customer receipt rows.

EntryID always means the actual tblEntries.ID. The visible number is a separate
DocID, generated for this document type under a transaction lock. Each source
line owns two explicit detail IDs. Creation, edits, deletion, header changes and
posting use the existing accounting transaction guard. Row versions reject stale
line/header edits. Posted vouchers cannot change until unposted. Their grids
remain scrollable while cell editors are disabled.

The linked calculation is:

    account amount = amount * source rate / account rate

Entering account amount derives source rate when amount exists, or source amount
when it is empty. Recalculation suppresses recursive updates. A manually chosen
account currency remains independent; otherwise a new line follows the source
currency. Values retain ten decimal places. Balance validation compares both
base equivalents at eight decimal places to accommodate conversion division
and the legacy floating-point journal columns.

Only one unsaved trailing row exists. Enter saves that row and its two journal
legs atomically, reads back identities/time in the same transaction, then focuses
the next amount cell. Enter first accepts an open account/currency suggestion
list. Header changes require the Edit button before saving further detail rows.

The multi-line printable voucher uses the existing ReportViewer, date format
dd/MM/yyyy, and a PDF/export name containing type, fund, date and number.

## Verification

Run-MultiReceiptRegression.ps1 checks calculations, states, permissions,
field/ledger geometry at 9/12/18 points, focus, menu placement, PDF/image rendering
and export naming without database access or settings writes. Its output
defaults to the temporary directory PetroX-multiple-receipt.

Run-MultiReceiptSqlRegression.ps1 creates a uniquely named SQL fixture database
on the local instance using Windows authentication. Data/log files stay in a
uniquely named verification directory in this checkout. It never reads application
connection settings or opens the user's database. It checks migration idempotence,
permission inheritance, independent numbering, multiple rows and linked legs,
timestamps, updates, optimistic concurrency, rollback on insert/update failure,
posting guards, unposting, isolated deletes, concurrent creation and audit records.
The fixture database is dropped in finally.
