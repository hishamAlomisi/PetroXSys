using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Threading;
using dataAcess.classes;
using dataAcess.models;
using dataAcess.Presentation;
using Station_System.PL;
using Forms=System.Windows.Forms;
using W=System.Windows.Controls;

namespace dataAcess.forms
{
    public class frmMultiReceipt : BaseForm,IHostedFormPermissionOwner,IRecordPageHost
    {
        private readonly MultiReceiptView view;
        private readonly MultiVoucherStore store;
        private readonly OpeningRecords history;
        private readonly ObservableCollection<MultiReceiptLine> lines=new ObservableCollection<MultiReceiptLine>();
        private readonly HashSet<string> restricted=new HashSet<string>(StringComparer.Ordinal);
        private MultiReceiptHeader header;
        private readonly HashSet<long> savedEntries = new HashSet<long>();
        private bool ready, restoring, creating, headerDirty, canViewOtherUsers;
        private DateTime filterDate=DateTime.Today;
        private int filterMode;
        private bool filterUser;
        private long historySelection;
        private DispatcherOperation queuedHistoryRefresh;
        public RecordPage Page => view.Page;
        public System.Windows.Controls.DataGrid HistoryRecords => view.HistoryLedger;
        private bool ByDate => view.Filter.Mode.SelectedIndex==0;
        private bool UserOnly => !canViewOtherUsers || view.UserOnly.IsChecked==true;
        private bool Editable => ready && (creating || header!=null && !header.Posted);
        private bool PendingRows => lines.Any(line=>line.ID==0?line.HasInput:line.Dirty);
        public static void PrepareDatabase() => MultiReceiptStore.EnsureSchema();
        public frmMultiReceipt() : this(MultiVoucherStore.Receipt) { }

        internal frmMultiReceipt(MultiVoucherStore store)
        {
            this.store=store;
            Name=GetType().Name;Text=store.DocumentType;
            AutoScaleMode=Forms.AutoScaleMode.None;FormBorderStyle=Forms.FormBorderStyle.None;
            ClientSize=new System.Drawing.Size(1200,650);
            view=new MultiReceiptView(store.DocumentType);
            Controls.Add(RecordTemplates.Host(view, store==MultiVoucherStore.Receipt ? "multiReceiptScreen" : "multiSpendingScreen"));
            AccountDirectoryUpdates.Watch(this, RefreshAccountChoices);
            history=new OpeningRecords(view.Dispatcher, this);
            view.HistoryRefreshRequested+=(sender,args)=>QueueHistoryRefresh();
            view.HistoryFilterReset+=(sender,args)=>savedEntries.Clear();
            view.HistoryLeft+=(sender,args)=>CancelHistory();
            view.HistoryDocumentRequested+=OpenFromHistory;
            Disposed+=(sender,args)=>CancelHistory();
            view.Page.Records.ItemsSource=lines;
            view.New.Click+=(sender,args)=>BeginNew();
            view.Add.Click+=(sender,args)=>SaveHeader(false);
            view.Edit.Click+=(sender,args)=>SaveHeader(true);
            view.Remove.Click+=(sender,args)=>DeleteDocument();
            view.Post.Click+=(sender,args)=>SetPosted(true);
            view.Unpost.Click+=(sender,args)=>SetPosted(false);
            view.Print.Click+=(sender,args)=>PrintDocument();
            view.Exit.Click+=(sender,args)=>Close();
            view.SaveRow+=SaveLine;view.RemoveRow+=DeleteLine;
            view.Number.SelectionChanged+=(sender,args)=>ChooseDocument();
            view.Fund.SelectionChanged+=(sender,args)=>HeaderChanged();
            view.EntryDate.ValueChanged+=(sender,args)=>HeaderChanged();
            view.Notes.TextChanged+=(sender,args)=>HeaderChanged();
            view.Filter.Mode.SelectionChanged+=(sender,args)=>FilterChanged();
            view.Filter.Date.ValueChanged+=(sender,args)=>FilterChanged();
            view.UserOnly.Checked+=(sender,args)=>FilterChanged();view.UserOnly.Unchecked+=(sender,args)=>FilterChanged();
            Load+=(sender,args)=>{applayPermissions.getFormPermission(this);LoadData();};
            FormClosing+=(sender,args)=>{if(!CanLeave())args.Cancel=true;};
            ApplyAvailability();
        }
        private bool Allowed(string name) => !restricted.Contains(name);
        private void HeaderChanged() {if(!restoring && Editable)headerDirty=true;}
        private bool CanLeave() => !(creating || headerDirty || PendingRows) || msg.questionWarningMsg("توجد بيانات غير محفوظة. هل تريد تركها والمتابعة؟");
        private void Error(Exception exception) => view.Feedback.Text=exception.Message;
        private static List<DailySalesPaymentAccount> Accounts(DataTable table,string filter) => table.Select(filter).Select(row=>
            new DailySalesPaymentAccount(Convert.ToInt64(row["id"]),Convert.ToString(row["accountNumber"]),
                Convert.ToString(row["accountName"]),Convert.ToString(row["fatherNumber"]))).ToList();
        private void LoadData()
        {
            ready=false;restoring=true;
            try
            {
                canViewOtherUsers=initialClass.CanViewOtherUsers();view.UserOnly.IsChecked=!canViewOtherUsers;
                view.Accounts=Accounts(AccountVisibility.Filter(dataClass.dtAllAccounts,"id",store.AccountPermission),"");
                var funds=Accounts(ReferenceData.Funds(store.FundPermission),"");
                view.Fund.SetAccounts(funds);
                ShowBranch(clsSettings.BranchName);
                view.Currencies=dataClass.dtCurrencies.Rows.Cast<DataRow>().Select(row=>new ReceiptCurrency {
                    ID=Convert.ToInt64(row["id"]),Name=Convert.ToString(row["currencyName"]),Rate=Convert.ToDecimal(row["ExchangePrice"])}).ToList();
                view.Filter.Mode.DisplayMemberPath="theText";view.Filter.Mode.SelectedValuePath="thevalue";view.Filter.Mode.ItemsSource=dataClass.dtShowTypes.DefaultView;
                view.Filter.Mode.SelectedIndex=0;view.Filter.Date.Value=DateTime.Today;ready=true;
                filterDate=view.Filter.Date.Value;filterMode=view.Filter.Mode.SelectedIndex;filterUser=view.UserOnly.IsChecked==true;
            }
            catch(Exception exception){Error(exception);}
            finally {restoring=false;ApplyAvailability();}
        }
        private void RefreshAccountChoices()
        {
            var accounts = Accounts(AccountVisibility.Filter(dataClass.dtAllAccounts,"id",store.AccountPermission),"");
            view.RefreshAccounts(accounts);
            var ids = new HashSet<long>(accounts.Select(account => account.Id));
            foreach (var line in lines)
                if (line.AccountID > 0 && !ids.Contains(line.AccountID)) line.AccountID = 0;
            view.Fund.RefreshAccounts(Accounts(ReferenceData.Funds(store.FundPermission),""));
            if (view.HistorySelected) QueueHistoryRefresh();
        }
        private void FilterChanged()
        {
            if(!ready || restoring)return;
            if(!CanLeave())
            {
                restoring=true;
                try {view.Filter.Mode.SelectedIndex=filterMode;view.Filter.Date.Value=filterDate;view.UserOnly.IsChecked=filterUser;}
                finally {restoring=false;}return;
            }
            try
            {
                var table=store.List(ByDate?(DateTime?)view.Filter.Date.Value:null,UserOnly);
                savedEntries.Clear();
                filterDate=view.Filter.Date.Value;filterMode=view.Filter.Mode.SelectedIndex;filterUser=view.UserOnly.IsChecked==true;
                BindHeaders(table,0);
                if(table.Rows.Count>0)OpenDocument(Convert.ToInt64(table.Rows[0]["EntryID"]));else Clear();
            }
            catch(Exception exception){Error(exception);}
            ApplyAvailability();
        }
        private void BindHeaders(DataTable table,long select)
        {
            restoring=true;
            try {view.Number.ItemsSource=table.DefaultView;view.Number.SelectedValue=select>0?(object)select:null;}
            finally {restoring=false;}
        }
        private void ReloadHeaders(long entry)
        {
            BindHeaders(store.List(ByDate?(DateTime?)view.Filter.Date.Value:null,UserOnly,include:savedEntries),entry);
        }
        private void Clear()
        {
            restoring=true;
            try {header=null;creating=false;headerDirty=false;lines.Clear();view.Number.SelectedIndex=-1;view.Notes.Clear();
                view.Fund.Choose(null);ShowBranch(clsSettings.BranchName);
                view.EntryDate.Value=ByDate?view.Filter.Date.Value:DateTime.Today;view.EntryDate.ResetText();}
            finally {restoring=false;}ApplyAvailability();
        }
        private void ShowBranch(string name)
        {
            view.Branch.ItemsSource=string.IsNullOrWhiteSpace(name)?Array.Empty<string>():new[]{name};
            view.Branch.SelectedIndex=view.Branch.Items.Count>0?0:-1;
        }
        private void ChooseDocument()
        {
            if(restoring || !ready || view.Number.SelectedValue==null)return;
            long entry=Convert.ToInt64(view.Number.SelectedValue);
            if(header?.EntryID==entry)return;
            if(!CanLeave()) {restoring=true;view.Number.SelectedValue=header?.EntryID;restoring=false;return;}
            try {OpenDocument(entry);}catch(Exception exception){Error(exception);}
        }
        private void OpenDocument(long entry)
        {
            BindDocument(store.Load(entry),store.Lines(entry));
        }
        private void BindDocument(MultiReceiptHeader loaded,IEnumerable<MultiReceiptLine> details)
        {
            restoring=true;
            try
            {
                header=loaded;creating=false;headerDirty=false;
                view.Number.SelectedValue=header.EntryID;view.Fund.SelectId(header.FundID);
                ShowBranch(header.BranchName);
                view.EntryDate.Value=header.Date;view.EntryDate.ResetText();view.Notes.Text=header.Notes;
                lines.Clear();foreach(var line in details)Attach(line);
                if(!header.Posted)AppendBlank();
                view.Feedback.Text=view.Fund.SelectedAccount==null ? "صندوق السند غير متاح ضمن صلاحيات المستخدم الحالية."
                    : header.Posted ? "السند مرحل؛ ألغ الترحيل لإتاحة التعديل." : "";
            }
            finally {restoring=false;}ApplyAvailability();
        }

        private bool CanUseHistory => ready && !IsDisposed && !Disposing && Allowed("dgv") && view.HistorySelected;
        private static (SqlConnection Connection,string User,long Branch) Session =>
            (dataAccessLayer.con,clsSettings.userID,clsSettings.BranchID);

        private static DateTime? NextDay(DateTime date) =>
            date.Date==DateTime.MaxValue.Date ? (DateTime?)null : date.Date.AddDays(1);

        private bool TryHistoryRange(out DateTime? from,out DateTime? before)
        {
            from=null;
            before=null;
            if(!view.TryReadHistoryFilter(out string mode,out DateTime date,out DateTime through))return false;
            switch(mode)
            {
                case "OneDay":
                    from=date.Date;
                    before=NextDay(date);
                    break;
                case "toDay":
                    before=NextDay(date);
                    break;
                case "between":
                    from=date.Date;
                    before=NextDay(through);
                    break;
                case "OneMounth":
                    var month=new DateTime(date.Year,date.Month,1);
                    from=month;
                    if(date.Year<9999 || date.Month<12)before=month.AddMonths(1);
                    break;
                case "Oneyear":
                    from=new DateTime(date.Year,1,1);
                    if(date.Year<9999)before=new DateTime(date.Year+1,1,1);
                    break;
                case "All":
                    break;
                default:
                    return false;
            }
            return true;
        }

        private void CancelHistory()
        {
            queuedHistoryRefresh?.Abort();
            queuedHistoryRefresh=null;
            historySelection++;
            history.Cancel();
        }

        private void QueueHistoryRefresh()
        {
            if(!CanUseHistory || queuedHistoryRefresh!=null)return;
            CancelHistory();
            view.BindHistory(null);
            view.HistoryFeedback="جارٍ تحميل السندات المحفوظة...";
            // Commit and refresh can both be raised by the same click on the date filter.
            queuedHistoryRefresh=view.Dispatcher.BeginInvoke(DispatcherPriority.Background,new Action(()=>
            {
                queuedHistoryRefresh=null;
                _=RefreshHistoryAsync();
            }));
        }

        private async Task RefreshHistoryAsync()
        {
            if(!CanUseHistory)return;
            long request=historySelection;
            var session=Session;
            bool userOnly=UserOnly;
            bool IsCurrent()=>CanUseHistory && request==historySelection && session==Session && userOnly==UserOnly;
            try
            {
                if(!TryHistoryRange(out DateTime? from,out DateTime? before))return;
                long[] include=savedEntries.ToArray();
                await history.LoadAsync(token=>store.ListHistoryAsync(from,before,userOnly,token,include),table=>
                {
                    if(!IsCurrent()){table.Dispose();return;}
                    view.BindHistory(table);
                    view.HistoryFeedback=table.Rows.Count==0?"لا توجد سندات مطابقة.":"";
                });
            }
            catch(Exception exception){if(IsCurrent())view.HistoryFeedback=exception.Message;}
        }

        private async void OpenFromHistory(long entry)
        {
            using var operation = dataAcess.Presentation.OperationProgress.Begin(this);
            if(!CanUseHistory || entry<=0 || !CanLeave())return;
            CancelHistory();
            long request=historySelection;
            var session=Session;
            bool userOnly=UserOnly;
            bool IsCurrent()=>CanUseHistory && request==historySelection && session==Session && userOnly==UserOnly;
            view.HistoryFeedback="جارٍ تحميل السند...";
            var dispatcher=view.Dispatcher;
            try
            {
                var document=await Task.Run(()=>
                {
                    var numbers=store.List(null,userOnly,entry);
                    try
                    {
                        if(numbers.Rows.Count==0)throw new InvalidOperationException("السند غير موجود أو ليس لديك صلاحية عرضه.");
                        return (Numbers:numbers,Header:store.Load(entry),Lines:store.Lines(entry));
                    }
                    catch {numbers.Dispose();throw;}
                }).ConfigureAwait(false);
                await dispatcher.InvokeAsync(()=>
                {
                    if(!IsCurrent()){document.Numbers.Dispose();return;}
                    if(ByDate)
                    {
                        restoring=true;
                        try {view.Filter.Date.Value=document.Header.Date;}
                        finally {restoring=false;}
                        filterDate=document.Header.Date;
                    }
                    BindHeaders(document.Numbers,entry);
                    BindDocument(document.Header,document.Lines);
                    view.HistoryFeedback="";
                    view.ShowEntry();
                });
            }
            catch(Exception exception)
            {
                _=dispatcher.InvokeAsync(()=>
                {
                    if(IsCurrent())view.HistoryFeedback=exception.Message;
                });
            }
        }

        public override bool OpenStatementDocument(StatementDocument document)
        {
            if(!ready || document==null || document.Type!=store.DocumentType || !CanLeave())return false;
            try
            {
                restoring=true;
                try {view.Filter.Mode.SelectedIndex=1;}
                finally {restoring=false;}
                DataTable matches=store.List(null,UserOnly,document.EntryId);
                if(matches.Rows.Count==0)return false;
                BindHeaders(matches,document.EntryId);OpenDocument(document.EntryId);view.ShowEntry();return true;
            }
            catch(Exception exception){Error(exception);return false;}
        }
        private void BeginNew()
        {
            if(!ready || creating || !Allowed("btnNew") || !CanLeave())return;
            Clear();restoring=true;
            try
            {
                creating=true;view.Number.SelectedIndex=-1;
                if (clsSettings.DefaultFundID is long fundId) view.Fund.SelectId(fundId);
                else view.Fund.SelectName(clsSettings.FoundName);
                view.Feedback.Text="حدد الصندوق والتاريخ ثم اضغط إضافة لإنشاء السند قبل إدخال تفاصيله.";
            }
            finally {restoring=false;}ApplyAvailability();view.Fund.Editor.Focus();
        }
        private void SaveHeader(bool editing)
        {
            if(!Editable || !Allowed(editing?"btnEdit":"btnAdd") || editing==creating)return;
            if(!view.EntryDate.TryCommit()){view.Feedback.Text="تحقق من تاريخ السند.";return;}
            if(view.Fund.SelectedAccount==null){view.Feedback.Text="اختر الصندوق من نتائج البحث.";view.Fund.Editor.Focus();return;}
            try
            {
                long entry;
                if(editing){store.Update(header,view.Fund.SelectedAccount.Id,view.EntryDate.Value,view.Notes.Text);entry=header.EntryID;}
                else entry=store.Create(view.Fund.SelectedAccount.Id,view.EntryDate.Value,view.Notes.Text);
                headerDirty=false;creating=false;
                savedEntries.Add(entry);
                using (var saved = store.List(null, UserOnly, entry))
                {
                    BindHeaders(SavedVoucherRecords.Include((view.Number.ItemsSource as DataView)?.Table, saved), entry);
                }
                if(editing)
                {
                    header=store.Load(entry);view.Feedback.Text="تم تعديل بيانات السند.";
                }
                else {OpenDocument(entry);view.Feedback.Text="تم إنشاء السند. أدخل تفاصيل الصف واضغط Enter لحفظه.";}
                ApplyAvailability();
                if(!editing && lines.Count>0)view.FocusAmount(lines[0]);
            }
            catch(Exception exception){Error(exception);}
        }
        private void Attach(MultiReceiptLine line)
        {
            line.CurrencyRate=id=>view.Currencies.FirstOrDefault(currency=>currency.ID==id)?.Rate??0;
            line.PropertyChanged+=(sender,args)=>ApplyAvailability();lines.Add(line);
        }
        private void AppendBlank()
        {
            if(lines.Any(line=>line.ID==0))return;
            var line=new MultiReceiptLine();line.CurrencyRate=id=>view.Currencies.FirstOrDefault(currency=>currency.ID==id)?.Rate??0;
            if(view.Currencies.Count>0)line.CurrencyID=view.Currencies[0].ID;
            Attach(line);
        }
        private void SaveLine(MultiReceiptLine line)
        {
            if(header==null || header.Posted || !Allowed("dgv") || !Allowed(line.ID==0?"btnAddDetail":"btnEditDetail"))return;
            if(headerDirty){view.Feedback.Text="احفظ تعديل بيانات السند بزر تعديل قبل حفظ الصف.";return;}
            if(!line.HasInput)return;
            if(!view.Accounts.Any(account=>account.Id==line.AccountID)){view.Feedback.Text="اختر حساباً متاحاً من نتائج البحث.";return;}
            try
            {
                var saved=store.SaveLine(header,line);
                line.ID=saved.ID;line.EntryID=saved.EntryID;line.DebitDetailID=saved.DebitDetailID;line.CreditDetailID=saved.CreditDetailID;
                line.Version=saved.Version;line.EnterTime=saved.EnterTime;line.UserID=saved.UserID;line.MarkSaved();
                AppendBlank();ApplyAvailability();
                view.Feedback.Text="تم حفظ الصف.";
                var next=lines.First(item=>item.ID==0);
                view.Dispatcher.BeginInvoke(new Action(()=>view.FocusAmount(next)));
            }
            catch(Exception exception){Error(exception);}
        }
        private void DeleteLine(MultiReceiptLine line)
        {
            if(header==null || header.Posted || !Allowed("dgv") || !Allowed("btnDeleteDetail"))return;
            if(line.ID==0){if(line.HasInput && msg.questionMsg("هل تريد مسح بيانات الصف غير المحفوظ؟")){lines.Remove(line);AppendBlank();}return;}
            if(!msg.questionMsg("هل تريد حذف الصف وطرفيه المحاسبيين؟"))return;
            try {store.DeleteLine(header,line);lines.Remove(line);AppendBlank();ApplyAvailability();view.Feedback.Text="تم حذف الصف.";}
            catch(Exception exception){Error(exception);}
        }
        private void SetPosted(bool posted)
        {
            if(header==null || !Allowed(posted?"btnPost":"btnUnpost"))return;
            if(headerDirty || PendingRows){view.Feedback.Text="احفظ التعديلات والصف الحالي قبل تغيير حالة الترحيل.";return;}
            if(!msg.questionMsg(posted?"هل تريد ترحيل السند وإيقاف التعديل عليه؟":"هل تريد إلغاء ترحيل السند؟"))return;
            try {long entry=header.EntryID;store.Post(header,posted);OpenDocument(entry);view.Feedback.Text=posted?"تم الترحيل.":"تم إلغاء الترحيل؛ يمكنك تعديل السند.";}
            catch(Exception exception){Error(exception);}
        }
        private void DeleteDocument()
        {
            if(header==null || header.Posted || !Allowed("btnDelete") || !msg.questionMsg("هل تريد حذف السند بكافة صفوفه وطرفي كل صف؟"))return;
            try {store.Delete(header);
                savedEntries.Remove(header.EntryID);
                Clear();ReloadHeaders(0);view.Feedback.Text="تم حذف السند.";}
            catch(Exception exception){Error(exception);}
        }
        private void PrintDocument()
        {
            if(header==null || !Allowed("btnPrint"))return;
            if(headerDirty || PendingRows){view.Feedback.Text="احفظ التعديلات قبل طباعة السند.";return;}
            try {MultiReceiptPrint.Show(store.Load(header.EntryID),store.Lines(header.EntryID),view.Currencies,view.Accounts,store);}
            catch(Exception exception){Error(exception);}
        }
        void IHostedFormPermissions.ApplyRestrictedControls(ICollection<string> names)
        {restricted.Clear();restricted.UnionWith(names);if(view!=null)ApplyAvailability();}
        private void ApplyAvailability()
        {
            bool saved=ready && header!=null && header.EntryID>0 && header.Number>0;
            bool edit=saved && !header.Posted;
            bool hasRows=lines.Any(line=>line.ID>0);
            view.New.IsEnabled=ready && !creating && Allowed("btnNew");
            view.Add.IsEnabled=ready && creating && Allowed("btnAdd");
            view.Edit.IsEnabled=edit && Allowed("btnEdit");view.Remove.IsEnabled=edit && Allowed("btnDelete");
            view.Post.IsEnabled=edit && hasRows && Allowed("btnPost");view.Unpost.IsEnabled=saved && header.Posted && Allowed("btnUnpost");
            view.Print.IsEnabled=saved && hasRows && Allowed("btnPrint");view.Exit.IsEnabled=Allowed("btnClose");
            view.Fund.IsEnabled=Editable && Allowed("cmbFund");view.Notes.IsEnabled=Editable && Allowed("txtNote");
            view.EntryDate.IsEnabled=Editable && Allowed("dtpDate");
            view.Number.IsEnabled=ready && !creating;
            view.Page.Records.IsEnabled=saved && Allowed("dgv");
            view.Page.Records.IsReadOnly=!edit;
            view.Filter.Mode.IsEnabled=ready && !creating && Allowed("cmbShowType");
            view.Filter.Date.IsEnabled=ready && !creating && ByDate && Allowed("dtpShow");
            view.UserOnly.IsEnabled=ready && !creating && canViewOtherUsers && Allowed("chkUser");
            view.SetHistoryAvailability(ready && Allowed("dgv"), ready && Allowed("cmbShowType"),
                ready && Allowed("dtpShow"), ready && Allowed("dgv"));
        }
    }

    public sealed class frmMultiSpending : frmMultiReceipt
    {
        public frmMultiSpending() : base(MultiVoucherStore.Spending) { }
    }
}
