using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.IO;
using System.Security;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using dataAcess.Presentation;

namespace dataAcess.forms
{
    public partial class frmAccountsReports
    {
        private const string LayoutSettingsName = "AccountStatementLayout";
        private AccountStatementView view;
        private Grid statementScreen;
        private Grid detachedTreeHost;
        private readonly string layoutSettingsPath;
        public RecordPage Page { get; private set; }

        private DataGrid dgv => Page.Records;
        private TabControl superTabControl1 => view.superTabControl1;
        private ComboBox cmbRptType1 => view.cmbRptType1;
        private ComboBox cmbShowType1 => view.cmbShowType1;
        private ComboBox cmbShowType2 => view.cmbShowType2;
        private ComboBox cmbAccountType => view.cmbAccountType;
        private ComboBox cmbCurrency1 => view.cmbCurrency1;
        private ComboBox cmbCurrency2 => view.cmbCurrency2;
        private ComboBox cmbDoc => view.cmbDoc;
        private TextBox txtAccountName => view.txtAccountName;
        private ListBox lbxAccounts => view.lbxAccounts;
        private string AccountName => Convert.ToString((lbxAccounts.SelectedItem as DataRowView)?["accountName"]);
        private DateSelector dtp_1 => view.dtp_1;
        private DateSelector dtp_2 => view.dtp_2;
        private DateSelector dtpTo_1 => view.dtpTo_1;
        private DateSelector dtpTo_2 => view.dtpTo_2;
        private CheckBox chkHideZero => view.chkHideZero;
        private CheckBox chkShowEradatDetails => view.chkShowEradatDetails;
        private CheckBox chkHideEradat => view.chkHideEradat;
        private CheckBox chkInvoiceDetails => view.chkInvoiceDetails;
        private CheckBox chkWithoutBackAmount => view.chkWithoutBackAmount;
        private CheckBox chkWithDetials => view.chkWithDetials;
        private RecordButton btnRefersh => view.btnRefersh;
        private RecordButton btnRefresh2 => view.btnRefresh2;
        private RecordButton btnPrintAll1 => view.btnPrintAll1;
        private RecordButton btnPrintAll2 => view.btnPrintAll2;
        private RecordButton btnPrintOne1 => view.btnPrintOne1;
        private RecordButton btnPrintOne2 => view.btnPrintOne2;
        private RecordButton btnEditDoc => view.btnEditDoc;
        private RecordButton btnEditDoc2 => view.btnEditDoc2;

        private StatementAccountNode accountTree = StatementAccountNode.Build(new DataTable());
        private DataTable ledgerTable;
        private DateTime allAccountsThrough = DateTime.Today;
        private DataRow lastSelectedRow;
        private bool singleBalanceManuallyDisabled;
        private bool managedOpen;
        private readonly HashSet<string> restrictedControls = new HashSet<string>(StringComparer.Ordinal);
        private bool Allowed(Control control) => !restrictedControls.Contains(control.Name);

        public frmAccountsReports() : this(true) { }

        internal frmAccountsReports(bool loadLookups) : this(loadLookups, loadLookups ? AccountTreeLayoutSettings.PathFor(LayoutSettingsName) : null) { }

        internal frmAccountsReports(bool loadLookups, string settingsPath)
        {
            layoutSettingsPath = settingsPath;
            using var timing = FormOpeningTiming.Measure("Account statement form");
            InitializeComponent();
            BranchRecordScreen.ConfigureReport(this, () => { if (superTabControl1.SelectedIndex == 1) buttonX2_Click(btnRefresh2, EventArgs.Empty); else btnRefersh_Click(btnRefersh, EventArgs.Empty); }, dgv);
            bool includeTree = AccountTreeLayoutSettings.Load(layoutSettingsPath);
            view.SetIncludeAccountTree(includeTree);
            PositionAccountTree(includeTree);
            view.IncludeAccountTreeChanged += (sender, args) =>
            {
                PositionAccountTree(view.IncludeAccountTree);
                try { AccountTreeLayoutSettings.Save(layoutSettingsPath, LayoutSettingsName, view.IncludeAccountTree); }
                catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is SecurityException)
                {
                    System.Windows.Forms.MessageBox.Show(this, "تعذر حفظ خيار تضمين شجرة الحسابات.\n" + error.Message,
                        Text, System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                }
            };
            InitializeForOpening(initalData);
            if (loadLookups)
            {
                AccountDirectoryUpdates.Watch(this, RefreshStatementDirectory);
                Load += (sender, args) => applayPermissions.getFormPermission(this);
                Shown += async (sender, args) =>
                {
                    if (!managedOpen) await LoadLookupsAsync(CancellationToken.None);
                };
            }
        }

        public override bool ReuseManagedTab => true;

        public override void PrepareManagedOpen(bool reopening)
        {
            managedOpen = true;
            if (!reopening) return;
            BindCurrencyChoices();
            foreach (var choice in new[] { cmbRptType1, cmbShowType1, cmbShowType2, cmbAccountType, cmbCurrency1, cmbCurrency2, cmbDoc })
                choice.SelectedIndex = 0;
            foreach (var date in new[] { dtp_1, dtp_2, dtpTo_1, dtpTo_2 })
            {
                date.Value = DateTime.Today;
                date.ResetText();
            }
            superTabControl1.SelectedIndex = 0;
            chkHideEradat.IsChecked = chkWithDetials.IsChecked = chkWithoutBackAmount.IsChecked = chkInvoiceDetails.IsChecked = false;
            chkHideZero.IsChecked = chkShowEradatDetails.IsChecked = true;
            singleBalanceManuallyDisabled = false;
        }

        public override Task RefreshManagedOpenAsync(bool reopening, CancellationToken cancellationToken) =>
            LoadLookupsAsync(cancellationToken);

        public override void ReleaseManagedData()
        {
            BindLedger(null);
            dtRows.Dispose();
            dtRows = new DataTable();
            printedStatement = null;
            view.treeVew.ItemsSource = null;
            accountTree = StatementAccountNode.Build(new DataTable());
            lbxAccounts.ItemsSource = null;
            dtLbxAccounts.Dispose();
            dtLbxAccounts = new DataTable();
            dtAllSelectedAccounts.Dispose();
            dtAllSelectedAccounts = new DataTable();
            selectedAccounts = null;
            txtAccountName.Clear();
        }

        private void InitializeComponent()
        {
            Name = "frmAccountsReports";
            Text = "كشف حساب";
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            ClientSize = new System.Drawing.Size(1214, 519);
            view = new AccountStatementView();
            Page = new RecordPage { Title = Text, Fields = view, PreferredCardWidth = 892, MinimumFieldsWidth = 580 };
            Page.InputCard.Margin = new Thickness(10, 10, 10, 10);
            Page.TitleStripe.ClipToBounds = true;
            if (Page.LedgerLayer.Parent is Border sheet)
            {
                sheet.Margin = new Thickness(1);
                sheet.Padding = new Thickness(4, 0, 4, 0);
                sheet.Background = Brushes.Transparent;
                sheet.BorderThickness = new Thickness();
            }
            Page.SetActionsVisible(false);
            btnEditDoc2.Tag = Geometry.Parse("F0 M12,1 A11,11 0 1 1 11.99,1 Z M6,12 L10,16 L18,8 L16,6 L10,12 L8,10 Z");
            view.AccountSearchField.ConfigurePin(() =>
            {
                string text = txtAccountName.Text;
                object id = lbxAccounts.SelectedValue;
                return () =>
                {
                    txtAccountName.Text = text;
                    lbxAccounts.SelectedValue = id;
                };
            });
            dgv.Name = "dgv";
            dgv.HeadersVisibility = DataGridHeadersVisibility.None;
            dgv.SelectionMode = DataGridSelectionMode.Extended;
            dgv.SelectionUnit = DataGridSelectionUnit.CellOrRowHeader;
            dgv.EnableRowVirtualization = true;
            dgv.EnableColumnVirtualization = true;
            dgv.CurrentCellChanged += (sender, args) => dgvSelection();
            dgv.SelectedCellsChanged += (sender, args) => dgvSelection();
            dgv.LoadingRow += (sender, args) => ApplyRowTone(args.Row);
            dgv.MouseDoubleClick += OpenLedgerAccount;

            btnRefersh.Click += btnRefersh_Click;
            btnRefresh2.Click += buttonX2_Click;
            btnPrintAll1.Click += btnPrintAll1_Click;
            btnPrintAll2.Click += btnPrintAll2_Click;
            btnPrintOne1.Click += btnPrintOne1_Click;
            btnPrintOne2.Click += btnPrintOne2_Click;
            btnEditDoc.Click += btnEditDoc_Click;
            btnEditDoc2.Click += btnEditDoc2_Click;
            view.btnClose.Click += btnClose_Click;
            view.buttonX6.Click += btnClose_Click;
            btnRefersh.IsDefault = true;
            btnPrintAll1.IsEnabled = btnPrintAll2.IsEnabled = btnPrintOne1.IsEnabled = btnPrintOne2.IsEnabled = false;
            btnEditDoc.IsEnabled = btnEditDoc2.IsEnabled = false;

            cmbRptType1.SelectionChanged += cmbRptType1_SelectedIndexChanged;
            cmbShowType1.SelectionChanged += cmbShowType1_SelectedIndexChanged;
            cmbShowType2.SelectionChanged += cmbShowType1_SelectedIndexChanged;
            cmbCurrency2.SelectionChanged += cmbCurrency2_SelectedIndexChanged;
            chkHideEradat.Checked += chkHideEradat_CheckedChanged;
            chkHideEradat.Unchecked += chkHideEradat_CheckedChanged;
            foreach (var check in new[] { chkWithDetials, chkWithoutBackAmount, chkInvoiceDetails })
            {
                check.Checked += chkWithDetials_CheckedChanged;
                check.Unchecked += chkWithDetials_CheckedChanged;
                check.Foreground = Brushes.DarkGray;
            }
            chkWithDetials.Click += (sender, args) => singleBalanceManuallyDisabled = chkWithDetials.IsChecked != true;
            txtAccountName.TextChanged += txtAccountName_TextChanged;
            txtAccountName.GotKeyboardFocus += txtAccountName_Enter;
            txtAccountName.PreviewKeyDown += txtAccountName_KeyDown;
            lbxAccounts.SelectionChanged += lbxAccounts_SelectedIndexChanged;
            superTabControl1.SelectionChanged += superTabControl1_SelectedTabChanged;
            statementScreen = new Grid { FlowDirection = FlowDirection.LeftToRight };
            statementScreen.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            statementScreen.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0) });
            detachedTreeHost = new Grid { Visibility = Visibility.Collapsed, ClipToBounds = true };
            Grid.SetColumn(detachedTreeHost, 1);
            statementScreen.Children.Add(Page);
            statementScreen.Children.Add(detachedTreeHost);
            Controls.Add(RecordTemplates.Host(statementScreen, "accountStatementWpf"));
        }

        private void PositionAccountTree(bool include)
        {
            view.PositionTree(detachedTreeHost, include);
            statementScreen.ColumnDefinitions[0].Width = new GridLength(include ? 1 : 4, GridUnitType.Star);
            statementScreen.ColumnDefinitions[1].Width = include ? new GridLength(0) : new GridLength(1, GridUnitType.Star);
            detachedTreeHost.Visibility = include ? Visibility.Collapsed : Visibility.Visible;
            if (!include)
                view.treeVew.SetBinding(FrameworkElement.LayoutTransformProperty, new System.Windows.Data.Binding("LayoutTransform") { Source = Page });
            Page.PreferredCardWidth = include ? 892 : 650;
            Page.CardHorizontalAlignment = include ? HorizontalAlignment.Center : HorizontalAlignment.Right;
            Page.FitCard();
        }

        public void ApplyRestrictedControls(ICollection<string> controlNames)
        {
            restrictedControls.Clear();
            restrictedControls.UnionWith(controlNames);
            foreach (Control control in new Control[] {
                btnRefersh, btnRefresh2, btnPrintAll1, btnPrintAll2, btnPrintOne1, btnPrintOne2, btnEditDoc, btnEditDoc2,
                view.btnClose, view.buttonX6, cmbRptType1, cmbShowType1, cmbShowType2, cmbAccountType,
                cmbCurrency1, cmbCurrency2, cmbDoc, txtAccountName, lbxAccounts, dtp_1, dtp_2, dtpTo_1, dtpTo_2,
                chkHideZero, chkHideEradat, chkShowEradatDetails, chkWithDetials, chkWithoutBackAmount, chkInvoiceDetails,
                view.treeVew, superTabControl1, dgv })
            {
                bool permitted = Allowed(control);
                if (control is RecordButton action) action.Permitted = permitted;
                else if (!permitted) control.IsEnabled = false;
            }
            if (controlNames.Contains("buttonX5")) view.btnClose.Permitted = view.buttonX6.Permitted = false;
        }

        private static void BindChoice(ComboBox choice, DataTable source, string display, string value)
        {
            choice.DisplayMemberPath = display;
            choice.SelectedValuePath = value;
            choice.ItemsSource = source.DefaultView;
            choice.SelectedIndex = choice.Items.Count > 0 ? 0 : -1;
        }

        private void BindAccounts(DataTable accounts)
        {
            lbxAccounts.DisplayMemberPath = "accountName";
            lbxAccounts.SelectedValuePath = "id";
            lbxAccounts.ItemsSource = accounts.DefaultView;
        }

        private async Task LoadLookupsAsync(CancellationToken cancellationToken)
        {
            long accountRevision = AccountListSource.Revision;
            using var operation = dataAcess.Presentation.OperationProgress.Begin(this);
            using var timing = FormOpeningTiming.Measure("Account statement load lookups");
            var dispatcher = view.Dispatcher;
            btnRefersh.IsEnabled = btnRefresh2.IsEnabled = false;
            try
            {
                var lookups = await Task.Run(() =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    using var treeAccounts = ReferenceData.TreeAccounts();
                    var tree = StatementAccountNode.Build(treeAccounts);
                    cancellationToken.ThrowIfCancellationRequested();
                    using var accounts = ReferenceData.TreeAccounts(filterAccount: true);
                    return (Tree: tree, Accounts: ReferenceData.Filter(accounts, "accountType='فرعي'"));
                }, cancellationToken).ConfigureAwait(false);
                bool published = await dispatcher.InvokeAsync(() =>
                {
                    if (cancellationToken.IsCancellationRequested || IsDisposed || Disposing) return false;
                    if (accountRevision == AccountListSource.Revision) PublishAccountLookups(lookups.Tree, lookups.Accounts);
                    else
                    {
                        lookups.Accounts.Dispose();
                        RefreshStatementDirectory();
                    }
                    return true;
                });
                if (!published)
                {
                    lookups.Accounts.Dispose();
                    return;
                }
                cancellationToken.ThrowIfCancellationRequested();
                using var documents = await Requests.ReadOpeningRecordsAsync(
                    "SELECT DISTINCT e.DocType FROM dbo.tblFundsInventory f INNER JOIN dbo.tblEntries e ON e.ID = f.EntryID " +
                    "WHERE e.DocType IS NOT NULL ORDER BY e.DocType", cancellationToken).ConfigureAwait(false);
                await dispatcher.InvokeAsync(() =>
                {
                    if (cancellationToken.IsCancellationRequested || IsDisposed || Disposing || !documents.Columns.Contains("DocType")) return;
                    object selected = cmbDoc.SelectedValue;
                    BindDocumentTypes(documents);
                    if (selected != null) cmbDoc.SelectedValue = selected;
                });
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
            }
            catch (Exception exception)
            {
                await dispatcher.InvokeAsync(() =>
                {
                    if (!cancellationToken.IsCancellationRequested && !IsDisposed && !Disposing) msg.errorMsg(exception.Message);
                });
            }
        }

        private void PublishAccountLookups(StatementAccountNode tree, DataTable accounts)
        {
            accountTree = tree;
            view.treeVew.ItemsSource = new[] { accountTree };
            dtLbxAccounts = accounts;
            selectedAccounts = null;
            getLstAccounts();
            btnRefersh.IsEnabled = Allowed(btnRefersh);
            btnRefresh2.IsEnabled = Allowed(btnRefresh2);
        }

        private void RefreshStatementDirectory()
        {
            object selectedId = lbxAccounts.SelectedValue;
            string oldName = AccountName, term = txtAccountName.Text;
            bool searching = !string.IsNullOrWhiteSpace(term) && term != oldName;
            using var accounts = ReferenceData.TreeAccounts();
            var updated = StatementAccountNode.Build(accounts);
            updated.RestoreChoices(accountTree);
            PublishAccountLookups(updated, ReferenceData.Filter(accounts, "accountType='فرعي'"));
            if (searching) FilterAccountSearch(term.Trim());
            lbxAccounts.SelectedValue = selectedId;
            txtAccountName.Text = searching ? term : AccountName;
            if (superTabControl1.SelectedIndex == 1 && lbxAccounts.SelectedIndex < 0)
            {
                CancelReport();
                printedStatement = null;
                BindLedger(null);
            }
        }

        private static readonly HashSet<string> ledgerMetadata = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            { "Conf", "EntryID", "Currency", "currencyID", "AccountID" };

        public Func<DataColumn[], CancellationToken, Task> MeasureLedgerColumnsAsync { private get; set; }

        private static IEnumerable<DataColumn> LedgerColumns(DataTable table) =>
            table.Columns.Cast<DataColumn>().Where(column => !ledgerMetadata.Contains(column.ColumnName));

        private Task PrepareLedgerAsync(DataTable table, CancellationToken token) =>
            MeasureLedgerColumnsAsync?.Invoke(LedgerColumns(table).ToArray(), token) ?? Task.CompletedTask;

        private DataRow CurrentStatementRow =>
            (dgv.CurrentItem as DataRowView ?? dgv.SelectedCells.FirstOrDefault().Item as DataRowView)?.Row;

        private async void OpenLedgerAccount(object sender, MouseButtonEventArgs args)
        {
            if (args.ChangedButton != MouseButton.Left || !(args.OriginalSource is DependencyObject source) ||
                !(ItemsControl.ContainerFromElement(dgv, source) is DataGridRow container) ||
                !(container.Item is DataRowView item) || !SelectLedgerAccount(item.Row)) return;

            args.Handled = true;
            await RefreshSingleStatementAsync();
        }

        private bool SelectLedgerAccount(DataRow row)
        {
            if (superTabControl1.SelectedIndex != 0 || !superTabControl1.IsEnabled || !btnRefresh2.IsEnabled ||
                !lbxAccounts.IsEnabled || row.Table != ledgerTable || GridSummaryRows.Contains(row)) return false;
            var nameColumn = row.Table.Columns["اسم الحساب"] ?? row.Table.Columns["الحساب"];
            if (nameColumn == null || string.IsNullOrWhiteSpace(Convert.ToString(row[nameColumn]))) return false;

            DataRow account;
            var directory = dtLbxAccounts.AsEnumerable();
            if (row.Table.Columns.Contains("AccountID"))
            {
                // A grouped income/expense row has a caption but no individual account.
                if (row.IsNull("AccountID")) return false;
                string id = Convert.ToString(row["AccountID"]);
                account = directory.FirstOrDefault(candidate => Convert.ToString(candidate["id"]) == id);
            }
            else
            {
                string name = Convert.ToString(row[nameColumn]).Trim();
                var matches = directory.Where(candidate => string.Equals(Convert.ToString(candidate["accountName"]).Trim(),
                    name, StringComparison.OrdinalIgnoreCase)).Take(2).ToArray();
                account = matches.Length == 1 ? matches[0] : null;
            }
            if (account == null) return false;

            // A user can change the tree or leave a search on the single-account tab after the report was run.
            string accountId = Convert.ToString(account["id"]);
            getLstAccounts();
            if (!selectedAccounts.Contains(accountId) && (!view.treeVew.IsEnabled || !accountTree.CheckLeaf(accountId))) return false;
            superTabControl1.SelectedIndex = 1;
            BindAccounts(dtAllSelectedAccounts);
            txtAccountName.Text = Convert.ToString(account["accountName"]);
            lbxAccounts.SelectedValue = account["id"];
            lbxAccounts.ScrollIntoView(lbxAccounts.SelectedItem);
            cmbCurrency2.SelectedIndex = 0;
            cmbShowType2.SelectedIndex = 0;
            cmbDoc.SelectedIndex = 0;
            dtp_2.Value = allAccountsThrough;
            dtp_2.ResetText();
            return true;
        }

        private static bool RowHasBalance(DataRow row) =>
            row != null && !GridSummaryRows.Contains(row) && row.Table.Columns.Contains("Conf") &&
            row.Table.Columns.Contains("الرصيد") && row["Conf"] != DBNull.Value && Convert.ToString(row["Conf"]) != "-1";

        private void BindLedger(DataTable table)
        {
            ledgerTable = table;
            lastSelectedRow = null;
            dgv.ItemsSource = null;
            dgv.Columns.Clear();
            foreach (DataColumn column in table == null ? Enumerable.Empty<DataColumn>() : LedgerColumns(table))
            {
                bool description = column.ColumnName == "البيان";
                var cell = new Style(typeof(TextBlock), (Style)Page.FindResource("CellText"));
                if (description)
                {
                    cell.Setters.Add(new Setter(TextBlock.TextAlignmentProperty, TextAlignment.Right));
                    cell.Setters.Add(new Setter(TextBlock.TextWrappingProperty, TextWrapping.Wrap));
                }
                dgv.Columns.Add(new DataGridTextColumn
                {
                    Header = column.ColumnName,
                    Binding = new Binding("[" + column.ColumnName + "]") { Mode = BindingMode.OneWay,
                        Converter = AmountDisplayConverter.ForDataColumn(column.ColumnName) },
                    Width = description ? new DataGridLength(1, DataGridLengthUnitType.Star) : DataGridLength.SizeToHeader,
                    MinWidth = description ? 135 : 76,
                    ElementStyle = cell
                });
            }
            dgv.ItemsSource = table?.DefaultView;
            dgv.HeadersVisibility = dgv.Columns.Count > 0 ? DataGridHeadersVisibility.Column : DataGridHeadersVisibility.None;
            if (table == null)
                btnPrintAll1.IsEnabled = btnPrintAll2.IsEnabled = btnPrintOne1.IsEnabled = btnPrintOne2.IsEnabled = false;
            dgvSelection();
        }

        private DataRow[] PrintRows(int type)
        {
            if (ledgerTable == null) return Array.Empty<DataRow>();
            if (type == 0) return ledgerTable.Rows.Cast<DataRow>().ToArray();
            var selected = new HashSet<DataRow>(dgv.SelectedCells.Select(cell => (cell.Item as DataRowView)?.Row));
            selected.Remove(null);
            if (selected.Count <= 1) return selected.ToArray();
            return ledgerTable.Rows.Cast<DataRow>().Where(selected.Contains).ToArray();
        }

        private void UpdateCurrentRowTone()
        {
            if (dgv.ItemContainerGenerator.ContainerFromItem(dgv.CurrentItem) is DataGridRow container)
                ApplyRowTone(container);
            dgvSelection();
        }

        private static void ApplyRowTone(DataGridRow container)
        {
            container.ClearValue(Control.BackgroundProperty);
            container.ClearValue(Control.FontWeightProperty);
            var row = (container.Item as DataRowView)?.Row;
            if (row == null) return;
            if (GridSummaryRows.Contains(row))
            {
                bool balance = row.ItemArray.Any(value => Convert.ToString(value) == "الرصيد" ||
                    Convert.ToString(value).StartsWith("الرصيد ", StringComparison.Ordinal));
                container.Background = balance ? SystemColors.MenuBarBrush : Brushes.Lavender;
                container.FontWeight = FontWeights.SemiBold;
            }
            else if (row.Table.Columns.Contains("Conf"))
            {
                string status = Convert.ToString(row["Conf"]);
                if (status == "1") container.Background = Brushes.MistyRose;
                else if (status == "2") container.Background = Brushes.LightGreen;
            }
        }
    }
}
