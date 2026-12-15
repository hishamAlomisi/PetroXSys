using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using dataAcess.classes;
using dataAcess.Presentation;
using dataAcess.Reports;
using Station_System.PL;
using Forms = System.Windows.Forms;

namespace dataAcess.forms
{
    public sealed class frmBranchJournal : BaseForm, IRecordPageHost, IHostedFormPermissionOwner
    {
        internal readonly CustomerVoucherView view;
        private readonly TextBlock feedback;
        private readonly HashSet<string> restricted = new HashSet<string>(StringComparer.Ordinal);
        private DataTable records = new DataTable();
        private bool ready, canViewOtherUsers;
        private bool reading;
        public RecordPage Page => view.Page;
        private DataRow Current => (Page.Records.SelectedItem as DataRowView)?.Row;
        private bool UserOnly => !canViewOtherUsers || view.UserOnly.IsChecked == true;
        private bool ByDate => view.Filter.Mode.SelectedIndex != 1;

        public frmBranchJournal() : this(true) { }
        internal frmBranchJournal(bool initializeData)
        {
            Name = GetType().Name;
            Text = BranchJournalStore.Document;
            view = new CustomerVoucherView(true, false, false, true);
            feedback = new TextBlock { Foreground = System.Windows.Media.Brushes.Maroon, TextWrapping = TextWrapping.Wrap,
                FlowDirection = FlowDirection.RightToLeft, Visibility = Visibility.Collapsed, Margin = new Thickness(0, 5, 0, 0) };
            var fields = (Grid)Page.Fields;
            fields.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            Grid.SetRow(feedback, fields.RowDefinitions.Count - 1);
            Grid.SetColumnSpan(feedback, 3);
            fields.Children.Add(feedback);
            AddColumns();
            Controls.Add(RecordTemplates.Host(view, "branchJournalScreen"));
            view.Add.Click += (sender, args) => Save(false);
            view.Edit.Click += (sender, args) => Save(true);
            view.Remove.Click += (sender, args) => Delete();
            view.Refresh.Click += (sender, args) => LoadData();
            view.Exit.Click += (sender, args) => Close();
            view.Search.Click += (sender, args) => Search();
            view.Print.Click += (sender, args) => Print();
            view.DebitBranch.SelectionChanged += (sender, args) => LoadAccounts();
            view.CreditBranch.SelectionChanged += (sender, args) => LoadAccounts();
            Page.Records.SelectionChanged += (sender, args) => SelectRecord();
            view.Filter.Mode.SelectionChanged += (sender, args) => RefreshRecords();
            view.Filter.Date.ValueChanged += (sender, args) => RefreshRecords();
            view.UserOnly.Checked += (sender, args) => RefreshRecords();
            view.UserOnly.Unchecked += (sender, args) => RefreshRecords();
            AccountDirectoryUpdates.Watch(this, LoadAccounts);
            ApplyAvailability();
            if (initializeData) Load += (sender, args) => LoadData();
        }

        public override bool ReuseManagedTab => true;
        public override void PrepareManagedOpen(bool reopening) { if (reopening) LoadData(); }
        public override Task RefreshManagedOpenAsync(bool reopening, CancellationToken token) =>
            reopening ? FocusManagedEditorAsync(view.Amount, token) : Task.CompletedTask;
        public override void ReleaseManagedData()
        {
            ready = false;
            Page.Records.ItemsSource = null;
            records.Dispose();
            records = new DataTable();
            ApplyAvailability();
        }

        private void AddColumns()
        {
            foreach (string header in new[] { "الرقم", "المبلغ", "العملة", "الفرع المدين", "الحساب المدين", "الفرع الدائن", "الحساب الدائن",
                "التاريخ", "ملاحظات", "المستخدم", "الطبعات", "وقت الإدخال" })
            {
                bool numeric = header == "المبلغ";
                var binding = new Binding("[" + header + "]") { Mode = BindingMode.OneWay };
                if (numeric) binding.Converter = MoneyText.Instance;
                if (header == "التاريخ") { binding.StringFormat = "dd/MM/yyyy"; binding.ConverterCulture = CultureInfo.InvariantCulture; }
                Page.Columns.Add(new DataGridTextColumn { Header = header, Binding = binding,
                    Width = new DataGridLength(header == "الحساب المدين" || header == "الحساب الدائن" || header == "ملاحظات" ? 1.65 : 1, DataGridLengthUnitType.Star),
                    MinWidth = numeric || header == "التاريخ" ? 85 : 62, ElementStyle = (Style)Page.FindResource(numeric || header == "الرقم" || header == "التاريخ" ? "CellNumber" : "CellText") });
            }
        }

        private void ShowFeedback(string message)
        {
            feedback.Text = message ?? "";
            feedback.Visibility = feedback.Text.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
        }

        private static void Bind(ComboBox combo, DataTable data, string text, string id, bool selectFirst = true)
        {
            combo.DisplayMemberPath = data.Columns[text]?.ColumnName ?? text;
            combo.SelectedValuePath = data.Columns[id]?.ColumnName ?? id;
            combo.ItemsSource = data.DefaultView;
            combo.SelectedIndex = selectFirst && data.Rows.Count > 0 ? 0 : -1;
        }

        internal static List<DailySalesPaymentAccount> Accounts(DataTable table) => table.Rows.Cast<DataRow>().Select(row =>
            new DailySalesPaymentAccount(Convert.ToInt64(row["ID"]), Convert.ToString(row["AccountNumber"]),
                Convert.ToString(row["AccountName"]), Convert.ToString(row["FatherNumber"]))).ToList();

        private void LoadData()
        {
            ready = false;
            reading = true;
            try
            {
                if (clsSettings.BranchID <= 1) throw new InvalidOperationException("ادخل من الفرع التشغيلي الذي سيصدر " + BranchJournalStore.Document + ".");
                canViewOtherUsers = initialClass.CanViewOtherUsers();
                view.UserOnly.IsChecked = !canViewOtherUsers;
                var branches = BranchJournalStore.Branches();
                Bind(view.DebitBranch, branches, "Caption", "ID", false);
                Bind(view.CreditBranch, branches.Copy(), "Caption", "ID", false);
                view.FirstAccount.SetAccounts(new List<DailySalesPaymentAccount>());
                view.SecondAccount.SetAccounts(new List<DailySalesPaymentAccount>());
                Bind(view.Currency, ReferenceData.Read(ReferenceKind.Currencies, "SELECT ID,CurrencyName,ExchangePrice FROM dbo.tblCurrencies ORDER BY ID"), "CurrencyName", "ID");
                if (view.Filter.Mode.ItemsSource == null)
                {
                    var modes = new DataTable();
                    modes.Columns.Add("ID", typeof(int)); modes.Columns.Add("Caption");
                    modes.Rows.Add(0, "عرض حسب تاريخ"); modes.Rows.Add(1, "كافة السندات");
                    Bind(view.Filter.Mode, modes, "Caption", "ID");
                }
                view.Branch.ItemsSource = new[] { clsSettings.BranchName };
                view.Branch.SelectedIndex = 0;
                ready = true;
                ShowFeedback("");
            }
            catch (Exception error) { ShowFeedback(error.Message); }
            finally { reading = false; ApplyAvailability(); }
            RefreshRecords();
        }

        private void LoadAccounts()
        {
            if (reading) return;
            try
            {
                LoadAccount(view.DebitBranch, view.FirstAccount, true);
                LoadAccount(view.CreditBranch, view.SecondAccount, false);
                ApplyAvailability();
            }
            catch (Exception error)
            {
                view.FirstAccount.SetAccounts(new List<DailySalesPaymentAccount>());
                view.SecondAccount.SetAccounts(new List<DailySalesPaymentAccount>());
                ShowFeedback(error.Message);
            }
        }

        private static void LoadAccount(ComboBox branch, AccountEntry account, bool debit)
        {
            object selected = account.SelectedAccount?.Id;
            account.SetAccounts(Accounts(BranchJournalStore.Accounts(branch.SelectedValue is long id ? id : 0, debit)));
            if (selected != null) account.SelectId(selected);
        }

        private void RefreshRecords()
        {
            if (!ready || reading) return;
            ApplyAvailability();
            try { BindRecords(BranchJournalStore.Load(ByDate ? (DateTime?)view.Filter.Date.Value : null, UserOnly)); }
            catch (Exception error) { ShowFeedback(error.Message); }
        }

        internal void BindRecords(DataTable table)
        {
            var previous = records;
            records = table;
            Page.Records.ItemsSource = records.DefaultView;
            Page.Records.SelectedItem = null;
            SelectRecord();
            if (!ReferenceEquals(previous, table)) previous.Dispose();
        }

        private void SelectRecord()
        {
            if (reading) return;
            var row = Current;
            reading = true;
            try
            {
                view.Number.SetNumber(row == null ? (decimal?)null : Convert.ToDecimal(row["الرقم"]));
                view.Amount.SetNumber(row == null ? (decimal?)null : Convert.ToDecimal(row["المبلغ"]));
                view.Notes.Text = row == null ? "" : Convert.ToString(row["ملاحظات"]);
                view.DebitBranch.SelectedValue = row?["DebitBranchID"];
                view.CreditBranch.SelectedValue = row?["CreditBranchID"];
                if (row != null)
                {
                    LoadAccount(view.DebitBranch, view.FirstAccount, true);
                    LoadAccount(view.CreditBranch, view.SecondAccount, false);
                    view.FirstAccount.SelectId(row["DebitAccountID"]);
                    view.SecondAccount.SelectId(row["CreditAccountID"]);
                    view.Currency.SelectedValue = row["PayCurrencyID"];
                    view.EntryDate.Value = BusinessDate.Read(row["التاريخ"]);
                }
                else
                {
                    view.FirstAccount.SetAccounts(new List<DailySalesPaymentAccount>());
                    view.SecondAccount.SetAccounts(new List<DailySalesPaymentAccount>());
                    view.EntryDate.Value = ByDate ? view.Filter.Date.Value : DateTime.Today;
                }
                view.EntryDate.ResetText();
            }
            catch (Exception error) { ShowFeedback(error.Message); }
            finally { reading = false; ApplyAvailability(); }
        }

        private void ApplyAvailability()
        {
            bool selected = Current != null;
            view.Add.IsEnabled = ready && !restricted.Contains("btnAdd");
            view.Edit.IsEnabled = ready && selected && !restricted.Contains("btnEdit");
            view.Remove.IsEnabled = ready && selected && !restricted.Contains("btnDelete");
            view.Print.IsEnabled = ready && selected && !restricted.Contains("buttonX1");
            view.Search.IsEnabled = ready && !restricted.Contains("btnSearch");
            view.Refresh.IsEnabled = !restricted.Contains("btnRefersh");
            view.Exit.IsEnabled = !restricted.Contains("btnClose");
            view.Amount.IsEnabled = !restricted.Contains("txtAmount");
            view.Currency.IsEnabled = !restricted.Contains("cmbCurrencies");
            view.DebitBranch.IsEnabled = !restricted.Contains("cmbDebitBranch");
            view.CreditBranch.IsEnabled = !restricted.Contains("cmbCreditBranch");
            view.FirstAccount.IsEnabled = view.DebitBranch.SelectedValue is long && !restricted.Contains("cmbFromAccount");
            view.SecondAccount.IsEnabled = view.CreditBranch.SelectedValue is long && !restricted.Contains("cmbToAccount");
            view.Notes.IsEnabled = !restricted.Contains("txtNote");
            view.EntryDate.IsEnabled = !restricted.Contains("dtpDate");
            view.Filter.Mode.IsEnabled = !restricted.Contains("cmbShowType");
            view.Filter.Date.IsEnabled = ByDate && !restricted.Contains("dtpShow");
            view.UserOnly.IsEnabled = canViewOtherUsers && !restricted.Contains("chkUser");
        }

        void IHostedFormPermissions.ApplyRestrictedControls(ICollection<string> names)
        {
            restricted.Clear(); restricted.UnionWith(names); ApplyAvailability();
        }

        private void Save(bool editing)
        {
            if (!(editing ? view.Edit : view.Add).IsEnabled) return;
            if (!view.EntryDate.TryCommit() || !view.Amount.TryNumber(out decimal amount) || amount <= 0 ||
                !(view.Currency.SelectedValue is long currency) || !(view.DebitBranch.SelectedValue is long debitBranch) ||
                !(view.CreditBranch.SelectedValue is long creditBranch) ||
                view.FirstAccount.SelectedAccount == null || view.SecondAccount.SelectedAccount == null)
            { ShowFeedback("أدخل مبلغاً موجباً واختر العملة وفرع وحساب كل من المدين والدائن من النتائج."); return; }
            if (editing && !msg.questionMsg("هل ترغب في تعديل بيانات السجل المحدد؟")) return;
            DateTime expectedDate = editing ? BusinessDate.Read(Current["التاريخ"]).Date : DateTime.Today;
            if (view.EntryDate.Value.Date != expectedDate && !msg.questionWarningMsg("تاريخ السند مختلف. هل ترغب بالمتابعة؟")) return;
            if (!editing && Current != null && !msg.questionWarningMsg("قد يكون هذا السند مضافاً مسبقاً. هل ترغب بالإضافة؟")) return;
            try
            {
                long savedID = BranchJournalStore.Save(editing ? Current : null, new BranchJournalValues { Amount = amount, Currency = currency,
                    DebitBranch = debitBranch, DebitAccount = view.FirstAccount.SelectedAccount.Id,
                    CreditBranch = creditBranch, CreditAccount = view.SecondAccount.SelectedAccount.Id,
                    Date = view.EntryDate.Value, Notes = view.Notes.Text });
                using (var saved = BranchJournalStore.LoadSaved(savedID, UserOnly))
                    SavedVoucherRecords.ShowSaved(records, saved, BindRecords, Page.Records);
                ShowFeedback("تم حفظ السند والقيد البعيد بنجاح.");
            }
            catch (Exception error) { ShowFeedback(error.Message); }
        }

        private void Delete()
        {
            if (!view.Remove.IsEnabled || !msg.questionMsg("هل ترغب في حذف السند وقيديه وجميع تفاصيلهما؟")) return;
            try
            {
                var row = Current;
                BranchJournalStore.Save(row, null);
                records.Rows.Remove(row);
                BindRecords(records);
                ShowFeedback("تم حذف السند وقيديه وجميع تفاصيلهما.");
            }
            catch (Exception error) { ShowFeedback(error.Message); }
        }

        private void Search()
        {
            if (!view.Search.IsEnabled) return;
            using var search = new frmSearch(BranchJournalStore.SearchQuery(UserOnly), Page.Columns.Select(column => Convert.ToString(column.Header)), BindRecords);
            search.ShowDialog(this);
        }

        private void Print()
        {
            if (!view.Print.IsEnabled) return;
            try { VoucherNoticePrint.Preview(VoucherNoticePrint.Journal(Convert.ToString(Current["الرقم"]), Current["التاريخ"],
                Convert.ToDecimal(Current["المبلغ"]), Convert.ToString(Current["العملة"]),
                Convert.ToString(Current["الحساب المدين"]) + " / " + Convert.ToString(Current["الفرع المدين"]), Convert.ToString(Current["DebitAccountNumber"]),
                Convert.ToString(Current["الحساب الدائن"]) + " / " + Convert.ToString(Current["الفرع الدائن"]), Convert.ToString(Current["CreditAccountNumber"]),
                Convert.ToString(Current["ملاحظات"]), Convert.ToString(Current["المستخدم"]))).Show(); }
            catch (Exception error) { ShowFeedback(error.Message); }
        }

        public override bool OpenStatementDocument(StatementDocument document)
        {
            if (!ready || document.EntryId <= 0 || document.Type != BranchJournalStore.Document) return false;
            try
            {
                BindRecords(BranchJournalStore.Load(null, UserOnly, document.EntryId));
                if (records.Rows.Count == 0) return false;
                Page.Records.SelectedItem = records.DefaultView[0];
                Page.Records.ScrollIntoView(Page.Records.SelectedItem);
                return true;
            }
            catch (Exception error) { ShowFeedback(error.Message); return false; }
        }

        private sealed class MoneyText : IValueConverter
        {
            internal static readonly MoneyText Instance = new MoneyText();
            public object Convert(object value, Type type, object parameter, CultureInfo culture) => value == DBNull.Value || value == null ? "" : DisplayNumbers.Format(System.Convert.ToDecimal(value));
            public object ConvertBack(object value, Type type, object parameter, CultureInfo culture) => Binding.DoNothing;
        }
    }
}
