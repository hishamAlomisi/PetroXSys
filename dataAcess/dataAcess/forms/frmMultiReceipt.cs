using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Linq;
using dataAcess.classes;
using dataAcess.models;
using dataAcess.Presentation;
using Station_System.PL;
using Forms=System.Windows.Forms;
using W=System.Windows.Controls;

namespace dataAcess.forms
{
    public sealed class frmMultiReceipt : BaseForm,IHostedFormPermissions,IRecordPageHost
    {
        private readonly MultiReceiptView view;
        private readonly ObservableCollection<MultiReceiptLine> lines=new ObservableCollection<MultiReceiptLine>();
        private readonly HashSet<string> restricted=new HashSet<string>(StringComparer.Ordinal);
        private MultiReceiptHeader header;
        private bool ready, restoring, creating, headerDirty, canViewOtherUsers;
        private DateTime filterDate=DateTime.Today;
        private int filterMode;
        private bool filterUser;
        public RecordPage Page => view.Page;
        private bool ByDate => view.Filter.Mode.SelectedIndex==0;
        private bool UserOnly => !canViewOtherUsers || view.UserOnly.IsChecked==true;
        private bool Editable => ready && (creating || header!=null && !header.Posted);
        private bool PendingRows => lines.Any(line=>line.ID==0?line.HasInput:line.Dirty);
        public static void PrepareDatabase() => MultiReceiptStore.EnsureSchema();
        public frmMultiReceipt()
        {
            Name="frmMultiReceipt";Text=MultiReceiptStore.DocumentType;
            AutoScaleMode=Forms.AutoScaleMode.None;FormBorderStyle=Forms.FormBorderStyle.None;
            ClientSize=new System.Drawing.Size(1200,650);
            view=new MultiReceiptView();Controls.Add(RecordTemplates.Host(view,"multiReceiptScreen"));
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
            view.Branch.SelectionChanged+=(sender,args)=>HeaderChanged();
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
                view.Accounts=Accounts(dataClass.dtAllAccounts,initialClass.getGroupAccount("",false,false,true).Trim());
                bool assigned=clsSettings.per_groupName!="" && clsSettings.per_groupName!="مدراء النظام";
                var funds=Accounts(dataClass.dtFunds,"").Where(fund=>!assigned || fund.Name==clsSettings.FoundName).ToList();
                view.Fund.SetAccounts(funds);
                view.Currencies=dataClass.dtCurrencies.Rows.Cast<DataRow>().Select(row=>new ReceiptCurrency {
                    ID=Convert.ToInt64(row["id"]),Name=Convert.ToString(row["currencyName"]),Rate=Convert.ToDecimal(row["ExchangePrice"])}).ToList();
                view.Branch.DisplayMemberPath="branchName";view.Branch.SelectedValuePath="id";view.Branch.ItemsSource=dataClass.dtBranches.DefaultView;
                view.Branch.SelectedIndex=view.Branch.Items.Count>0?0:-1;
                view.Filter.Mode.DisplayMemberPath="theText";view.Filter.Mode.SelectedValuePath="thevalue";view.Filter.Mode.ItemsSource=dataClass.dtShowTypes.DefaultView;
                view.Filter.Mode.SelectedIndex=0;view.Filter.Date.Value=DateTime.Today;ready=true;
                filterDate=view.Filter.Date.Value;filterMode=view.Filter.Mode.SelectedIndex;filterUser=view.UserOnly.IsChecked==true;
            }
            catch(Exception exception){Error(exception);}
            finally {restoring=false;ApplyAvailability();}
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
                var table=MultiReceiptStore.List(ByDate?(DateTime?)view.Filter.Date.Value:null,UserOnly);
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
            BindHeaders(MultiReceiptStore.List(ByDate?(DateTime?)view.Filter.Date.Value:null,UserOnly),entry);
        }
        private void Clear()
        {
            restoring=true;
            try {header=null;creating=false;headerDirty=false;lines.Clear();view.Number.SelectedIndex=-1;view.Notes.Clear();
                view.Fund.Choose(null);view.EntryDate.Value=ByDate?view.Filter.Date.Value:DateTime.Today;view.EntryDate.ResetText();}
            finally {restoring=false;}ApplyAvailability();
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
            var loaded=MultiReceiptStore.Load(entry);
            var details=MultiReceiptStore.Lines(entry);
            restoring=true;
            try
            {
                header=loaded;creating=false;headerDirty=false;
                view.Number.SelectedValue=entry;view.Fund.SelectId(header.FundID);
                if(view.Fund.SelectedAccount==null)view.Feedback.Text="صندوق السند غير متاح ضمن صلاحيات المستخدم الحالية.";
                view.EntryDate.Value=header.Date;view.EntryDate.ResetText();view.Notes.Text=header.Notes;
                view.Branch.SelectedValue=header.BranchID.ToString();
                lines.Clear();foreach(var line in details)Attach(line);
                if(!header.Posted)AppendBlank();
                view.Feedback.Text=header.Posted?"السند مرحل؛ ألغ الترحيل لإتاحة التعديل.":"";
            }
            finally {restoring=false;}ApplyAvailability();
        }
        public override bool OpenStatementDocument(StatementDocument document)
        {
            if(!ready || document==null || document.Type!=MultiReceiptStore.DocumentType || !CanLeave())return false;
            try
            {
                restoring=true;
                try {view.Filter.Mode.SelectedIndex=1;}
                finally {restoring=false;}
                DataTable matches=MultiReceiptStore.List(null,UserOnly,document.EntryId);
                if(matches.Rows.Count==0)return false;
                BindHeaders(matches,document.EntryId);OpenDocument(document.EntryId);return true;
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
                view.Fund.SelectName(clsSettings.FoundName);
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
                long branch=view.Branch.SelectedValue==null?0:Convert.ToInt64(view.Branch.SelectedValue);
                long entry;
                if(editing){MultiReceiptStore.Update(header,view.Fund.SelectedAccount.Id,branch,view.EntryDate.Value,view.Notes.Text);entry=header.EntryID;}
                else entry=MultiReceiptStore.Create(view.Fund.SelectedAccount.Id,branch,view.EntryDate.Value,view.Notes.Text);
                headerDirty=false;creating=false;
                restoring=true;try {if(ByDate)view.Filter.Date.Value=view.EntryDate.Value;}finally {restoring=false;}
                filterDate=view.Filter.Date.Value;
                ReloadHeaders(entry);
                if(editing)
                {
                    header=MultiReceiptStore.Load(entry);view.Feedback.Text="تم تعديل بيانات السند.";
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
                var saved=MultiReceiptStore.SaveLine(header,line);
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
            try {MultiReceiptStore.DeleteLine(header,line);lines.Remove(line);AppendBlank();ApplyAvailability();view.Feedback.Text="تم حذف الصف.";}
            catch(Exception exception){Error(exception);}
        }
        private void SetPosted(bool posted)
        {
            if(header==null || !Allowed(posted?"btnPost":"btnUnpost"))return;
            if(headerDirty || PendingRows){view.Feedback.Text="احفظ التعديلات والصف الحالي قبل تغيير حالة الترحيل.";return;}
            if(!msg.questionMsg(posted?"هل تريد ترحيل السند وإيقاف التعديل عليه؟":"هل تريد إلغاء ترحيل السند؟"))return;
            try {long entry=header.EntryID;MultiReceiptStore.Post(header,posted);OpenDocument(entry);view.Feedback.Text=posted?"تم الترحيل.":"تم إلغاء الترحيل؛ يمكنك تعديل السند.";}
            catch(Exception exception){Error(exception);}
        }
        private void DeleteDocument()
        {
            if(header==null || header.Posted || !Allowed("btnDelete") || !msg.questionMsg("هل تريد حذف السند بكافة صفوفه وطرفي كل صف؟"))return;
            try {MultiReceiptStore.Delete(header);Clear();ReloadHeaders(0);view.Feedback.Text="تم حذف السند.";}
            catch(Exception exception){Error(exception);}
        }
        private void PrintDocument()
        {
            if(header==null || !Allowed("btnPrint"))return;
            if(headerDirty || PendingRows){view.Feedback.Text="احفظ التعديلات قبل طباعة السند.";return;}
            try {MultiReceiptPrint.Show(MultiReceiptStore.Load(header.EntryID),MultiReceiptStore.Lines(header.EntryID),view.Currencies,view.Accounts);}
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
            view.EntryDate.IsEnabled=Editable && Allowed("dtpDate");view.Branch.IsEnabled=Editable && Allowed("cmbBranch");
            view.Number.IsEnabled=ready && !creating;
            view.Page.Records.IsEnabled=saved && Allowed("dgv");
            view.Page.Records.IsReadOnly=!edit;
            view.Filter.Mode.IsEnabled=ready && !creating && Allowed("cmbShowType");
            view.Filter.Date.IsEnabled=ready && !creating && ByDate && Allowed("dtpShow");
            view.UserOnly.IsEnabled=ready && !creating && canViewOtherUsers && Allowed("chkUser");
        }
    }
}
