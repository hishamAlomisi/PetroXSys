using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Windows;
using dataAcess.Presentation;
using Microsoft.Reporting.WinForms;
using Station_System.PL.AmanatIncome;
using dataAcess;
using Forms = System.Windows.Forms;

namespace Station_System.PL
{
    public class frmIncomMaterials : dataAcess.BaseForm, IRecordPageHost
    {
        private IncomeView view;
        public RecordPage Page => view?.Page;
        private List<DailySalesPaymentAccount> accounts;

        private IncomeRecord CurrentRecord => view.Ledger.SelectedItem as IncomeRecord;
        private bool ByDate => view.FilterMode.SelectedIndex==0;

        public frmIncomMaterials()
        {
            InitializeComponent();
            BranchRecordScreen.Configure(this, RefreshLedger, view.Ledger, nameof(IncomeRecord.BranchName));
            AccountDirectoryUpdates.Watch(this, RefreshAccounts);
            InitializeForOpening(InitializeOpeningData);
        }

        private void InitializeOpeningData()
        {
            RefreshAccounts();
            view.FilterMode.ItemsSource=dataClass.dtShowTypes.Rows.Cast<DataRow>().Select(r=>Convert.ToString(r["theText"])).ToArray();
            view.FilterMode.SelectedIndex=0;
            LoadMaterials();
            ResetEntry();
            view.FilterMode.SelectionChanged+=(s,e)=>
            {
                view.FilterDateBorder.Visibility=ByDate ? Visibility.Visible : Visibility.Hidden;
                ApplyAvailability();
            };
        }

        private void RefreshAccounts()
        {
            DataTable table = ReferenceData.Accounts();
            accounts = DailySalesPaymentAccountCatalog.FromDataTable(myData.cloneDataTable(table, "accounttype='فرعي'"));
            view.Account.RefreshAccounts(accounts);

            if (!(view.Ledger.ItemsSource is ObservableCollection<IncomeRecord> records)) return;
            var names = table.AsEnumerable().ToDictionary(row => Convert.ToInt64(row["id"]), row => Convert.ToString(row["accountName"]));
            for (int i = records.Count - 1; i >= 0; i--)
            {
                IncomeRecord record = records[i];
                if (names.TryGetValue(record.AccountId, out var name)) record.SetAccountName(name);
                else
                {
                    if (record == CurrentRecord) view.Ledger.SelectedItem = null;
                    records.RemoveAt(i);
                }
            }
        }

        private void InitializeComponent()
        {
            Name="frmIncomMaterials";
            Text="إضافة كمية أمانات جديدة";
            AutoScaleMode=Forms.AutoScaleMode.None;
            FormBorderStyle=Forms.FormBorderStyle.None;
            ClientSize=new System.Drawing.Size(1174,735);
            view=new IncomeView();
            Controls.Add(RecordTemplates.Host(view,"incomeScreen"));
            ApplyIncomeDisplay(PetroXDisplay.Current);
            view.Ledger.SelectionChanged+=(s,e)=>SelectRecord();
            view.Quantity.TextChanged+=(s,e)=>UpdateInterest();
            view.Percent.TextChanged+=(s,e)=>UpdateInterest();
            view.AddButton.Click+=(s,e)=>SaveRecord(false);
            view.EditButton.Click+=(s,e)=>SaveRecord(true);
            view.RemoveButton.Click+=(s,e)=>DeleteRecord();
            view.RefreshButton.Click+=(s,e)=> { LoadMaterials(); RefreshLedger(); };
            view.PrintButton.Click+=(s,e)=>PrintIncome();
            view.ExitButton.Click+=(s,e)=>Close();
            view.AddButton.IsDefault=true;
            Deactivate+=(s,e)=>view.Account.CloseList();
        }

        internal void ApplyIncomeDisplay(DisplayPreferences prefs) => view?.ApplyDisplay(prefs);

        private void ApplyAvailability()
        {
            bool selected=CurrentRecord!=null;
            view.EditButton.IsEnabled=selected;
            view.RemoveButton.IsEnabled=selected;
            view.PrintButton.IsEnabled=selected;
            view.FilterDate.IsEnabled=ByDate;
        }

        private void LoadMaterials()
        {
            var table=ReferenceData.Read(ReferenceKind.Materials, "select * from tblMaterials");
            if(HasError(table)) return;
            view.Material.ItemsSource=table.Rows.Cast<DataRow>().Select(r=>new MaterialChoice {
                Id=Convert.ToInt64(r["id"]),Name=Convert.ToString(r["materialName"]) }).ToList();
            view.Material.SelectedValuePath="Id";
            view.Material.SelectedIndex=view.Material.Items.Count>0 ? 0 : -1;
        }

        private sealed class MaterialChoice
        {
            public long Id { get; set; }
            public string Name { get; set; }
            public override string ToString() => Name;
        }

        private static bool HasError(DataTable table)
        {
            if(!table.Columns.Contains("error")) return false;
            msg.errorMsg(Convert.ToString(table.Rows[0][0]));
            return true;
        }

        private void RefreshLedger() => ShowLedger(0);

        private void ShowLedger(long storeId)
        {
            using var branchScope = dataAcess.Presentation.BranchRecordScreen.Use(this, includeBranchColumns: true);
            using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
            string query=@"select a.id as [الرقم], ac.accountName as [حساب الامانات], m.materialName as [المادة],
                    s.quantity as [الكمية], a.percents as [نسبة الفائدة], s.thedate as [التاريخ],
                    a.notes as [ملاحظات], u.userName as [المستخدم], s.EnterTime as [وقت الادخال],
                    a.storeEntryID, s.accountID, s.materialID
                from tblIncomAmanat a join tblAmanatStore s on a.storeEntryID=s.id
                join tblMaterials m on s.materialID=m.id join " + AccountVisibility.ReportSource("dbo.tblAccounts","ac","ID") + @" on s.accountID=ac.id
                join tblUsers u on s.userID=u.id";
            string filter = storeId > 0 ? " where s.id=" + storeId.ToString(CultureInfo.InvariantCulture)
                : ByDate ? " where " + ReportDateRange.Day(view.FilterDate.Value).Predicate("s.thedate") : "";
            var table=Requests.getData(query+filter);
            if(HasError(table)) return;
            if (storeId == 0)
                view.Ledger.ItemsSource = new ObservableCollection<IncomeRecord>(table.AsEnumerable().Select(row => new IncomeRecord(row)));
            else
            {
                if (table.Rows.Count != 1) throw new InvalidOperationException("تم الحفظ وتعذر عرض السند. حدّث السجلات لعرضه.");
                var saved = new IncomeRecord(table.Rows[0]);
                if (!(view.Ledger.ItemsSource is ObservableCollection<IncomeRecord> records))
                    view.Ledger.ItemsSource = records = new ObservableCollection<IncomeRecord>();
                var previous = records.FirstOrDefault(row => row.StoreId == storeId);
                if (previous != null) records.Remove(previous);
                records.Add(saved);
                view.Ledger.ScrollIntoView(saved);
            }
            ResetEntry();
        }

        private void ResetEntry()
        {
            view.Ledger.SelectedItem=null;
            view.FilterDateBorder.Visibility=ByDate ? Visibility.Visible : Visibility.Hidden;
            view.Material.SelectedIndex=view.Material.Items.Count>0 ? 0 : -1;
            view.Quantity.SetNumber(null);
            view.Percent.SetNumber(0);
            view.Notes.Clear();
            view.Account.Choose(null);
            view.EntryDate.Value=ByDate ? view.FilterDate.Value : DateTime.Today;
            view.Feedback.Text="";
            ApplyAvailability();
        }

        private void SelectRecord()
        {
            var record=CurrentRecord;
            ApplyAvailability();
            if(record==null) return;
            view.Material.SelectedValue=record.MaterialId;
            view.Account.SelectId(record.AccountId);
            view.Quantity.SetNumber(record.Quantity);
            view.Percent.SetNumber(record.Percent);
            view.Notes.Text=record.Note;
            view.EntryDate.Value=record.Date;
            view.Feedback.Text="";
        }

        private void UpdateInterest()
        {
            bool valid=view.Quantity.TryNumber(out var quantity) && quantity>0;
            view.Interest.Text=valid && view.Percent.TryNumber(out var percent) && percent>0 && percent<=100
                ? "كمية الفائدة باللتر  "+DisplayNumbers.Format(quantity*(percent/100m)) : "";
        }

        private bool Fail(string text,UIElement editor)
        {
            view.Feedback.Text=text;
            dataAcess.Presentation.NativeInputState.Focus(editor);
            return false;
        }

        private bool ReadValues(out decimal quantity,out decimal percent)
        {
            quantity=percent=0;
            if(!view.EntryDate.TryCommit()) return Fail("أدخل تاريخاً صحيحاً.",view.EntryDate);
            if(view.Material.SelectedValue==null) return Fail("اختر المادة.",view.Material);
            if(!view.Quantity.TryNumber(out quantity) || quantity<=0) return Fail("أدخل كمية باللتر أكبر من صفر.",view.Quantity);
            if(view.Account.SelectedAccount==null) return Fail("اختر حساب الأمانات من النتائج.",view.Account.Editor);
            if(view.Percent.Text.Trim()!="" && (!view.Percent.TryNumber(out percent) || percent<0 || percent>100))
                return Fail("أدخل نسبة من 0 إلى 100.",view.Percent);
            return true;
        }

        private bool CheckLast(IncomeRecord record,long accountId,long materialId)
        {
            string query=string.Format(CultureInfo.InvariantCulture,
                "select top 1 id from tblAmanatStore where id>{0} and ((accountID={1} and materialID={2}) or (accountID={3} and materialID={4}))",
                record.StoreId,record.AccountId,record.MaterialId,accountId,materialId);
            var later=Requests.getData(query);
            if(HasError(later)) return false;
            if(later.Rows.Count==0) return true;
            msg.infMsg("لايمكنك حذف او تعديل عملية قد تمت اضافة عمليات بيع من بعدها");
            return false;
        }

        private void SaveRecord(bool editing)
        {
            if (!dataAcess.BranchPermissions.Check(this, editing ? "Edit" : "Add")) return;
            var record=CurrentRecord;
            if(editing && record==null || !ReadValues(out var quantity,out var percent)) return;
            long accountId=view.Account.SelectedAccount.Id, materialId=(long)view.Material.SelectedValue;
            if(editing && (!msg.questionMsg("هل ترغب في تعديل السجل المحدد؟") || !CheckLast(record,accountId,materialId))) return;
            if (!dataAcess.TransactionDate.Confirm(this, view.EntryDate.Value, editing ? record?.Date : null)) return;
            var date=dataTypes.dataBaseDateFormat(view.EntryDate.Value);
            var note=view.Notes.Text.Trim().Replace("'","''");
            var query=editing ? FormattableString.Invariant($@"set @storeEntryID={record.StoreId};
                  update tblAmanatStore set accountID={accountId},materialID={materialId},quantity={quantity},
                  thedate={date},userID={clsSettings.userID} where id=@storeEntryID;
                  update tblIncomAmanat set notes=N'{note}',percents={percent} where storeEntryID=@storeEntryID;")
                : FormattableString.Invariant($@"insert into tblAmanatStore (materialID,quantity,accountID,thedate,userID,EnterTime) values({materialId},{quantity},{accountId},{date},{clsSettings.userID},'{BusinessDate.SqlTimestamp(DateTime.Now)}');
                  set @storeEntryID=scope_identity();
                  insert into tblIncomAmanat (storeEntryID,percents,notes) values(@storeEntryID,{percent},N'{note}');");
            try
            {
                long storeId = AmanatPosting.Save(query);
                if(editing) msg.infMsg();
                ShowLedger(storeId);
            }
            catch (Exception ex) { msg.errorMsg(ex.Message); }
        }

        private void DeleteRecord()
        {
            if (!dataAcess.BranchPermissions.Check(this, "Delete")) return;
            var record=CurrentRecord;
            if(record!=null && CheckLast(record,record.AccountId,record.MaterialId) &&
                Requests.deleteWithParam("tblAmanatStore",new[]{"id"},new[]{record.StoreId.ToString(CultureInfo.InvariantCulture)}))
            {
                (view.Ledger.ItemsSource as ObservableCollection<IncomeRecord>)?.Remove(record);
                ResetEntry();
            }
        }

        private void PrintIncome()
        {
            if (!dataAcess.BranchPermissions.Check(this, "Print")) return;
            var r=CurrentRecord;
            if(r==null) return;
            var values=new[]{r.Id.ToString(),r.Account,r.Material,r.QuantityText,r.PercentText,r.DateText,r.Note,r.User,r.RawTime};
            using(var preview=new dataAcess.Reports.frmShowReport("سند استلام كمية أمانات",values.Select((v,i)=>new ReportParameter("Value"+i,v)).ToArray()))
            {
                preview.Text="معاينة سند استلام كمية أمانات";
                preview.reportViewer1.LocalReport.ReportEmbeddedResource="Station_System.Reports.AmanatIncome.rdlc";
                preview.ShowDialog(this);
            }
        }
    }
}
