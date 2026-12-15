using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Reporting.WinForms;
using dataAcess.Presentation;
using dataAcess.Reports;
using dataAcess.classes;
using dataAcess.models;
using Station_System.PL;
using Forms=System.Windows.Forms;
using W=System.Windows.Controls;

namespace dataAcess.forms
{
    public class frmRecivingFound : BaseForm,IHostedFormPermissions,IRecordPageHost
    {
        public override bool OpenStatementDocument(StatementDocument document)
        {
            using var branchScope = dataAcess.Presentation.BranchRecordScreen.Use(this, includeBranchColumns: true);
            if (!ready || document.EntryId <= 0) return false;
            ready = false;
            try
            {
                if (document.Date.HasValue) view.Filter.Date.Value = document.Date.Value;
                else view.Filter.Mode.SelectedIndex = 1;
            }
            finally { ready = true; }
            try { ShowRecords(ReceiptStore.Load(null, UserOnly, document.EntryId)); }
            catch (Exception ex) { view.Feedback.Text=ex.Message; return false; }
            int index = StatementDocuments.Find(dtViews, "EntryID", document.EntryId);
            if (index < 0) return false;
            view.Page.Records.SelectedItem = dtViews.DefaultView[index];
            view.Page.Records.ScrollIntoView(view.Page.Records.SelectedItem);
            SelectRecord();
            return true;
        }
        private ReceiptView view;
        private DataTable dtViews=new DataTable();
        private DailySalesPaymentAccount defaultFund;
        private List<DailySalesPaymentAccount> fundChoices;
        private (DataTable Accounts, DataTable Funds, DataTable Currencies, long Revision) catalogs;
        private bool ready, canViewOtherUsers;
        private readonly HashSet<string> restricted=new HashSet<string>(StringComparer.Ordinal);
        private DataRow CurrentRow => (view.Page.Records.SelectedItem as DataRowView)?.Row;
        public RecordPage Page => view?.Page;

        public frmRecivingFound()
        {
            using var timing = FormOpeningTiming.Measure("Receipt InitializeComponent");
            InitializeComponent();
        }

        public override bool ReuseManagedTab => true;

        public override void PrepareManagedOpen(bool reopening)
        {
            if (!reopening) return;
            using var timing = FormOpeningTiming.Measure("Receipt reopen data");
            view.Filter.Mode.SelectedIndex = view.Filter.Mode.Items.Count > 0 ? 0 : -1;
            view.Filter.Date.Value = DateTime.Today;
            view.Filter.Date.ResetText();
            view.UserOnly.IsChecked = false;
            LoadLookups(onlyIfChanged: true);
            if (ready) SelectRecord();
        }

        public override Task RefreshManagedOpenAsync(bool reopening, CancellationToken cancellationToken) =>
            reopening ? FocusManagedEditorAsync(view.Amount, cancellationToken) : Task.CompletedTask;

        public override void ReleaseManagedData()
        {
            ready = false;
            var previous = dtViews;
            dtViews = new DataTable();
            view.Page.Records.ItemsSource = null;
            SelectRecord();
            previous.Dispose();
        }

        private void InitializeComponent()
        {
            Name="frmRecivingFound";
            Text="سند قبض عملاء";
            AutoScaleMode=Forms.AutoScaleMode.None;
            FormBorderStyle=Forms.FormBorderStyle.None;
            ClientSize=new System.Drawing.Size(1077,530);
            view=new ReceiptView();
            Controls.Add(RecordTemplates.Host(view,"receiptScreen"));
            BranchRecordScreen.Configure(this, FilterChanged, view.Page.Records);
            AccountDirectoryUpdates.Watch(this, RefreshAccountChoices);

            view.Add.Click+=(s,e)=>Save(false);
            view.Edit.Click+=(s,e)=>Save(true);
            view.Remove.Click+=(s,e)=>Delete();
            view.Print.Click+=(s,e)=> { if(CurrentRow!=null) prints(dtViews.Rows.IndexOf(CurrentRow)); };
            view.Refresh.Click+=(s,e)=>LoadData();
            view.Search.Click+=(s,e)=>SearchRecords();
            view.Exit.Click+=(s,e)=>Close();
            view.Page.Records.SelectionChanged+=(s,e)=>SelectRecord();
            view.Filter.Mode.SelectionChanged+=(s,e)=>FilterChanged();
            view.Filter.Date.ValueChanged+=(s,e)=>FilterChanged();
            view.UserOnly.Checked+=(s,e)=>FilterChanged();
            view.UserOnly.Unchecked+=(s,e)=>FilterChanged();
            Load+=(s,e)=> { applayPermissions.getFormPermission(this); LoadLookups(); if(ready) SelectRecord(); };
            Shown+=(s,e)=>view.Amount.Focus();
        }

        private static List<DailySalesPaymentAccount> Accounts(DataTable table,string filter)
        {
            return table.Select(filter).Select(r=>new DailySalesPaymentAccount(Convert.ToInt64(r["id"]),
                Convert.ToString(r["accountNumber"]),Convert.ToString(r["accountName"]),Convert.ToString(r["fatherNumber"]))).ToList();
        }

        private void LoadData()
        {
            LoadLookups();
            FilterChanged();
        }

        private void RefreshAccountChoices()
        {
            var current = ReferenceData.VoucherCatalogs;
            view.Account.RefreshAccounts(Accounts(AccountVisibility.Filter(current.Accounts,"id",AccountVisibility.Credit),""));
            fundChoices = Accounts(AccountVisibility.Filter(current.Funds,"id",AccountVisibility.Debit),"");
            view.Fund.RefreshAccounts(fundChoices);
            defaultFund = fundChoices.FirstOrDefault(IsDefaultFund);
            catalogs = current;
        }

        private static bool IsDefaultFund(DailySalesPaymentAccount fund) => clsSettings.DefaultFundID is long id
            ? fund.Id == id : fund.Name == clsSettings.FoundName;

        private void LoadLookups(bool onlyIfChanged = false)
        {
            using var timing = FormOpeningTiming.Measure("Receipt LoadData");
            using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
            bool previousUserFilter=ready && view.UserOnly.IsChecked==true;
            ready=false;
            try
            {
                canViewOtherUsers=initialClass.CanViewOtherUsers();
                view.UserOnly.IsChecked=!canViewOtherUsers || previousUserFilter;
                var current = ReferenceData.VoucherCatalogs;
                if (!onlyIfChanged || !catalogs.Equals(current))
                {
                    view.Account.SetAccounts(Accounts(AccountVisibility.Filter(current.Accounts,"id",AccountVisibility.Credit),""));
                    fundChoices=Accounts(AccountVisibility.Filter(current.Funds,"id",AccountVisibility.Debit),"");
                    view.Fund.SetAccounts(fundChoices);
                    Bind(view.Currency,current.Currencies,"currencyName","id");
                    catalogs = current;
                }
                defaultFund=fundChoices.FirstOrDefault(IsDefaultFund);
                view.Fund.Choose(defaultFund ?? fundChoices.FirstOrDefault());
                view.Currency.SelectedIndex = view.Currency.Items.Count > 0 ? 0 : -1;
                if(view.Filter.Mode.ItemsSource==null)
                    Bind(view.Filter.Mode,dataClass.dtShowTypes,"theText","thevalue");
                ready=true;
            }
            catch(Exception ex){ShowRecords(new DataTable());view.Feedback.Text=ex.Message;}
        }

        private static void Bind(W.ComboBox box,DataTable table,string display,string value)
        {
            box.DisplayMemberPath=table.Columns[display].ColumnName;
            box.SelectedValuePath=table.Columns[value].ColumnName;
            box.ItemsSource=table.DefaultView;
            box.SelectedIndex=box.Items.Count>0 ? 0 : -1;
        }

        private bool UserOnly => !canViewOtherUsers || view.UserOnly.IsChecked==true;
        private bool ByDate => view.Filter.Mode.SelectedIndex!=1;

        private void FilterChanged()
        {
            using var branchScope = dataAcess.Presentation.BranchRecordScreen.Use(this, includeBranchColumns: true);
            if(!ready) return;
            ApplyAvailability();
            try { ShowRecords(ReceiptStore.Load(ByDate?(DateTime?)view.Filter.Date.Value:null,UserOnly)); }
            catch(Exception ex){ShowRecords(new DataTable());view.Feedback.Text=ex.Message;}
        }

        private void ShowRecords(DataTable table)
        {
            BindLedger(table);
            SelectRecord();
        }

        private void BindLedger(DataTable table)
        {
            using var timing = FormOpeningTiming.Measure("Receipt bind ledger");
            using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
            dtViews=table;
            view.BindRecords(table);
        }

        private void SelectRecord()
        {
            var r=CurrentRow;
            using var pinnedFields = r==null ? EntryFieldPins.Preserve(this) : null;
            ApplyAvailability();
            view.Feedback.Text="";
            view.Number.SetNumber(r==null?(decimal?)null:Convert.ToDecimal(r[0]));
            view.Amount.SetNumber(r==null?(decimal?)null:Convert.ToDecimal(r[2]));
            view.Notes.Text=r==null?"":Convert.ToString(r[8]);
            view.Handler.Text=r==null?"":Convert.ToString(r[9]);
            view.Account.SelectId(r?["ToAccountID"]);
            if(r!=null)
            {
                view.Fund.SelectId(r["FromAccountID"]);
                view.Currency.SelectedValue=r["PayCurrencyID"];
                view.EntryDate.Value=BusinessDate.Read(r[7]).Date;
            }
            else
            {
                if(defaultFund!=null) view.Fund.Choose(defaultFund);
                view.EntryDate.Value=ByDate ? view.Filter.Date.Value : DateTime.Today;
            }
            view.EntryDate.ResetText();
        }

        void IHostedFormPermissions.ApplyRestrictedControls(ICollection<string> names)
        {
            restricted.Clear();
            restricted.UnionWith(names);
            ApplyAvailability();
        }

        private void ApplyAvailability()
        {
            bool selected=CurrentRow!=null;
            view.Edit.IsEnabled=selected && !restricted.Contains("btnEdit");
            view.Remove.IsEnabled=selected && !restricted.Contains("btnDelete");
            view.Print.IsEnabled=selected && !restricted.Contains("buttonX1");
            view.Add.IsEnabled=ready && !restricted.Contains("btnAdd");
            view.Search.IsEnabled=ready && !restricted.Contains("btnSearch");
            view.Refresh.IsEnabled=!restricted.Contains("btnRefersh");
            view.Exit.IsEnabled=!restricted.Contains("btnClose");
            view.Amount.IsEnabled=!restricted.Contains("txtAmount");
            view.Account.IsEnabled=!restricted.Contains("cmbAccount");
            view.Fund.IsEnabled=!restricted.Contains("cmbFund");
            view.Currency.IsEnabled=!restricted.Contains("cmbCurrencies");
            view.Handler.IsEnabled=!restricted.Contains("txtMnawlat");
            view.Notes.IsEnabled=!restricted.Contains("txtNote");
            view.EntryDate.IsEnabled=!restricted.Contains("dtpDate");
            view.Filter.Mode.IsEnabled=!restricted.Contains("cmbShowType");
            view.Filter.Date.IsEnabled=ByDate && !restricted.Contains("dtpShow");
            view.UserOnly.IsEnabled=canViewOtherUsers && !restricted.Contains("chkUser");
            view.Page.Records.IsEnabled=!restricted.Contains("dgv");
        }

        private void Save(bool editing)
        {
            var r=CurrentRow;
            if(!ready || (editing && r==null)) return;
            if(!view.EntryDate.TryCommit()){view.Feedback.Text="تحقق من تاريخ السند.";return;}
            if(!view.Amount.TryNumber(out decimal amount)||amount<=0){view.Feedback.Text="أدخل مبلغاً أكبر من صفر.";view.Amount.Focus();return;}
            if(!(view.Currency.SelectedItem is DataRowView currency)){view.Feedback.Text="اختر العملة.";view.Currency.Focus();return;}
            if(view.Fund.SelectedAccount==null){view.Feedback.Text="اختر الصندوق.";view.Fund.Editor.Focus();return;}
            if(view.Account.SelectedAccount==null){view.Feedback.Text="اختر حساب القبض من النتائج.";view.Account.Editor.Focus();return;}
            if(editing && !msg.questionMsg("هل ترغب في تعديل بيانات السجل المحدد؟"))return;
            DateTime expected=editing?BusinessDate.Read(r[7]).Date:DateTime.Today;
            if(view.EntryDate.Value!=expected && !msg.questionWarningMsg("تاريخ السند مختلف. هل ترغب بالمتابعة؟")) return;
            if(!editing && r!=null && !msg.questionWarningMsg("قد يكون هذا السند مضافاً مسبقاً. هل ترغب بالإضافة؟")) return;
            try
            {
                long savedEntry = ReceiptStore.Save(editing?(long?)Convert.ToInt64(r["EntryID"]):null,new ReceiptValues {
                    Amount=amount,Rate=Convert.ToDecimal(currency["ExchangePrice"]),Currency=Convert.ToInt64(currency["id"]),
                    Fund=view.Fund.SelectedAccount.Id,FundName=view.Fund.SelectedAccount.Name,Account=view.Account.SelectedAccount.Id,
                    AccountName=view.Account.SelectedAccount.Name,Date=view.EntryDate.Value,Handler=view.Handler.Text,Notes=view.Notes.Text});
                using (BranchRecordScreen.Use(this, includeBranchColumns: true))
                using (var saved = ReceiptStore.Load(null, UserOnly, savedEntry))
                    SavedVoucherRecords.ShowSaved(dtViews, saved, ShowRecords, Page.Records);
                if(editing) msg.infMsg("تمت العملية بنجاح","تعديل");
            }
            catch(Exception ex){view.Feedback.Text=ex.Message;}
        }

        private void Delete()
        {
            var row=CurrentRow;
            if(row==null || !msg.questionMsg("هل ترغب في حذف السجل المحدد؟"))return;
            try
            {
                ReceiptStore.Save(Convert.ToInt64(row["EntryID"]),null);
                dtViews.Rows.Remove(row);
                ShowRecords(dtViews);
                msg.infMsg("تمت العملية بنجاح","حذف");
            }
            catch(Exception ex){view.Feedback.Text=ex.Message;}
        }

        private void SearchRecords()
        {
            using var branchScope = BranchRecordScreen.Use(this, includeBranchColumns: true);
            if(!ready)return;
            string query=ReceiptStore.Query+" WHERE r.ID<>0"+(UserOnly?" AND r.UserID="+Convert.ToInt64(clsSettings.userID):"")+" ORDER BY r.ID DESC";
            using(var search=new frmSearch(query,view.Page.Columns.Select(c=>Convert.ToString(c.Header)),ShowRecords))
                search.ShowDialog(this);
        }


		public void prints(int rowIndex)
		{
			if (rowIndex >= 0 && rowIndex < dtViews.Rows.Count) PrintVoucher(dtViews.Rows[rowIndex]);
		}

		private void PrintVoucher(DataRow row)
		{
			try
			{
				VoucherNoticePrint.Preview(new[] { VoucherNoticePrint.Cash(row, false) }).Show();
			}
			catch (Exception ex) { MessageBox.Show(ex.Message); }
		}

    }
}
