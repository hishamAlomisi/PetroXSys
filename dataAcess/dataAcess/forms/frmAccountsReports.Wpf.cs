using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.IO;
using System.Security;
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
        private AccountStatementView view;
        private Grid statementScreen;
        private Grid detachedTreeHost;
        private readonly string layoutSettingsPath;
        public RecordPage Page { get; private set; }

        private DataGrid dgv => Page.Records;
        private TabControl superTabControl1 => view.superTabControl1;
        private ComboBox cmbBranch1 => view.Branch;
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
        private DataRow lastSelectedRow;
        private int branchRequest;
        private bool singleBalanceManuallyDisabled;
        private readonly HashSet<string> restrictedControls = new HashSet<string>(StringComparer.Ordinal);
        private bool Allowed(Control control) => !restrictedControls.Contains(control.Name);

        public frmAccountsReports() : this(true) { }

        internal frmAccountsReports(bool loadLookups) : this(loadLookups, loadLookups ? AccountStatementLayoutSettings.DefaultPath : null) { }

        internal frmAccountsReports(bool loadLookups, string settingsPath)
        {
            layoutSettingsPath = settingsPath;
            using var timing = FormOpeningTiming.Measure("Account statement form");
            InitializeComponent();
            bool includeTree = AccountStatementLayoutSettings.Load(layoutSettingsPath);
            view.SetIncludeAccountTree(includeTree);
            PositionAccountTree(includeTree);
            view.IncludeAccountTreeChanged += (sender, args) =>
            {
                PositionAccountTree(view.IncludeAccountTree);
                try { AccountStatementLayoutSettings.Save(layoutSettingsPath, view.IncludeAccountTree); }
                catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is SecurityException)
                {
                    System.Windows.Forms.MessageBox.Show(this, "تعذر حفظ خيار تضمين شجرة الحسابات.\n" + error.Message,
                        Text, System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                }
            };
            initalData();
            if (loadLookups)
            {
                Load += (sender, args) => applayPermissions.getFormPermission(this);
                Shown += async (sender, args) => await LoadBranchAsync(loadDocumentTypes: true);
                cmbBranch1.SelectionChanged += cmbBranch1_SelectedIndexChanged;
            }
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
                view.btnClose, view.buttonX6, cmbBranch1, cmbRptType1, cmbShowType1, cmbShowType2, cmbAccountType,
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

        private async Task LoadBranchAsync(bool loadDocumentTypes = false)
        {
            int request = ++branchRequest;
            string branch = Convert.ToString(cmbBranch1.SelectedValue);
            var dispatcher = view.Dispatcher;
            btnRefersh.IsEnabled = btnRefresh2.IsEnabled = false;
            try
            {
                var lookups = await Task.Run(() =>
                {
                    var tree = StatementAccountNode.Build(ReferenceData.TreeAccounts(branch));
                    var accounts = ReferenceData.TreeAccounts(branch, filterAccount: true);
                    return (Tree: tree, Accounts: ReferenceData.Filter(accounts, "accountType='فرعي'"));
                }).ConfigureAwait(false);
                await dispatcher.InvokeAsync(() =>
                {
                    if (IsDisposed || Disposing || request != branchRequest) return;
                    PublishBranch(lookups.Tree, lookups.Accounts);
                });
                if (!loadDocumentTypes) return;
                var documents = await Task.Run(() => Requests.getData(
                    "SELECT DISTINCT e.DocType FROM dbo.tblFundsInventory f INNER JOIN dbo.tblEntries e ON e.ID = f.EntryID " +
                    "WHERE e.DocType IS NOT NULL ORDER BY e.DocType")).ConfigureAwait(false);
                await dispatcher.InvokeAsync(() =>
                {
                    if (IsDisposed || Disposing || !documents.Columns.Contains("DocType")) return;
                    object selected = cmbDoc.SelectedValue;
                    BindDocumentTypes(documents);
                    if (selected != null) cmbDoc.SelectedValue = selected;
                });
            }
            catch (Exception exception)
            {
                await dispatcher.InvokeAsync(() =>
                {
                    if (!IsDisposed && !Disposing && request == branchRequest) msg.errorMsg(exception.Message);
                });
            }
        }

        private void PublishBranch(StatementAccountNode tree, DataTable accounts)
        {
            accountTree = tree;
            view.treeVew.ItemsSource = new[] { accountTree };
            dtLbxAccounts = accounts;
            selectedAccounts = null;
            getLstAccounts();
            btnRefersh.IsEnabled = btnRefresh2.IsEnabled = true;
        }

        private static readonly HashSet<string> ledgerMetadata = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            { "Conf", "EntryID", "Currency", "currencyID" };

        private DataRow CurrentStatementRow =>
            (dgv.CurrentItem as DataRowView ?? dgv.SelectedCells.FirstOrDefault().Item as DataRowView)?.Row;

        private static bool RowHasBalance(DataRow row) =>
            row != null && !GridSummaryRows.Contains(row) && row.Table.Columns.Contains("Conf") &&
            row.Table.Columns.Contains("الرصيد") && row["Conf"] != DBNull.Value && Convert.ToString(row["Conf"]) != "-1";

        private void BindLedger(DataTable table)
        {
            ledgerTable = table;
            lastSelectedRow = null;
            dgv.ItemsSource = null;
            dgv.Columns.Clear();
            foreach (DataColumn column in table?.Columns.Cast<DataColumn>() ?? Enumerable.Empty<DataColumn>())
            {
                if (ledgerMetadata.Contains(column.ColumnName)) continue;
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
                    Binding = new Binding("[" + column.ColumnName + "]") { Mode = BindingMode.OneWay },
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
                if (status == "1") container.Background = Brushes.Red;
                else if (status == "2") container.Background = Brushes.LightGreen;
            }
        }
    }
}
