using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Linq;
using System.Windows.Controls.Primitives;
using dataAcess.Presentation;
using Station_System.PL;
using Forms=System.Windows.Forms;

internal static class EntryFieldPinRegression
{
    private const BindingFlags All=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static;
    private static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
    private static Forms.Control Find(Forms.Form f,string name){return f.Controls.Find(name,true).Single();}
    private static void Show(Forms.Form f,Action<Forms.Form> apply)
    {
        typeof(DisplayRegression).GetMethod("SuppressDatabaseDisplayEvents",All).Invoke(null,new object[]{f});
        f.ShowInTaskbar=false;f.Opacity=0;apply(f);f.Show();Forms.Application.DoEvents();
    }
    private static DataTable Accounts()
    {
        var accounts=new DataTable();
        accounts.Columns.Add("id",typeof(long));accounts.Columns.Add("accountName");
        accounts.Rows.Add(7L,"الحساب الأول");accounts.Rows.Add(9L,"الحساب الثاني");return accounts;
    }
    private static void Native(Action<Forms.Form> apply)
    {
        var type=typeof(dataAcess.forms.frmBuyCurrencies);
        using(var f=(Forms.Form)typeof(DisplayRegression).GetMethod("DesignerType",All).Invoke(null,new object[]{type}))
        {
            Show(f,apply);
            var account=(Forms.ComboBox)Find(f,"cmbAccount");var date=(Forms.DateTimePicker)Find(f,"dtpDate");
            var note=(Forms.TextBox)Find(f,"txtNote");
            var list=Accounts();account.DisplayMember="accountName";account.ValueMember="id";account.DataSource=list;
            var pin=(Forms.CheckBox)Find(f,"pin_cmbAccount");var day=(Forms.CheckBox)Find(f,"pin_dtpDate");
            Check(f.Controls.Find("pin_dtpShow",true).Length==0 && f.Controls.Find("pin_cmbCurrencies",true).Length==0,"native filter or currency was pinnable");
            Check(pin.Visible && pin.Width>=16 && !pin.Bounds.IntersectsWith(account.Bounds) && !day.Bounds.IntersectsWith(date.Bounds),"pin overlaps its editor");
            account.SelectedIndex=-1;pin.Checked=true;
            account.SelectedValue=9L;note.Text="ملاحظة تجريبية";type.GetMethod("clear",All).Invoke(f,null);
            Check(Equals(account.SelectedValue,9L) && note.Text=="","pin from empty / ordinary reset");
            date.Value=new DateTime(2024,4,11);day.Checked=true;date.Value=date.Value.AddDays(2);
            using(EntryFieldPins.Preserve(f))
            {
                date.Value=DateTime.Today;
                var reordered=list.Clone();reordered.ImportRow(list.Rows[1]);reordered.ImportRow(list.Rows[0]);account.DataSource=reordered;
                account.SelectedValue=7L;
            }
            Check(Equals(account.SelectedValue,9L) && date.Value==new DateTime(2024,4,13),"stable id or manually revised date lost on refresh");
            account.SelectedValue=7L;type.GetMethod("clear",All).Invoke(f,null);Check(Equals(account.SelectedValue,7L),"changed pinned account lost");
            using(EntryFieldPins.Preserve(f))
            {
                var newKeys=new DataTable();newKeys.Columns.Add("id",typeof(string));newKeys.Columns.Add("accountName");
                newKeys.Rows.Add("9","الثاني");newKeys.Rows.Add("7","الأول");account.DataSource=newKeys;
            }
            Check(Equals(account.SelectedValue,"7"),"account lost after rebinding the same IDs as text");
            using(EntryFieldPins.Preserve(f)){var reduced=list.Copy();reduced.Rows.RemoveAt(0);account.DataSource=reduced;}
            Check(account.SelectedIndex==-1,"missing account silently replaced by a different account");
            pin.Checked=false;day.Checked=false;account.SelectedValue=9L;type.GetMethod("clear",All).Invoke(f,null);
            Check(account.SelectedIndex==-1,"unpin did not restore normal clearing");
            var late=new Forms.ComboBox {Name="lateChoice"};
            var container=new Forms.Panel();f.Controls.Add(container);container.Controls.Add(late);
            Forms.Application.DoEvents();late.DisplayMember="accountName";late.ValueMember="id";late.DataSource=list.Copy();
            Check(container.Controls.Find("pin_lateChoice",true).Length==1,"account selector added after screen opened");
        }
    }

    private static void LegacyReceipt(Action<Forms.Form> apply)
    {
        var product=(Assembly)typeof(DisplayRegression).GetField("product",All).GetValue(null);
        var type=product.GetType("Station_System.PL.frm_RecivingFound",true);
        using(var f=(Forms.Form)typeof(DisplayRegression).GetMethod("DesignerType",All).Invoke(null,new object[]{type}))
        {
            Show(f,apply);
            foreach(string name in new[]{"cmb_show","cmb_from_account","cmb_to_account"})
            {
                var box=(Forms.ComboBox)Find(f,name);
                box.ValueMember="id";box.DisplayMember=name=="cmb_show"?"id":"accountName";box.DataSource=Accounts();
            }
            var from=(Forms.ComboBox)Find(f,"cmb_from_account");var to=(Forms.ComboBox)Find(f,"cmb_to_account");
            from.SelectedValue=7L;to.SelectedValue=9L;
            ((Forms.CheckBox)Find(f,"pin_cmb_from_account")).Checked=true;
            ((Forms.CheckBox)Find(f,"pin_cmb_to_account")).Checked=true;
            Find(f,"txt_notes").Text="اختبار";type.GetMethod("clrar",All).Invoke(f,null);
            Check(Equals(from.SelectedValue,7L) && Equals(to.SelectedValue,9L) && Find(f,"txt_notes").Text=="","legacy receipt reset");
            Check(Find(f,"txt_from_acco_id").Text=="7" && Find(f,"txt_to_acco_id").Text=="9","voucher posting IDs did not match the pinned accounts");
        }
    }
    private static void Click(InputField field)
    {
        field.ApplyTemplate();var button=(ToggleButton)field.Template.FindName("Pin",field);
        Check(button.IsVisible,"hosted pin not visible");
        typeof(ToggleButton).GetMethod("OnClick",All).Invoke(button,null);
    }
    private static void Hosted(Action<Forms.Form> apply)
    {
        using(var f=new dataAcess.forms.frmRecivingFound())
        {
            Show(f,apply);var t=f.GetType();var view=t.GetField("view",All).GetValue(f);
            Func<string,object> part=name=>view.GetType().GetField(name,All).GetValue(view);
            var account=(AccountEntry)part("Account");var fund=(AccountEntry)part("Fund");
            var entry=(DateSelector)part("EntryDate");var note=(System.Windows.Controls.TextBox)part("Notes");
            var filter=(RecordFilter)part("Filter");var amount=(NumberBox)part("Amount");
            var a=(InputField)account.Parent;var d=(InputField)entry.Parent;
            Check(a.CanPin && d.CanPin && !((InputField)amount.Parent).CanPin && !(filter.Date.Parent is InputField),"hosted eligibility");
            var options=new List<DailySalesPaymentAccount>{new DailySalesPaymentAccount(7,"301","الأول","3"),new DailySalesPaymentAccount(9,"302","الثاني","3")};
            account.SetAccounts(options);fund.SetAccounts(options);Click(a);Click(d);
            Check(a.IsPinned && d.IsPinned,"hosted toggle binding");
            account.SelectId(7);account.SelectId(9);entry.Value=new DateTime(2024,5,10);note.Text="قبل التفريغ";
            t.GetMethod("ShowRecords",All).Invoke(f,new object[]{new DataTable()});
            Check(account.SelectedAccount!=null && account.SelectedAccount.Id==9 && entry.Value==new DateTime(2024,5,10) && note.Text=="","real receipt reset");
            using(EntryFieldPins.Preserve(f)){account.SetAccounts(new List<DailySalesPaymentAccount>{new DailySalesPaymentAccount(9,"302","اسم جديد","3")});}
            Check(account.SelectedAccount!=null && account.SelectedAccount.Name=="اسم جديد","rebound account did not resolve by id");
            account.Editor.Text="نص";t.GetMethod("ShowRecords",All).Invoke(f,new object[]{new DataTable()});Check(account.SelectedAccount==null && account.Editor.Text=="نص","typed account query not retained");
            Click(a);Click(d);t.GetMethod("ShowRecords",All).Invoke(f,new object[]{new DataTable()});
            Check(account.Editor.Text=="" && entry.Value==filter.Date.Value,"hosted unpin");
        }
    }
    public static void Run(Action<Forms.Form> apply)
    {
        Native(apply);LegacyReceipt(apply);Hosted(apply);Console.WriteLine("PASS native, legacy voucher and hosted pins: late-bound, empty, changed, reordered, reset, posting IDs, missing accounts and unpin");
    }
}
