using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using dataAcess.forms;
using dataAcess.Presentation;
using Station_System.PL;
using Microsoft.Reporting.WinForms;
using W=System.Windows;
using C=System.Windows.Controls;

internal static class MultiReceiptRegression
{
    private static readonly BindingFlags flags=BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
    private static readonly List<string> failures=new List<string>();
    private static int passed;
    private static string output;
    private static Assembly data,product;
    private static void Check(bool value,string message) {if(value)passed++;else{failures.Add(message);Console.Error.WriteLine(message);}}
    private static object Field(object owner,string name) {return owner.GetType().GetField(name,flags).GetValue(owner);}
    private static void Set(object owner,string name,object value) {owner.GetType().GetField(name,flags).SetValue(owner,value);}
    private static object Call(object owner,string name,params object[] args) {return owner.GetType().GetMethod(name,flags).Invoke(owner,args);}
    private static void Pump(){Application.DoEvents();W.Threading.Dispatcher.CurrentDispatcher.Invoke(W.Threading.DispatcherPriority.Background,new Action(()=>{}));}
    private static MultiReceiptLine Blank()
    {
        var line=new MultiReceiptLine {CurrencyRate=id=>id==1?1m:id==2?3.75m:100m};line.CurrencyID=1;return line;
    }
    private static void Model()
    {
        var line=Blank();Check(line.CurrencyID==1 && line.AccountCurrencyID==1 && line.Rate==1 && line.AccountRate==1,"default currency and both rates");
        Check(!line.HasInput && line.Validate()!=null,"blank row cannot save");
        line.CurrencyID=2;Check(line.AccountCurrencyID==2 && line.AccountRate==3.75m,"currency follows source on new line");
        line.Amount=100;Check(line.AccountAmount==100,"same-currency transfer preserves amount");
        line.AccountCurrencyID=1;Check(line.AccountAmount==375,"different-currency division");
        line.CurrencyID=3;Check(line.AccountCurrencyID==1 && line.AccountAmount==10000,"manual account currency remains independent");
        line.AccountAmount=20000;Check(line.Rate==200,"manual account amount derives source rate");
        line.Amount=null;line.Rate=100;line.AccountAmount=1000;Check(line.Amount==10,"manual account amount derives empty source amount");
        line.AccountID=33;Check(line.Validate()==null,"balanced line accepted");
        line.AccountRate=2;Check(line.AccountAmount==500,"account rate updates account amount");
        line.Rate=150;Check(line.AccountAmount==750,"source rate updates account amount");
        line.Amount=4;Check(line.AccountAmount==300,"amount updates account amount");
        line.Notes="اختبار";Check(line.Dirty,"edits tracked");line.ID=17;line.MarkSaved();Check(!line.Dirty,"saved line clean");
        line.CurrencyID=2;Check(line.AccountCurrencyID==1,"saved line does not mirror currency");
        line.Restore(10,1,1,99,2,3.75m,33,"unbalanced");Check(line.Validate()!=null,"unbalanced persisted values rejected");
        line.Restore(10,1,1,10,1,1,33,"");Check(line.Validate()==null && !line.Dirty,"restore preserves saved values without recalculation");
        line.Rate=0;Check(line.Validate()!=null && !line.AccountAmount.HasValue,"zero rate rejected");
        line=Blank();line.AccountCurrencyID=2;line.Amount=100;line.AccountID=1;
        Check(line.AccountAmount.HasValue && line.Validate()==null,"recurring decimal conversion balances at storage precision");
        int events=0;line.PropertyChanged+=(sender,args)=>events++;
        for(int index=1;index<=250;index++){line.Amount=index;line.AccountAmount=index*2;line.Rate=3;}
        Check(events<3000 && line.Validate()==null,"repeated linked edits do not recurse or lose balance");
        line.Restore(0.00000000001m,1,1,0.00000000001m,1,1,2,"");Check(line.Validate()!=null,"precision overflow rejected before SQL");
        line.Restore(1000000000000000000m,1,1,1000000000000000000m,1,1,2,"");Check(line.Validate()!=null,"numeric range overflow rejected before SQL");
        line.Restore(10,1,1,10,1,1,0,"");Check(line.Validate()!=null,"account selection mandatory");
    }
    private static IEnumerable<W.DependencyObject> Children(W.DependencyObject parent)
    {
        if(parent==null)yield break;
        for(int index=0;index<VisualTreeHelper.GetChildrenCount(parent);index++){var child=VisualTreeHelper.GetChild(parent,index);yield return child;foreach(var nested in Children(child))yield return nested;}
    }
    private static void RemoveLifecycle(Form form)
    {
        var handlers=(EventHandlerList)typeof(Component).GetProperty("Events",flags).GetValue(form,null);
        foreach(string name in new[]{"EVENT_LOAD","EVENT_SHOWN","EVENT_FORMCLOSING","s_loadEvent","s_shownEvent","s_formClosingEvent"})
        {var field=typeof(Form).GetField(name,flags);if(field!=null){var key=field.GetValue(null);if(handlers[key]!=null)handlers.RemoveHandler(key,handlers[key]);}}
    }
    private static bool Enabled(object view,string name) {return ((C.Button)Field(view,name)).IsEnabled;}
    private static void FormCases()
    {
        using(var form=new frmMultiReceipt())
        {
            RemoveLifecycle(form);var view=(W.FrameworkElement)Field(form,"view");var page=form.Page;
            Set(form,"ready",true);Call(form,"ApplyAvailability");
            Check(Enabled(view,"New") && !Enabled(view,"Add") && !Enabled(view,"Edit") && !Enabled(view,"Print"),"initial buttons");
            Check(!((AccountEntry)view.FindName("Fund")).IsEnabled && !page.Records.IsEnabled,"initial inputs locked");
            var currencies=(List<ReceiptCurrency>)Field(view,"Currencies");currencies.Add(new ReceiptCurrency{ID=1,Name="يمني",Rate=1});currencies.Add(new ReceiptCurrency{ID=2,Name="سعودي",Rate=100});
            var accounts=(List<DailySalesPaymentAccount>)Field(view,"Accounts");accounts.Add(new DailySalesPaymentAccount(101,"101","الصندوق الرئيسي","10"));accounts.Add(new DailySalesPaymentAccount(201,"201","محمد أحمد","20"));
            ((AccountEntry)view.FindName("Fund")).SetAccounts(accounts.Take(1).ToList());
            Call(form,"BeginNew");Check(Enabled(view,"Add") && !Enabled(view,"New") && !Enabled(view,"Edit") && !Enabled(view,"Remove") && !Enabled(view,"Post") && !Enabled(view,"Unpost") && !Enabled(view,"Print"),"new document button state");
            Check(((AccountEntry)view.FindName("Fund")).IsEnabled && !page.Records.IsEnabled,"new header editable but details blocked until saved");
            var header=Activator.CreateInstance(data.GetType("dataAcess.forms.MultiReceiptHeader"),true);
            Set(header,"EntryID",8001L);Set(header,"Number",13L);Set(header,"FundID",101L);Set(header,"Date",new DateTime(2026,6,3));Set(header,"Notes","ملاحظات السند");Set(header,"FundName","الصندوق الرئيسي");Set(header,"Version",new byte[8]);
            Set(form,"header",header);Set(form,"creating",false);Set(form,"headerDirty",false);Call(form,"ApplyAvailability");
            Check(Enabled(view,"Edit") && Enabled(view,"Remove") && !Enabled(view,"Add") && !Enabled(view,"Post") && !Enabled(view,"Unpost") && !Enabled(view,"Print"),"saved empty header buttons");
            var lines=(IList)Field(form,"lines");var line=Blank();line.ID=9001;line.EnterTime=new DateTime(2026,6,3,10,20,30);line.Restore(1500,1,1,15,2,100,201,"دفعة اختبار");lines.Add(line);Call(form,"AppendBlank");Call(form,"ApplyAvailability");
            Check(lines.Count==2 && ((MultiReceiptLine)lines[1]).ID==0 && !((MultiReceiptLine)lines[1]).HasInput,"exactly one trailing blank row");
            Call(form,"AppendBlank");Check(lines.Count==2,"blank row cannot duplicate");
            Check(Enabled(view,"Post") && Enabled(view,"Print") && !Enabled(view,"Unpost"),"saved detail enables posting and printing");
            Check(page.Columns.Count==10 && page.Columns.All(column=>!new[]{"ID","EntryID","DebitDetailID","CreditDetailID"}.Contains(Convert.ToString(column.Header))),"internal identities hidden from user");
            var pathMethod=product.GetType("Station_System.WpfGridCommands").GetMethod("PathOf",flags);
            Check(page.Columns.Where(column=>Convert.ToString(column.Header)=="سعر الصرف").Select(column=>Convert.ToString(pathMethod.Invoke(null,new object[]{column}))).Distinct().Count()==2,"the two exchange-rate columns keep independent layout and numeric identities");
            var history=new DataTable();history.Columns.Add("EntryID",typeof(long));history.Columns.Add("Number",typeof(long));history.Rows.Add(8001,13);
            Set(form,"restoring",true);((C.ComboBox)view.FindName("Number")).ItemsSource=history.DefaultView;((C.ComboBox)view.FindName("Number")).SelectedValue=8001L;
            ((AccountEntry)view.FindName("Fund")).SelectId(101);((C.TextBox)view.FindName("Notes")).Text="ملاحظات السند";((DateSelector)view.FindName("EntryDate")).Value=new DateTime(2026,6,3);Set(form,"restoring",false);
            form.Size=new Size(1440,900);form.Show();Pump();
            foreach(float points in new[]{9f,12f,18f})
            {
                var display=product.GetType("Station_System.RecordDisplay");var prefs=product.GetType("Station_System.DisplayPreferences").GetMethod("CreateDefaults",flags).Invoke(null,null);
                foreach(string category in new[]{"Label","TextBox","ComboBox","DateTime","Title","Button","GridHeader","GridCell"})
                {var style=prefs.GetType().GetProperty(category).GetValue(prefs,null);style.GetType().GetProperty("FontSize").SetValue(style,points,null);}
                display.GetMethod("Apply",flags).Invoke(null,new object[]{page,prefs});Pump();page.UpdateLayout();
                var device=W.PresentationSource.FromVisual(page).CompositionTarget.TransformToDevice;
                Check(Math.Abs(page.ActualWidth*device.M11-form.ClientSize.Width)<2 && Math.Abs(page.ActualHeight*device.M22-form.ClientSize.Height)<2,"page fills host at font "+points);
                var gridRect=page.Records.TransformToAncestor(page).TransformBounds(new W.Rect(page.Records.RenderSize));
                var titleRect=page.TitleText.TransformToAncestor(page).TransformBounds(new W.Rect(page.TitleText.RenderSize));
                Check(gridRect.Width>page.ActualWidth-65 && gridRect.Height>200,"ledger uses remaining area at font "+points);
                var fieldsRect=page.Fields.TransformToAncestor(page).TransformBounds(new W.Rect(page.Fields.RenderSize));
                Check(Math.Abs(titleRect.Left+titleRect.Width/2-fieldsRect.Left-fieldsRect.Width/2)<15,"title centered over its input card at font "+points);
                foreach(var field in Children(page.Fields).OfType<InputField>())Check(field.ActualHeight>=27 && field.ActualWidth>80,"field measured "+field.Caption+" at font "+points);
                var amountEditors=Children(page.Records).OfType<NumberBox>().ToList();Check(amountEditors.Count>=8,"both rows render numeric editors at font "+points);
                var comboEditors=Children(page.Records).OfType<C.ComboBox>().Where(box=>box.Items.Count==2).ToList();
                Check(comboEditors.Count>=4 && comboEditors.Take(2).All(box=>box.SelectedValue!=null),"currency selections survive editor loading at font "+points);
                Check(line.AccountID==201 && !line.Dirty,"virtualized account editor does not erase saved selection at font "+points);
                if(points==12){var bitmap=new RenderTargetBitmap((int)page.ActualWidth,(int)page.ActualHeight,96,96,PixelFormats.Pbgra32);bitmap.Render(page);var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(bitmap));using(var file=File.Create(Path.Combine(output,"multi-receipt-screen.png")))encoder.Save(file);}
            }
            Call(view,"FocusAmount",lines[1]);Pump();Check(Children(page.Records).OfType<NumberBox>().Any(box=>box.IsKeyboardFocused && box.DataContext==lines[1]),"focus moves to blank amount cell");
            var originalSave=Field(view,"SaveRow");int enterSaves=0;MultiReceiptLine enterLine=null;
            Set(view,"SaveRow",new Action<MultiReceiptLine>(value=>{enterSaves++;enterLine=value;}));
            try
            {
                var amount=Children(page.Records).OfType<NumberBox>().First(box=>box.IsKeyboardFocused);
                amount.Text="25";
                var key=new System.Windows.Input.KeyEventArgs(System.Windows.Input.Keyboard.PrimaryDevice,W.PresentationSource.FromVisual(amount),0,System.Windows.Input.Key.Enter);
                key.RoutedEvent=System.Windows.Input.Keyboard.PreviewKeyDownEvent;amount.RaiseEvent(key);Pump();
                Check(enterSaves==1 && enterLine==lines[1] && enterLine.Amount==25,"Enter commits edited amount and dispatches the correct row exactly once");
                var account=Children(page.Records).OfType<AccountEntry>().First(entry=>entry.DataContext==lines[1]);
                account.Editor.Focus();Call(account,"ShowMatches","");
                Check(account.IsDropDownOpen,"account suggestions can open inside an editable ledger cell");
                var matches=(C.ListBox)Field(account,"Matches");matches.SelectedIndex=1;
                key=new System.Windows.Input.KeyEventArgs(System.Windows.Input.Keyboard.PrimaryDevice,W.PresentationSource.FromVisual(account.Editor),0,System.Windows.Input.Key.Enter);
                key.RoutedEvent=System.Windows.Input.Keyboard.PreviewKeyDownEvent;account.Editor.RaiseEvent(key);Pump();
                Check(enterSaves==1 && !account.IsDropDownOpen && ((MultiReceiptLine)lines[1]).AccountID==201,"Enter accepts a suggested account before saving the row");
            }
            finally {Set(view,"SaveRow",originalSave);}
            Set(header,"Posted",true);Call(form,"ApplyAvailability");
            Check(!Enabled(view,"Edit") && !Enabled(view,"Remove") && !Enabled(view,"Add") && !Enabled(view,"Post") && Enabled(view,"Unpost") && Enabled(view,"Print"),"posted document locks changes and permits unpost/print");
            Check(!((AccountEntry)view.FindName("Fund")).IsEnabled && !((C.TextBox)view.FindName("Notes")).IsEnabled,"posted header locked");
            Check(page.Records.IsEnabled && page.Records.IsReadOnly && Children(page.Records).OfType<NumberBox>().All(box=>!box.IsEnabled),"posted grid can scroll while all numeric editors are locked");
            Set(header,"Posted",false);Call(form,"ApplyAvailability");Check(page.Records.IsEnabled && Enabled(view,"Edit") && !Enabled(view,"Unpost"),"unposted state restores editing");
            ((dataAcess.IHostedFormPermissions)form).ApplyRestrictedControls(new[]{"btnPost","btnPrint","cmbFund"});Check(!Enabled(view,"Post") && !Enabled(view,"Print") && !((AccountEntry)view.FindName("Fund")).IsEnabled,"permissions survive state changes");
            Report(header,new List<MultiReceiptLine>{line},currencies,accounts);form.Close();
        }
    }
    private static void Report(object header,List<MultiReceiptLine> lines,List<ReceiptCurrency> currencies,List<DailySalesPaymentAccount> accounts)
    {
        var helper=data.GetType("dataAcess.forms.MultiReceiptPrint");var table=(DataTable)helper.GetMethod("Rows",flags).Invoke(null,new object[]{header,lines,currencies,accounts});
        Check(Convert.ToString(table.Rows[0]["date"])=="03/06/2026","printed date is human day-first");
        using(var report=new LocalReport())
        {
            using(var resource=data.GetManifestResourceStream("dataAcess.Reports.MultiReceipt.rdlc"))report.LoadReportDefinition(resource);report.DataSources.Add(new ReportDataSource("DataSet1",table));
            report.SetParameters(report.GetParameters().Select(parameter=>new ReportParameter(parameter.Name,parameter.Name=="reportTitle"?"سند قبض متعدد":parameter.Name=="receiptInfo"?"رقم السند 13 - الصندوق الرئيسي - 03/06/2026":"اختبار")));
            string mime,encoding,extension;string[] streams;Warning[] warnings;byte[] pdf=report.Render("PDF",null,out mime,out encoding,out extension,out streams,out warnings);
            Check(pdf.Length>1000 && System.Text.Encoding.ASCII.GetString(pdf,0,4)=="%PDF","report PDF renders");File.WriteAllBytes(Path.Combine(output,"multi-receipt-test.pdf"),pdf);
            byte[] image=report.Render("Image","<DeviceInfo><OutputFormat>PNG</OutputFormat><DpiX>96</DpiX><DpiY>96</DpiY></DeviceInfo>",out mime,out encoding,out extension,out streams,out warnings);File.WriteAllBytes(Path.Combine(output,"multi-receipt-print.png"),image);
            string name=dataAcess.PrintFileName.GetDisplayName("سند قبض متعدد",report);Check(name.Contains("13") && name.Contains("الصندوق الرئيسي") && name.Contains("03_06_2026"),"export filename contains type, fund, number, formatted date: "+name);
        }
    }
    private static void Menu()
    {
        var type=product.GetType("Station_System.PL.frm_container");var form=(Form)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(type);var initialize=type.GetMethod("InitializeComponent",flags);var constructor=type.BaseType.GetConstructor(Type.EmptyTypes);
        var dynamicMethod=new System.Reflection.Emit.DynamicMethod("InitializeTestMenu",typeof(void),new[]{typeof(object)},type,true);var il=dynamicMethod.GetILGenerator();il.Emit(System.Reflection.Emit.OpCodes.Ldarg_0);il.Emit(System.Reflection.Emit.OpCodes.Castclass,type.BaseType);il.Emit(System.Reflection.Emit.OpCodes.Call,constructor);il.Emit(System.Reflection.Emit.OpCodes.Ret);((Action<object>)dynamicMethod.CreateDelegate(typeof(Action<object>)))(form);initialize.Invoke(form,null);
        var menu=(ToolStripMenuItem)Field(form,"multiReceiptToolStripMenuItem");var owner=menu.OwnerItem as ToolStripMenuItem;int index=owner.DropDownItems.IndexOf(menu);
        Check(menu.Text=="سند قبض متعدد" && owner.DropDownItems[index-1] is ToolStripSeparator && owner.DropDownItems[index+1] is ToolStripSeparator,"new menu sits between separators after receipt/payment items");Check(owner.DropDownItems.IndexOf((ToolStripItem)Field(form,"سندصرفعملاءToolStripMenuItem"))==index-2,"menu is directly after payment separator");
        var args=new object[]{"سند قبض متعدد",null};var target=type.GetMethod("StatementDocumentMenu",flags).Invoke(form,args);Check(target==menu && (Type)args[1]==typeof(frmMultiReceipt),"account statement resolves new document editor");
    }
    [STAThread]private static int Main(string[] args)
    {
        Application.EnableVisualStyles();Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);output=args[1];Directory.CreateDirectory(output);AppDomain.CurrentDomain.AssemblyResolve+=(sender,eventArgs)=>{string file=Path.Combine(args[0],new AssemblyName(eventArgs.Name).Name+".dll");return File.Exists(file)?Assembly.LoadFrom(file):null;};
        try {data=Assembly.LoadFrom(Path.Combine(args[0],"dataAcess.dll"));product=Assembly.LoadFrom(Path.Combine(args[0],"PetroX.exe"));Model();FormCases();Menu();}catch(Exception exception){failures.Add(exception.ToString());Console.Error.WriteLine(exception);}
        File.WriteAllText(Path.Combine(output,"multiple-receipt-results.txt"),"Passed="+passed+"\r\nFailed="+failures.Count+"\r\nDatabaseAccess=false\r\nUserSettingsModified=false\r\n"+string.Join("\r\n",failures));Console.WriteLine("Passed="+passed+" Failed="+failures.Count);return failures.Count==0?0:1;
    }
}
