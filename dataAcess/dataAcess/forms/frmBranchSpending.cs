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
    public abstract class BranchVoucherForm : BaseForm, IRecordPageHost, IHostedFormPermissionOwner
    {
        protected readonly CustomerVoucherView view;
        private readonly BranchVoucherStore store;
        private readonly bool receiving;
        private readonly TextBlock feedback;
        private readonly HashSet<string> restricted = new HashSet<string>(StringComparer.Ordinal);
        private DataTable records = new DataTable();
        private bool ready, canViewOtherUsers;
        protected bool reading;
        public RecordPage Page => view.Page;
        private DataRow Current => (Page.Records.SelectedItem as DataRowView)?.Row;
        private bool UserOnly => !canViewOtherUsers || view.UserOnly.IsChecked == true;
        private bool ByDate => view.Filter.Mode.SelectedIndex != 1;

        protected BranchVoucherForm(bool initializeData, bool receiving)
        {
            this.receiving = receiving;
            store = receiving ? BranchVoucherStore.Receiving : BranchVoucherStore.Spending;
            Name = GetType().Name;
            Text = store.Document;
            view = new CustomerVoucherView(false, true, receiving);
            feedback = new TextBlock { Foreground = System.Windows.Media.Brushes.Maroon, TextWrapping = TextWrapping.Wrap,
                FlowDirection = FlowDirection.RightToLeft, Visibility = Visibility.Collapsed, Margin = new Thickness(0, 5, 0, 0) };
            var fields = (Grid)Page.Fields;
            fields.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            Grid.SetRow(feedback, fields.RowDefinitions.Count - 1);
            Grid.SetColumnSpan(feedback, 3);
            fields.Children.Add(feedback);
            AddColumns();
            Controls.Add(RecordTemplates.Host(view, receiving ? "branchReceivingScreen" : "branchSpendingScreen"));
            view.Add.Click += (sender, args) => Save(false);
            view.Edit.Click += (sender, args) => Save(true);
            view.Remove.Click += (sender, args) => Delete();
            view.Refresh.Click += (sender, args) => LoadData();
            view.Exit.Click += (sender, args) => Close();
            view.Search.Click += (sender, args) => Search();
            view.Print.Click += (sender, args) => Print();
            view.AccountBranch.SelectionChanged += (sender, args) => LoadAccounts();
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
            foreach (string header in new[] { "الرقم", "الدفع", "مبلغ الدفع", "عملة الدفع", "مبلغ الحساب", "عملة الحساب", "الفرع",
                "اسم الحساب", "التاريخ", "ملاحظات", "مناولة", "الصندوق", "المستخدم", "الطبعات", "وقت الإدخال" })
            {
                bool numeric = header == "مبلغ الدفع" || header == "مبلغ الحساب";
                var binding = new Binding("[" + header + "]") { Mode = BindingMode.OneWay };
                if (numeric) binding.Converter = MoneyText.Instance;
                if (header == "التاريخ") { binding.StringFormat = "dd/MM/yyyy"; binding.ConverterCulture = CultureInfo.InvariantCulture; }
                Page.Columns.Add(new DataGridTextColumn { Header = header, Binding = binding,
                    Width = new DataGridLength(header == "اسم الحساب" || header == "ملاحظات" ? 1.65 : 1, DataGridLengthUnitType.Star),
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
                if (clsSettings.BranchID <= 1) throw new InvalidOperationException("ادخل من الفرع التشغيلي الذي سيصدر " + store.Document + ".");
                canViewOtherUsers = initialClass.CanViewOtherUsers();
                view.UserOnly.IsChecked = !canViewOtherUsers;
                Bind(view.AccountBranch, store.Branches(), "Caption", "ID", false);
                view.SecondAccount.SetAccounts(new List<DailySalesPaymentAccount>());
                view.FirstAccount.SetAccounts(Accounts(ReferenceData.Funds(store.FundPermission)));
                if (clsSettings.DefaultFundID.HasValue) view.FirstAccount.SelectId(clsSettings.DefaultFundID.Value);
                else view.FirstAccount.SelectName(clsSettings.FoundName);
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
                object selected = view.SecondAccount.SelectedAccount?.Id;
                long target = view.AccountBranch.SelectedValue is long id ? id : 0;
                view.SecondAccount.SetAccounts(Accounts(store.Accounts(target)));
                if (selected != null) view.SecondAccount.SelectId(selected);
                ApplyAvailability();
            }
            catch (Exception error) { view.SecondAccount.SetAccounts(new List<DailySalesPaymentAccount>()); ShowFeedback(error.Message); }
        }

        private void RefreshRecords()
        {
            if (!ready || reading) return;
            ApplyAvailability();
            try { BindRecords(store.Load(ByDate ? (DateTime?)view.Filter.Date.Value : null, UserOnly)); }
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
                view.Amount.SetNumber(row == null ? (decimal?)null : Convert.ToDecimal(row["مبلغ الدفع"]));
                view.Notes.Text = row == null ? "" : Convert.ToString(row["ملاحظات"]);
                view.Handler.Text = row == null ? "" : Convert.ToString(row["مناولة"]);
                view.AccountBranch.SelectedValue = row?["AccountBranchID"];
                if (row != null)
                {
                    view.SecondAccount.SetAccounts(Accounts(store.Accounts(Convert.ToInt64(row["AccountBranchID"]))));
                    view.SecondAccount.SelectId(row[receiving ? "ToAccountID" : "FromAccountID"]);
                    view.FirstAccount.SelectId(row[receiving ? "FromAccountID" : "ToAccountID"]);
                    view.Currency.SelectedValue = row["PayCurrencyID"];
                    view.EntryDate.Value = BusinessDate.Read(row["التاريخ"]);
                }
                else
                {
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
            view.FirstAccount.IsEnabled = !restricted.Contains("cmbFund");
            view.AccountBranch.IsEnabled = !restricted.Contains("cmbAccountBranch");
            view.SecondAccount.IsEnabled = view.AccountBranch.SelectedValue is long && !restricted.Contains("cmbAccount");
            view.Notes.IsEnabled = !restricted.Contains("txtNote");
            view.Handler.IsEnabled = !restricted.Contains("txtMnawlat");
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
                !(view.Currency.SelectedValue is long currency) || !(view.AccountBranch.SelectedValue is long target) ||
                view.FirstAccount.SelectedAccount == null || view.SecondAccount.SelectedAccount == null)
            { ShowFeedback("أدخل مبلغاً موجباً واختر العملة والصندوق وفرع الحساب والحساب من النتائج."); return; }
            if (editing && !msg.questionMsg("هل ترغب في تعديل بيانات السجل المحدد؟")) return;
            DateTime expectedDate = editing ? BusinessDate.Read(Current["التاريخ"]).Date : DateTime.Today;
            if (view.EntryDate.Value.Date != expectedDate && !msg.questionWarningMsg("تاريخ السند مختلف. هل ترغب بالمتابعة؟")) return;
            if (!editing && Current != null && !msg.questionWarningMsg("قد يكون هذا السند مضافاً مسبقاً. هل ترغب بالإضافة؟")) return;
            try
            {
                long savedID = store.Save(editing ? Current : null, new BranchSpendingValues { Amount = amount, Currency = currency,
                    Fund = view.FirstAccount.SelectedAccount.Id, Account = view.SecondAccount.SelectedAccount.Id, AccountBranch = target,
                    Date = view.EntryDate.Value, Notes = view.Notes.Text, Handler = view.Handler.Text });
                using (var saved = store.LoadSaved(savedID, UserOnly))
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
                store.Save(row, null);
                records.Rows.Remove(row);
                BindRecords(records);
                ShowFeedback("تم حذف السند وقيديه وجميع تفاصيلهما.");
            }
            catch (Exception error) { ShowFeedback(error.Message); }
        }

        private void Search()
        {
            if (!view.Search.IsEnabled) return;
            using var search = new frmSearch(store.SearchQuery(UserOnly), Page.Columns.Select(column => Convert.ToString(column.Header)), BindRecords);
            search.ShowDialog(this);
        }

        private void Print()
        {
            if (!view.Print.IsEnabled) return;
            try { VoucherNoticePrint.Preview(new[] { VoucherNoticePrint.BranchVoucher(Current, receiving) }).Show(); }
            catch (Exception error) { ShowFeedback(error.Message); }
        }

        public override bool OpenStatementDocument(StatementDocument document)
        {
            if (!ready || document.EntryId <= 0 || document.Type != store.Document) return false;
            try
            {
                BindRecords(store.Load(null, UserOnly, document.EntryId));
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
    public sealed class frmBranchSpending : BranchVoucherForm
    {
        public frmBranchSpending() : this(true) { }
        internal frmBranchSpending(bool initializeData) : base(initializeData, false) { }
    }
}
