using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using System.Collections.Generic;

internal static class RecordFormsRegression
{
    private const BindingFlags Members=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static;
    private static IEnumerable<Control> All(Control root)
    {
        foreach(Control c in root.Controls)
        {
            yield return c;
            if(c is DataGridView || c is UpDownBase)continue;
            foreach(var child in All(c))yield return child;
        }
    }
    private static T Field<T>(Control c,string name){return (T)c.GetType().GetField(name,Members).GetValue(c);}
    private static void Check(bool passed,string text){if(!passed)throw new InvalidOperationException(text);}
    private static bool LocalVisible(Assembly product,Control control)
    { return (bool)product.GetType("Station_System.RecordFormLayout").GetMethod("LocalVisible",Members).Invoke(null,new object[]{control}); }
    private static void RaiseClick(object button)
    {
        Type buttonType=button.GetType();
        FieldInfo clickEventField=null;
        while(buttonType!=null && clickEventField==null)
        {
            clickEventField=buttonType.GetField("ClickEvent",BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static|BindingFlags.DeclaredOnly);
            buttonType=buttonType.BaseType;
        }
        if(clickEventField==null)throw new InvalidOperationException("The filter toggle has no WPF click event.");
        var routedEvent=clickEventField.GetValue(null);
        var raise=button.GetType().GetMethods(Members).Single(m=>m.Name=="RaiseEvent" && m.GetParameters().Length==1);
        var argsType=raise.GetParameters()[0].ParameterType;
        var args=Activator.CreateInstance(argsType,new[]{routedEvent});
        raise.Invoke(button,new[]{args});
    }

    private static void CheckDialogBounds(Form form, Control page)
    {
        var viewport = Field<Panel>(page,"viewport");
        var board = Field<Control>(page,"board");
        var card = Field<Rectangle>(page,"cardBounds");
        string name = form.GetType().Name;
        Check(!form.AutoScroll && !viewport.AutoScroll && !viewport.VerticalScroll.Visible && !viewport.HorizontalScroll.Visible,
            name+" still scrolls");
        Check(viewport.ClientSize == board.Size && viewport.AutoScrollPosition == Point.Empty,
            name+" clipped board "+board.Size+" inside "+viewport.ClientSize);
        Check(card.Top == page.ClientSize.Height-card.Bottom && Math.Abs(card.Left-(page.ClientSize.Width-card.Right))<=1,
            name+" has unused space around the card");
        Check(Screen.FromControl(form).WorkingArea.Size.Width >= form.Width && Screen.FromControl(form).WorkingArea.Size.Height >= form.Height,
            name+" exceeds the working area: "+form.Size);
        foreach(var control in All(board).Where(c=>c.Visible && (c is Label || c is ButtonBase || c is TextBoxBase ||
            c is ComboBox || c is DateTimePicker || c.GetType().Name=="ButtonX")))
        {
            Rectangle bounds = control.RectangleToScreen(control.ClientRectangle);
            for(Control p=control.Parent; p!=null; p=p.Parent)
                Check(p.RectangleToScreen(p.ClientRectangle).Contains(bounds),
                    name+"/"+control.Name+" clipped by "+p.GetType().Name+" "+bounds+" vs "+p.RectangleToScreen(p.ClientRectangle));
        }
    }

    private static void CheckDialogs(Assembly product, Assembly data, MethodInfo construct)
    {
        var factory = typeof(DisplayRegression);
        var display = product.GetType("Station_System.PetroXDisplay").GetMethod("Apply",Members);
        var defaults = factory.GetMethod("Defaults",Members);
        var current = factory.GetMethod("Current",Members);
        foreach(string id in new[]{"dataAcess.forms.frm_connectServer","dataAcess.forms.frmConnectDataBase",
            "Station_System.PL.newPassword","Station_System.PL.frm_ChangePassword","Station_System.Settings.frm_dataBaseName",
            "Station_System.Settings.frm_BackupData","Station_System.Settings.frm_RestoreData","Station_System.PL.frm_sendToEmail",
            "Station_System.PL.frm_addNewsBar","Station_System.PL.frm_ConfNotesMessagebox","Station_System.PL.frm_Sql",
            "dataAcess.forms.frmSettings","dataAcess.forms.frmActiveSys","Station_System.PL.frmDakhl",
            "Station_System.PL.frm_connectionMessage","Station_System.PL.messageBoxForm"})
        using(var form=(Form)construct.Invoke(null,new object[]{product.GetType(id)??data.GetType(id,true)}))
        {
            factory.GetMethod("SuppressDatabaseDisplayEvents",Members).Invoke(null,new object[]{form});
            form.ShowInTaskbar=false;
            form.Opacity=0;
            var acceptButton=form.AcceptButton;
            var cancelButton=form.CancelButton;
            Size initial=Size.Empty;
            var regular=defaults.Invoke(null,null);
            var large=defaults.Invoke(null,null);
            foreach(string category in new[]{"Title","Label","TextBox","ComboBox","DateTime","Button"})
            {
                var style=large.GetType().GetProperty(category).GetValue(large,null);
                style.GetType().GetProperty("FontSize").SetValue(style,18f,null);
            }
            foreach(var prefs in new[]{regular,large,regular})
            {
                current.Invoke(null,new[]{prefs});
                display.Invoke(null,new object[]{form});
                if(!form.Visible)form.Show();
                Application.DoEvents();
                var page=form.Controls.Find("recordFormSurface",true).Single();
                Check(form.AcceptButton==acceptButton && form.CancelButton==cancelButton,id+" lost its keyboard actions");
                CheckDialogBounds(form,page);
                if(initial.IsEmpty) initial=form.ClientSize;
                else if(prefs==regular)Check(form.ClientSize==initial,id+" did not shrink after font reset");
            }
            if(id.EndsWith("frmConnectDataBase"))
            {
                var actions=form.Controls.Find("tblButtons",true).Single();
                var progress=form.Controls.Find("circularProgress1",true).Single();
                actions.Visible=false;progress.Visible=true;
                Application.DoEvents();
                var accept=form.Controls.Find("button1",true).Single();
                Check(progress.Visible && !accept.Visible,
                    id+" did not switch the actions to progress: "+progress.Visible+"/"+accept.Visible);
                CheckDialogBounds(form,form.Controls.Find("recordFormSurface",true).Single());
                progress.Visible=false;
                Application.DoEvents();
                Check(form.ClientSize.Height<initial.Height,id+" retained the hidden action row");
                actions.Visible=true;
                Application.DoEvents();
                Check(form.ClientSize==initial && accept.Visible,id+" did not restore its actions");
            }
            if(id.EndsWith("frm_connectServer"))
            {
                var page=form.Controls.Find("recordFormSurface",true).Single();
                var board=Field<Control>(page,"board");
                var shortArea=new Size(1200,board.Height/2+10);
                var packed=(Size)board.GetType().GetMethod("MeasureDialog",Members).Invoke(board,new object[]{0,shortArea});
                Check(packed.Width<=shortArea.Width && packed.Height<=shortArea.Height && packed.Width>board.Width,
                    id+" did not reflow on a short display");
                board.Size=packed;
                var slots=board.Controls.Cast<Control>().Where(c=>c.Visible).ToArray();
                Check(slots.All(c=>board.ClientRectangle.Contains(c.Bounds) &&
                    slots.All(other=>other==c || !other.Bounds.IntersectsWith(c.Bounds))),id+" clipped or overlapped after reflow");
                page.PerformLayout();
            }
            Console.WriteLine("PASS fitted dialog "+id+" "+form.ClientSize);
        }

        var preferences=defaults.Invoke(null,null);
        current.Invoke(null,new[]{preferences});
        using(var modal=(Form)construct.Invoke(null,new object[]{data.GetType("dataAcess.forms.frm_connectServer",true)}))
        {
            factory.GetMethod("SuppressDatabaseDisplayEvents",Members).Invoke(null,new object[]{modal});
            modal.ShowInTaskbar=false;modal.Opacity=0;
            modal.Load+=delegate { display.Invoke(null,new object[]{modal}); };
            modal.Shown+=delegate { modal.BeginInvoke(new Action(delegate {
                CheckDialogBounds(modal,modal.Controls.Find("recordFormSurface",true).Single());
                modal.DialogResult=DialogResult.Cancel;
            })); };
            modal.ShowDialog();
            Console.WriteLine("PASS server geometry on the modal Load path");
        }
        using(var period=(Form)Activator.CreateInstance(product.GetType("Station_System.PL.DashboardPeriodDialog"),new object[]{null,false}))
        {
            period.Opacity=0;
            display.Invoke(null,new object[]{period});period.Show();
            var modes=(ComboBox)period.Controls.Find("periodKind",true).Single();
            foreach(int index in new[]{0,4,0})
            {
                modes.SelectedIndex=index;Application.DoEvents();
                CheckDialogBounds(period,period.Controls.Find("recordFormSurface",true).Single());
                Check(period.Controls.Find("periodFrom",true).Single().Visible==(index==4),"period range visibility");
            }
            Console.WriteLine("PASS fitted period dialog");
        }
        var buttonStyle=preferences.GetType().GetProperty("Button").GetValue(preferences,null);
        using(var tabbed=(Form)Activator.CreateInstance(product.GetType("Station_System.PL.DisplaySpacingDialog"),Members,null,
            new object[]{"الأزرار",buttonStyle,true},null))
        {
            tabbed.ShowInTaskbar=false;tabbed.Opacity=0;
            display.Invoke(null,new object[]{tabbed});
            tabbed.Show();
            var tabs=(TabControl)tabbed.Controls.Find("spacingTabs",true).Single();
            foreach(int index in new[]{0,1,0})
            {
                tabs.SelectedIndex=index;Application.DoEvents();
                CheckDialogBounds(tabbed,tabbed.Controls.Find("recordFormSurface",true).Single());
                foreach(var scroller in All(tabs.SelectedTab).OfType<ScrollableControl>().Where(c=>c.Visible))
                    Check(!scroller.HorizontalScroll.Visible && !scroller.VerticalScroll.Visible,"scrolling inside spacing tab");
            }
            Console.WriteLine("PASS fitted tabbed spacing dialog");
        }

        // The setup form overrides OnShown to probe SQL. Exercise the designer and layout only.
        foreach(string id in new[]{"dataAcess.forms.frmFirstSettings","forms.frm_databaseBackUp","Station_System.PL.frm_databaseBackUp"})
        using(var native=(Form)construct.Invoke(null,new object[]{product.GetType(id)??data.GetType(id,true)}))
        {
            display.Invoke(null,new object[]{native});
            var handle=native.Handle;
            native.PerformLayout();
            var canvas=native.Controls.Find("petroXDisplayContent",true).Single();
            Check(!native.AutoScroll && canvas.Bounds==native.ClientRectangle,id+" did not fit its native content");
            if(id.EndsWith("frmFirstSettings"))
            {
                var status=canvas.Controls.Find("databaseStatus",true).Single();
                var initial=native.ClientSize;
                status.Text="تم الاتصال بالخادم.";
                native.PerformLayout();
                Check(native.Height>initial.Height && status.Height>=status.Font.Height && canvas.ClientRectangle.Contains(canvas.Controls[0].Bounds),
                    "setup status was clipped");
                status.Text="";
                native.PerformLayout();
                Check(initial==native.ClientSize,"setup retained an empty status row");
            }
            Console.WriteLine("PASS fitted native dialog "+id+" "+native.ClientSize);
        }
    }

    private static void CheckMenuOpen(Assembly product, Assembly data, string bin, MethodInfo construct)
    {
        var display=product.GetType("Station_System.PetroXDisplay").GetMethod("Apply",Members);
        var refresh=product.GetType("Station_System.PL.PetroXMenuLayout").GetMethod("Refresh",Members,null,new[]{typeof(Control)},null);
        var tabsType=Assembly.LoadFrom(Path.Combine(bin,"special layout.dll")).GetType("special_layout.CustomTabControl",true);
        var open=tabsType.GetMethod("OpenForm");
        var suppress=typeof(DisplayRegression).GetMethod("SuppressDatabaseDisplayEvents",Members);
        using(var shell=new Form {IsMdiContainer=true,ShowInTaskbar=false,Opacity=0,ClientSize=new Size(1100,660)})
        using(var accounts=(Form)construct.Invoke(null,new object[]{product.GetType("Station_System.PL.frm_accounts",true)}))
        using(var spending=(Form)construct.Invoke(null,new object[]{data.GetType("dataAcess.forms.frmSpending",true)}))
        using(var accountItem=new ToolStripMenuItem("دليل الحسابات"))
        using(var spendingItem=new ToolStripMenuItem("سند صرف"))
        {
            var tabs=(Control)Activator.CreateInstance(tabsType);
            shell.Controls.Add(tabs);
            shell.Show();
            var grid=accounts.Controls.Find("dgv_accounts",true).Single();
            foreach(var form in new[]{accounts,spending})
            {
                suppress.Invoke(null,new object[]{form});
                form.WindowState=FormWindowState.Normal;
                display.Invoke(null,new object[]{form});
                open.Invoke(tabs,new object[]{shell,form==accounts?accountItem:spendingItem,form});
                Application.DoEvents();
                // Shell-wide refresh traverses both the selected and the previously opened pages.
                refresh.Invoke(null,new object[]{shell});
            }
            open.Invoke(tabs,new object[]{shell,accountItem,null});
            shell.ClientSize=new Size(920,560);
            display.Invoke(null,new object[]{tabs});
            Application.DoEvents();
            var page=accounts.Controls.Find("recordFormSurface",true).Single();
            var tree=accounts.Controls.Find("treeView1",true).Single();
            var button=accounts.Controls.Find("btn_add",true).Single();
            Check(accounts.Visible && page.Visible && tree.Visible && button.Visible,"account directory failed to reopen in its tab");
            var ledger=Field<Rectangle>(page,"ledgerBounds");
            var bounds=grid.Bounds;
            var previousLayout=accounts.Controls.Find("menuPageLayout",true).Single();
            refresh.Invoke(null,new object[]{previousLayout});
            Check(grid.Parent==page && ledger.Contains(bounds) && bounds.Width>ledger.Width*.95 && bounds.Height>30 &&
                grid.Bounds==bounds,"old menu layout moved the account grid");
            Check(spending.Controls.Find("voucherActions",true).Length==1,"spending page lost its command row");
            Console.WriteLine("PASS menu open, switch, refresh and reopen with account directory and voucher");
        }
    }
    [STAThread] private static int Main(string[] args)
    {
        try
        {
            string bin=Path.GetFullPath(args[0]);
            var product=Assembly.LoadFrom(Path.Combine(bin,"PetroX.exe"));
            var data=Assembly.LoadFrom(Path.Combine(bin,"dataAcess.dll"));
            var accountQuery=data.GetType("dataAcess.stringClass",true).GetMethod("getAccountsQuery",BindingFlags.Public|BindingFlags.Static);
            string branchQuery=(string)accountQuery.Invoke(null,new object[]{"1"});
            string invalidBranchQuery=(string)accountQuery.Invoke(null,new object[]{"1; DROP TABLE tblAccounts"});
            Check(branchQuery.Contains("sys.columns") && branchQuery.Contains("QUOTENAME(@BranchColumn)") &&
                branchQuery.Contains("IF @BranchColumn IS NOT NULL") && !invalidBranchQuery.Contains("DROP TABLE"),
                "branch account loading must tolerate missing or differently cased branch columns safely");
            var display=product.GetType("Station_System.PetroXDisplay");
            var factory=typeof(DisplayRegression);
            factory.GetField("product",Members).SetValue(null,product);
            factory.GetField("runtime",Members).SetValue(null,bin);
            var construct=factory.GetMethod("RegisteredForm",Members);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
            Application.EnableVisualStyles();
            CheckDialogs(product,data,construct);
            CheckMenuOpen(product,data,bin,construct);
            using(var login=(Form)construct.Invoke(null,new object[]{product.GetType("Station_System.PL.frm_login",true)}))
            {
                factory.GetMethod("SuppressDatabaseDisplayEvents",Members).Invoke(null,new object[]{login});
                login.ShowInTaskbar=false;
                login.Opacity=0;
                login.Show();
                Application.DoEvents();
                var originalSize=login.ClientSize;
                var original=All(login).ToDictionary(c=>c,c=>new {c.Bounds,c.Parent,c.Visible});
                display.GetMethod("Apply",Members).Invoke(null,new object[]{login});
                Application.DoEvents();
                Check(!All(login).Any(c=>c.Name=="recordFormSurface"),"login was placed inside the record card");
                Check(login.ClientSize==originalSize && original.All(p=>p.Key.Bounds==p.Value.Bounds &&
                    p.Key.Parent==p.Value.Parent && p.Key.Visible==p.Value.Visible),"login size or control placement changed");
                foreach(var name in new[]{"cmb_username","txt_password","button1","button2"})
                {
                    Check(!login.Controls.Find(name,true).Single().Visible,"login source control must remain hidden: "+name);
                }
                var loginHost=login.Controls.Find("loginScreen",true).Single();
                Check(loginHost.Visible && loginHost.Bounds==login.ClientRectangle,"login WPF surface must fill the window");
                var loginView=loginHost.GetType().GetProperty("Child").GetValue(loginHost,null);
                foreach(var name in new[]{"cmb_username","txt_password","button1","button2"})
                {
                    var editor=loginView.GetType().GetMethod("FindName").Invoke(loginView,new object[]{name});
                    Check(editor!=null && (bool)editor.GetType().GetProperty("IsVisible").GetValue(editor,null) &&
                        (double)editor.GetType().GetProperty("ActualWidth").GetValue(editor,null)>0 &&
                        (double)editor.GetType().GetProperty("ActualHeight").GetValue(editor,null)>0,"login WPF control is not visible: "+name);
                }
                Console.WriteLine("PASS login size, preserved sources and WPF fields/actions");
            }
            foreach(string id in new[]{"Station_System.PL.frm_accounts","dataAcess.forms.frmAccountsReports","dataAcess.forms.frm_TrialBalance",
                "Station_System.PL.frm_ConstLocks","Station_System.PL.frm_MoniesCenterMenu","Station_System.PL.frm_arbahLock",
                "Station_System.PL.frmBuies","Station_System.PL.frm_DisplaySettings","Station_System.PL.frmPumps",
                "dataAcess.forms.frmSpending","dataAcess.forms.frmSimpleTies","dataAcess.forms.frmMixTies",
                "dataAcess.forms.frmFirstAmounts","dataAcess.forms.frmBuyCurrencies","dataAcess.forms.frmSellCurrencies"})
            {
                var type=product.GetType(id)??data.GetType(id,true);
                // Use designer-only construction; neither Load nor a financial event is invoked.
                var form=(Form)construct.Invoke(null,new object[]{type});
                var original=All(form).Where(c=>c is TextBoxBase || c is ComboBox || c is TreeView || c is DataGridView || c is ButtonBase).ToList();
                display.GetMethod("Apply",Members).Invoke(null,new object[]{form});
                var visual=All(form).ToList();
                Check(!original.Except(visual).Any(),id+" lost an original control");
                var page=visual.First(c=>c.Name=="recordFormSurface");
                bool singleStatement=id=="dataAcess.forms.frmAccountsReports";
                if(singleStatement)
                {
                    foreach(string name in new[]{"cmbRptType1","cmbCurrency1","cmbAccountType","cmbShowType1"})
                        Check(((ComboBox)visual.Single(c=>c.Name==name)).DrawMode==DrawMode.OwnerDrawFixed,
                            "statement needs the DotNetBar text renderer for "+name);
                    var tabs=visual.Single(c=>c.Name=="superTabControl1");
                    var change=tabs.GetType().GetEvent("SelectedTabChanged");
                    change.RemoveEventHandler(tabs,Delegate.CreateDelegate(change.EventHandlerType,form,
                        form.GetType().GetMethod("superTabControl1_SelectedTabChanged",Members)));
                    tabs.GetType().GetProperty("SelectedTabIndex").SetValue(tabs,1,null);
                    var currency=(ComboBox)visual.Single(c=>c.Name=="cmbCurrency2");
                    currency.DataSource=null; currency.Items.Clear(); currency.Items.AddRange(new object[]{"الكل","تفصيلي"});
                    currency.SelectedIndex=1;
                    var detail=(CheckBox)visual.Single(c=>c.Name=="chkWithDetials");
                    var without=(CheckBox)visual.Single(c=>c.Name=="chkWithoutBackAmount");
                    detail.Checked=true; without.Checked=true;
                    Check(detail.Checked && without.Checked && without.Enabled,
                        id+" must allow detailed balance together with no opening balance");
                }
                foreach(var size in new[]{new Size(1280,720),new Size(850,520)})
                {
                    form.WindowState=FormWindowState.Normal;form.ClientSize=size;form.PerformLayout();page.PerformLayout();
                    var card=Field<Rectangle>(page,"cardBounds");var ledger=Field<Rectangle>(page,"ledgerBounds");
                    var tree=Field<TreeView>(page,"tree");var board=Field<Control>(page,"board");
                    if(singleStatement)
                    {
                        var search=visual.Single(c=>c.Name=="txtAccountName").Parent;
                        var list=visual.Single(c=>c.Name=="lbxAccounts").Parent;
                        var branch=visual.Single(c=>c.Name=="cmbBranch1").Parent;
                        Check(search.Left==list.Left && search.Width==list.Width && search.Bottom<=list.Top && list.Top-search.Bottom<=10,
                            "account search must match the list immediately below");
                        Check(branch.Parent==search.Parent && branch.Top==search.Top && branch.Left>search.Right &&
                            branch.Right==search.Parent.ClientSize.Width,"branch must fill the row to the right of the search");
                        if(size.Width==1280)
                        {
                            var tabs=visual.Single(c=>c.Name=="superTabControl1");
                            var detail=(Control)visual.Single(c=>c.Name=="chkWithDetials");
                            var action=(Control)visual.Single(c=>c.Name=="btnRefresh2");
                            int expandedWidth=Field<Rectangle>(page,"cardBounds").Width;
                            object heading=Field<object>(page,"heading");
                            object toggle=heading.GetType().GetProperty("Filters").GetValue(heading,null);
                            RaiseClick(toggle); Application.DoEvents(); page.PerformLayout();
                            bool tabsVisible=LocalVisible(product,tabs.Parent), detailVisible=LocalVisible(product,detail.Parent),
                                actionVisible=LocalVisible(product,action.Parent);
                            Check(tabsVisible && !detailVisible && actionVisible,
                                id+" collapse visibility: tabs="+tabsVisible+", detail="+detailVisible+", action="+actionVisible+
                                ", collapsed="+page.GetType().GetProperty("ReportFiltersCollapsed",Members).GetValue(page,null));
                            Check(Field<Rectangle>(page,"cardBounds").Width==expandedWidth,
                                id+" collapse must preserve the title width");
                            RaiseClick(toggle); Application.DoEvents(); page.PerformLayout();
                        }
                    }
                    if(tree!=null){
                        bool right=Field<bool>(page,"treeRight");
                        Check(right?tree.Left>=board.Right:tree.Right<=board.Left,id+" tree overlaps inputs");
                        double share=tree.Width/(double)Math.Max(1,tree.Parent.Width);
                        Check(Math.Abs(share-.35)<.012,id+" tree width "+share);
                    }
                    if(id.EndsWith("frm_TrialBalance"))
                    {
                        var branch=form.Controls.Find("cmbBranch1",true).Single();
                        var zero=form.Controls.Find("chkHideZero",true).Single();
                        Check(form.Controls.Find("superTabControl1",true).Length==0 && branch.Parent.Parent==zero.Parent.Parent &&
                            branch.Parent.Bottom<=zero.Parent.Top && zero.Parent.Top-branch.Parent.Bottom<16,
                            id+" must place filters directly in the report box without a one-tab wrapper");
                        if(size.Width>=1200)Check(card.Width<page.Width*.8,id+" oversized trial balance card");
                    }
                    if(id.EndsWith("DisplaySettings"))
                        Check(ledger.IsEmpty && Math.Abs(card.Width/(double)page.ClientSize.Width-.90)<.01,id+" settings width");
                    else if(Field<bool>(page,"side"))
                        Check(card.Left>=ledger.Right && ledger.Height>page.ClientSize.Height*.85,id+" report filters are not right of the results");
                    else
                        Check(ledger.Top>=card.Bottom && Math.Abs(ledger.Width-page.ClientSize.Width)<32 && ledger.Height>40,id+" remaining results area");
                    if(visual.Any(c=>c.Name=="voucherActions"))
                    {
                        var strip=visual.Single(c=>c.Name=="voucherActions").Controls[0];
                        Check(strip.Controls.Count>=4 && strip.Controls.Cast<Control>().Select(c=>c.Top).Distinct().Count()==1,id+" commands must use a single row");
                        Check(strip.Controls.Cast<Control>().OrderBy(c=>c.Left).Zip(strip.Controls.Cast<Control>().OrderBy(c=>c.Left).Skip(1),
                            (a,b)=>a.Right<=b.Left).All(ok=>ok),id+" overlapping commands");
                    }
                    if(id.EndsWith("frmSpending"))
                    {
                        var hand=form.Controls.Find("field_txtMnawlat",true).Single();
                        var memo=form.Controls.Find("field_txtNote",true).Single();
                        var period=form.Controls.Find("period_cmbShowType",true).Single();
                        var user=form.Controls.Find("chkUser",true).Single();
                        Check(!((TextBox)form.Controls.Find("txtMnawlat",true).Single()).Multiline,id+" handling must be single line");
                        Check(hand.Parent.Top==memo.Parent.Top && memo.Parent.Left>=hand.Parent.Right,id+" notes beside handling");
                        Check(period.Parent.Top>=hand.Parent.Bottom && memo.Parent.Bottom==Math.Max(period.Parent.Bottom,user.Parent.Bottom),id+" notes span filters");
                        Check(visual.Any(c=>c.Name=="lookup_cmbAccount") && visual.Any(c=>c.Name=="voucherCurrencyLabel"),id+" receipt field affordances");
                    }
                }
                Console.WriteLine("PASS "+id);
            }
            return 0;
        }
        catch(Exception e){Console.Error.WriteLine(e.GetBaseException());return 1;}
    }
}
