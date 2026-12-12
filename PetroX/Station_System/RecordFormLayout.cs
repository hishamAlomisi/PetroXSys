using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using dataAcess.Presentation;
using DevComponents.DotNetBar;
using TabControl = System.Windows.Forms.TabControl;
using Padding = System.Windows.Forms.Padding;

namespace Station_System
{
    internal sealed partial class RecordFormLayout : Panel
    {
        internal static readonly Color Paper = Color.FromArgb(237,243,253);
        private static readonly Func<Control,int,bool> GetState = (Func<Control,int,bool>)Delegate.CreateDelegate(
            typeof(Func<Control,int,bool>),typeof(Control).GetMethod("GetState",BindingFlags.NonPublic|BindingFlags.Instance));
        private static readonly ConditionalWeakTable<Form, List<RecordFormLayout>> pages = new ConditionalWeakTable<Form,List<RecordFormLayout>>();
        internal static bool LocalVisible(Control c) => !c.IsDisposed && GetState(c,2);
        internal static bool LocalEnabled(Control c) => !c.IsDisposed && GetState(c,4);
        internal static bool IsAction(Control c) => c is Button || c is ButtonX || c is PL.PetroXButton;
        internal static int VoucherPixels(double dips) => (int)Math.Round(dips * PetroXDpi.ScaleFactor * PetroXDisplay.Current.ScreenDesignPercent / 100f, MidpointRounding.AwayFromZero);
        internal static bool IsInstalled(Form form) => form!=null && pages.TryGetValue(form,out _);
        internal static IEnumerable<Control> NavigationRoots(Form form) => pages.TryGetValue(form, out var installed)
            ? installed.Select(page => (Control)page.fields).ToArray() : new Control[] { form };
        internal static bool IsTab(Control c) => c is TabControl || c is SuperTabControl;
        private static bool IsPage(Control c) => c is TabPage || c is SuperTabControlPanel;
        private static bool IsInput(Control c) => c is TextBoxBase || c is ListControl || c is UpDownBase || c is DateTimePicker ||
            c is ButtonBase || c is TreeView || c is DataGridView || c is ListView || IsAction(c);
        private static bool IsPreview(Control c) => Equals(c.Tag,"PetroX.DisplayPreview") || c.Name=="displayPreview";
        private static bool IsContainer(Control c) => c is Panel || c is GroupBox || c is SplitContainer || c is PanelEx;
        internal static IEnumerable<Control> Descendants(Control c)
        {
            foreach(Control child in c.Controls)
            {
                yield return child;
                if(child is DataGridView || child is TextBoxBase || child is UpDownBase || child is System.Windows.Forms.Integration.ElementHost || IsPreview(child)) continue;
                foreach(var n in Descendants(child)) yield return n;
            }
        }

        internal static bool TryApply(Form owner,DisplayPreferences prefs)
        {
            if(owner==null || owner.IsDisposed || owner.Disposing || owner is IRecordPageHost || PetroXBrand.IsDesignMode(owner)) return false;
            var type=owner.GetType();
            if(type.Assembly!=typeof(RecordFormLayout).Assembly && type.Assembly!=typeof(dataAcess.BaseForm).Assembly) return false;
            if(owner is PL.frm_login || owner is PL.frm_container || owner is PL.frm_dashboard || owner is PL.frm_permissions || type.Name=="frmSplash" || type.Name=="frmShowReport" ||
                type.Name=="frm_ShowReport" || type.Name=="TankReportPrintPreview") return false;
            if(pages.TryGetValue(owner,out var installed))
            {
                foreach(var page in installed) if(!page.IsDisposed) page.ApplyStyle(prefs);
                return true;
            }
            if (!(owner is PL.frm_connectionMessage || owner is PL.messageBoxForm) &&
                !Descendants(owner).Any(c=>IsInput(c) && !IsAction(c))) return false;
            installed=new List<RecordFormLayout>();
            pages.Add(owner,installed);
            owner.Shown += (s,e) => RecordTabOrder.Start(owner);
            var acceptButton = owner.AcceptButton;
            var cancelButton = owner.CancelButton;
            owner.SuspendLayout();
            try
            {
                var outerTabs=owner.Controls.Cast<Control>().FirstOrDefault(IsTab);
                if(outerTabs!=null && owner.Controls.Count==1 && !IsPopup(owner) && Descendants(outerTabs).Any(c=>c is DataGridView))
                {
                    RecordTabStyle.Apply(outerTabs);
                    foreach(var tab in outerTabs.Controls.Cast<Control>().Where(IsPage).ToArray())
                        if(tab.Controls.Count>0) installed.Add(new RecordFormLayout(owner,tab,tab.Text,prefs));
                }
                else installed.Add(new RecordFormLayout(owner,owner,owner.Text,prefs));
            }
            finally
            {
                if (owner.AcceptButton != acceptButton) owner.AcceptButton = acceptButton;
                if (owner.CancelButton != cancelButton) owner.CancelButton = cancelButton;
                owner.ResumeLayout(true);
            }
            return true;
        }

        private readonly Form form;
        private readonly RecordHeading heading = new RecordHeading();
        private readonly System.Windows.Forms.Integration.ElementHost titleHost;
        private readonly Panel viewport=new Panel{AutoScroll=true,TabStop=false};
        private readonly Panel fields=new Panel{TabStop=false};
        private readonly List<Control> results=new List<Control>();
        private readonly List<Rectangle> resultDesign=new List<Rectangle>();
        private readonly List<RecordFieldBoard> boards=new List<RecordFieldBoard>();
        private readonly RecordFieldBoard board;
        private readonly TreeView tree;
        private readonly CheckBox includeAccountTree;
        private bool TreeDetached => tree != null && includeAccountTree?.Checked == false;
        private bool reportTreeVisible;
        private readonly Label[] reportMessages = Array.Empty<Label>();
        private readonly bool compactTreeReport;
        private readonly Control intact;
        private readonly PL.InvoiceHistoryView invoiceHistory;
        private readonly bool treeRight,side,settings;
        private readonly bool dialogContent;
        private int expandedFilterCardWidth;
        internal bool UsesStandardVoucherLayout { get; }
        internal bool UsesStationEntryLayout => form is PL.frmChangePrices || form is PL.frmFirstAmountMaterials || form is PL.frm_TanksSetup;
        internal bool UsesAccountMaintenanceLayout => form is PL.frm_AccountsMatching || form is PL.frm_AccountsCeiling ||
            form is PL.frm_ProtectedAccountException || form is PL.frm_DocumentFound || form is PL.frm_Users;
        internal bool UsesReportFieldsLayout => form is PL.frm_FoundAmounts || form is PL.frm_History || form is PL.frm_SellsAndBuyReports;
        internal bool UsesCurrencyAndInventoryLayout => form is PL.frm_currencies || form is PL.frm_Document_inventory;
        internal bool UsesFinancialReportLayout => form is PL.frm_MoniesCenterMenu || form is PL.frm_ConstLocks || form is PL.frm_arbahLock;
        internal bool UsesAccountNotificationsLayout => form is PL.frm_AccountNotifications;
        internal bool UsesJournalLayout => form is dataAcess.forms.frmMixTies || form is dataAcess.forms.frmFirstAmounts;
        internal bool IsStationReport => form is PL.frmReports || form is PL.frmBuyReports || form is PL.frmStoreReport ||
            form is PL.frmGeneralReport || form is PL.frmAmanatReport || form is PL.frmAjoorReprt || form is PL.frm_TankQuantityReport || form is PL.frm_TankConsumptionHistory;
        internal bool UsesReportLayout => IsStationReport || IsReport(form);
        internal bool ReportFiltersCollapsed { get; private set; }
        internal Form Owner => form;
        internal bool FitsDialog => dialogContent && form.TopLevel && !form.IsMdiChild && form.WindowState == FormWindowState.Normal;
        internal float DesignScaleFactor => PetroXDisplay.DesignScaleFactor(form);
        private bool arranging,refreshPending;
        internal void RequestMeasure()
        {
            if(refreshPending || arranging || IsDisposed || Disposing || !IsHandleCreated)return;
            refreshPending=true;
            BeginInvoke(new Action(()=>{refreshPending=false;if(!IsDisposed && !Disposing)PerformLayout();}));
        }
        private Rectangle cardBounds,ledgerBounds;
        private DisplayPreferences applied;
        private readonly string caption;

        private RecordFormLayout(Form owner,Control root,string defaultTitle,DisplayPreferences prefs)
        {
            form=owner;
            invoiceHistory = (owner as PL.frmBuies)?.InvoiceHistory ?? (owner as PL.frmDailySalse2)?.InvoiceHistory;
            BindingContext=root.BindingContext;
            Name="recordFormSurface";
            Dock=DockStyle.Fill;
            AutoScroll=true;
            RightToLeft=RightToLeft.No;
            DoubleBuffered=true;
            BackColor=Color.FromArgb(237,243,253);
            var old=root.Controls.Cast<Control>().ToArray();
            compactTreeReport = owner is dataAcess.forms.frmAccountsReports || owner is dataAcess.forms.frm_TrialBalance;
            settings=owner is PL.frm_DisplaySettings;
            var nodes=Descendants(root).ToArray();
            dialogContent = root == owner && !settings && !nodes.Any(c => c is DataGridView);
            popupGrid = root == owner && !settings && !dialogContent && !UsesStationEntryLayout && !UsesAccountMaintenanceLayout &&
                !UsesReportFieldsLayout && !UsesCurrencyAndInventoryLayout && !UsesFinancialReportLayout && !UsesAccountNotificationsLayout &&
                invoiceHistory == null && IsPopup(owner);
            originalClient = owner.ClientSize;
            var title=nodes.FirstOrDefault(c=>c is PanelEx && !(owner is PL.messageBoxForm) && !string.IsNullOrWhiteSpace(c.Text)) ??
                nodes.FirstOrDefault(c=>(c is Label || c is LabelX) && (c.Name.IndexOf("title",StringComparison.OrdinalIgnoreCase)>=0 || c.Text==defaultTitle && !string.IsNullOrWhiteSpace(c.Text)));
            caption=!string.IsNullOrWhiteSpace(owner.AccessibleName)?owner.AccessibleName:
                !string.IsNullOrWhiteSpace(title?.Text)?title.Text:!string.IsNullOrWhiteSpace(defaultTitle)?defaultTitle:owner.Text;
            if(root!=owner && title!=null && !string.IsNullOrWhiteSpace(title.Text)) caption=title.Text;
            if(string.IsNullOrWhiteSpace(caption)) caption=nodes.OfType<GroupBox>().Select(g=>g.Text).FirstOrDefault(t=>!string.IsNullOrWhiteSpace(t))??"";
            bool plainTitle = UsesCurrencyAndInventoryLayout || UsesFinancialReportLayout;
            if (plainTitle) caption = caption.Replace("ـ", "");
            titleHost=new System.Windows.Forms.Integration.ElementHost{Name="recordTitle",TabStop=false};
            titleHost.PropertyMap.Clear();titleHost.BackColor=Paper;
            heading.Background=new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(237,243,253));titleHost.Child=heading;
            heading.Caption.Text=caption;
            if (nodes.OfType<DataGridView>().Any(grid => BranchRecordScreen.IsRecordGrid(owner, grid)))
                BranchRecordScreen.AttachHeading(owner, heading);
            if ((popupGrid || dialogContent || UsesStationEntryLayout) && owner.FormBorderStyle==FormBorderStyle.None)
                heading.MouseLeftButtonDown += (s,e) => {
                    if (owner.TopLevel && owner.WindowState==FormWindowState.Normal) DragPopup(owner);
                };
            var titleSource = title ?? owner;
            titleSource.TextChanged += (s,e) => {
                if (!string.IsNullOrWhiteSpace(titleSource.Text))
                    heading.Caption.Text = plainTitle ? titleSource.Text.Replace("ـ", "") : titleSource.Text;
                if (dialogContent) RequestMeasure();
            };
            viewport.BackColor=fields.BackColor=Paper;
            viewport.Controls.Add(fields);
            Controls.Add(viewport);Controls.Add(titleHost);
            // Forms with an interactive theme preview, payment projections, or paired allocation grids
            // already manage their subpanes. Their original content remains one card interior.
            if((settings || owner is PL.frmDailySalesPayment || owner is PL.frmSalesReturnTankDistribution) && old.Length==1)
            {
                intact=old[0];
                intact.RightToLeft=intact.RightToLeft;
                if(owner is PL.frmDailySalesPayment)
                {
                    intact.MinimumSize=Size.Empty;
                    var oldTitle=Descendants(intact).FirstOrDefault(c=>c.Name=="labelTitle");
                    if(oldTitle!=null)oldTitle.Visible=false;
                }
                if(popupGrid && owner is PL.frmSalesReturnTankDistribution && intact is TableLayoutPanel allocation)
                {
                    allocation.Padding=Padding.Empty;
                    allocation.GetControlFromPosition(0,0).Visible=false;
                    allocation.RowStyles[0].Height=0;
                }
                if(settings && intact is TableLayoutPanel shell && shell.GetControlFromPosition(0,0) is Label label)label.Visible=false;
                fields.Controls.Add(intact);intact.Dock=DockStyle.Fill;
            }
            else
            {
                if (owner is PL.frm_AccountsMatching) ComposeMatchingFields(root);
                if (owner is PL.frm_Users) ComposeUserFields(root);
                if (owner is PL.frm_History) ComposeHistoryDates(root);
                if (UsesCurrencyAndInventoryLayout) ComposeCurrencyAndInventoryFields(root, owner is PL.frm_currencies);
                if (UsesAccountNotificationsLayout) ComposeNotificationFields(root);
                if (UsesReportLayout)
                    foreach (var date in Descendants(root).OfType<DateTimePicker>())
                        PetroXCompactFields.ConfigureReportDate(date);
                ComposeFinancialReportFields(root, owner);
                PetroXCompactFields.Apply(root);
                PetroXPeriodFields.Apply(root);
                PetroXCompactFields.ReplaceWithComponents(root);
                old=root.Controls.Cast<Control>().ToArray();
                var leaves=new List<RecordFieldBoard.Item>();
                foreach(var control in old)
                    if (invoiceHistory == null || control != invoiceHistory && control != invoiceHistory.TabHost)
                        Collect(control,root,Point.Empty,new List<Control>(),leaves,title);
                if(owner is dataAcess.forms.frm_TrialBalance)
                {
                    ComposeTrialBalanceSelectors(leaves);
                    includeAccountTree = leaves.Select(item => item.Control).OfType<CheckBox>()
                        .FirstOrDefault(option => option.Name == "chkIncludeAccountTree");
                }
                if (owner is dataAcess.forms.frm_TrialBalance || UsesFinancialReportLayout)
                {
                    reportMessages=leaves.Select(i=>i.Control).OfType<Label>()
                        .Where(label=>UsesFinancialReportLayout ? label.Name=="reportStatus" || label.Name=="profitLoadStatus" :
                            label.Name=="balanceStatus" || label.Name=="loadStatus").ToArray();
                    foreach(var message in reportMessages)
                    {
                        leaves.RemoveAll(i=>i.Control==message);
                        message.Dock=DockStyle.None;
                        message.AutoSize=false;
                        fields.Controls.Add(message);
                        message.TextChanged+=(s,e)=>RequestMeasure();
                        message.VisibleChanged+=(s,e)=>RequestMeasure();
                    }
                }
                var grids=leaves.Where(i=>i.Control is DataGridView).ToList();
                if(popupGrid)
                {
                    popupActions = ExtractPopupContent(leaves);
                    boards.Add(popupActions);
                    Controls.Add(popupActions);
                }
                else if(grids.Count>0)
                {
                    int bottom=grids.Max(i=>i.Design.Bottom);
                    foreach(var g in grids.Where(i=>i.Design.Bottom>=bottom-45 || grids.All(k=>Math.Abs(k.Design.Top-i.Design.Top)<45)))
                    {results.Add(g.Control);resultDesign.Add(g.Design);leaves.Remove(g);}
                }
                tree=leaves.Select(i=>i.Control).OfType<TreeView>().FirstOrDefault();
                if(tree!=null) leaves.RemoveAll(i=>i.Control==tree);
                treeRight=tree!=null && (owner is dataAcess.forms.frmAccountsReports || owner is dataAcess.forms.frm_TrialBalance ||
                    owner is PL.frm_ConstLocks || caption.Contains("كشف") || caption.Contains("ميزان") || caption.Contains("تقرير") || caption.Contains("الإقفال"));
                side=!IsStationReport && !UsesFinancialReportLayout && owner is not PL.frm_ProfessorNoteBook &&
                    tree==null && results.Count==1 && (nodes.Any(c=>c.Name=="reportFilters") ||
                    (caption.Contains("تقرير") || owner.GetType().Name.Contains("Report")) &&
                    leaves.Any(i=>i.Design.Top<resultDesign[0].Bottom && i.Design.Bottom>resultDesign[0].Top+28 &&
                        (i.Design.Right<=resultDesign[0].Left+8 || i.Design.Left>=resultDesign[0].Right-8)));
                var byX=results.Select((c,i)=>new{c,x=resultDesign[i].X}).OrderBy(t=>t.x).Select(t=>t.c).ToList();
                results.Clear(); results.AddRange(byX);
                foreach(var c in results){Controls.Add(c);c.Dock=DockStyle.None;c.Anchor=AnchorStyles.Top|AnchorStyles.Left;}
                bool voucher = !UsesJournalLayout && !IsStationReport && !UsesAccountMaintenanceLayout && !UsesCurrencyAndInventoryLayout && !popupGrid &&
                    results.Count > 0 && tree == null && !side && RecordFieldBoard.HasVoucherCommands(leaves);
                UsesStandardVoucherLayout = voucher || UsesStationEntryLayout;
                board=new RecordFieldBoard(this, leaves, voucher && !UsesStationEntryLayout, compactTreeReport, dialogFooter:dialogContent && IsPopup(owner));boards.Add(board);fields.Controls.Add(board);
                if(compactTreeReport && leaves.FirstOrDefault(i=>i.Control is SuperTabControl)?.Control is SuperTabControl reportTabs)
                    board.PlaceReportBranch(reportTabs, RequestMeasure);
                if(tree!=null)
                {
                    tree.Dock=DockStyle.None;tree.MinimumSize=Size.Empty;tree.Anchor=AnchorStyles.Top|AnchorStyles.Left;
                    PositionAccountTree();
                    if (includeAccountTree != null)
                        includeAccountTree.CheckedChanged += (s,e) => PositionAccountTree();
                }
                if (invoiceHistory != null)
                {
                    Controls.AddRange(new Control[] { invoiceHistory, invoiceHistory.TabHost });
                    invoiceHistory.Tabs.SelectionChanged += (s,e) => ShowInvoiceTab();
                }
                // Park the old layout objects for their lifetime/event references; they no longer arrange the page.
                var parking=new Panel {Name="recordLayoutSources",TabStop=false,Size=Size.Empty};
                foreach(var c in old.Where(c=>c.Parent==root))
                {
                    c.SuspendLayout();c.Dock=DockStyle.None;parking.Controls.Add(c);
                }
                Controls.Add(parking);
                parking.SetBounds(0,0,0,0);
                if ((IsStationReport || IsReport(owner)) && !popupGrid && boards.Any(filterBoard => filterBoard.HasReportFilters))
                {
                    heading.Filters.Visibility = System.Windows.Visibility.Visible;
                    UpdateFilterToggle();
                    heading.Filters.Click += (s,e) =>
                    {
                        if (!ReportFiltersCollapsed) expandedFilterCardWidth = cardBounds.Width;
                        else expandedFilterCardWidth = 0;
                        ReportFiltersCollapsed = !ReportFiltersCollapsed;
                        if (tree != null)
                        {
                            if (ReportFiltersCollapsed) reportTreeVisible = LocalVisible(tree);
                            tree.Visible = (TreeDetached || !ReportFiltersCollapsed) && reportTreeVisible;
                        }
                        UpdateFilterToggle();
                        foreach (var filterBoard in boards) filterBoard.UpdateFilterVisibility();
                        PerformLayout();
                    };
                }
            }
            root.Controls.Add(this);
            root.Padding=Padding.Empty;
            if(root==owner){owner.MinimumSize=Size.Empty;owner.AutoScroll=false;}
            if (dialogContent || popupGrid) owner.Shown += (s,e) => RequestMeasure();
            ApplyStyle(prefs);
        }

        private void PositionAccountTree()
        {
            Control host = TreeDetached ? (Control)this : fields;
            if (tree.Parent != host) host.Controls.Add(tree);
            if (ReportFiltersCollapsed) tree.Visible = TreeDetached && reportTreeVisible;
            PerformLayout();
        }

        private static void ComposeTrialBalanceSelectors(List<RecordFieldBoard.Item> items)
        {
            foreach (var item in items.Where(i => i.Control is ComboBox &&
                (i.Control.Name == "cmbBranch1" || i.Control.Name == "cmbShowType1" || i.Control.Name == "cmbLevel")).ToArray())
            {
                var selector = (ComboBox)item.Control;
                var captionItem = selector.Name == "cmbShowType1" ? items.FirstOrDefault(i => i.Control.Name == "label14") : null;
                var caption = captionItem?.Control ?? new Label { Visible = false };
                if (captionItem != null)
                {
                    item.Design = Rectangle.Union(item.Design, captionItem.Design);
                    items.Remove(captionItem);
                }
                item.Control = new PetroXComboField(caption, new Control[] { selector })
                {
                    Name = "field_" + selector.Name
                };
            }
        }

        private void UpdateFilterToggle()
        {
            heading.Filters.Content = ReportFiltersCollapsed ? "⌄" : "⌃";
            string label = ReportFiltersCollapsed ? "إظهار حقول التقرير" : "طي حقول التقرير";
            heading.Filters.ToolTip = label;
            System.Windows.Automation.AutomationProperties.SetName(heading.Filters, label);
        }

        private void Collect(Control c,Control root,Point offset,List<Control> parents,List<RecordFieldBoard.Item> items,Control title)
        {
            if (form is PL.frm_Document_inventory && c == title)
            {
                c.Hide();
                return;
            }
            var pos=new Point(offset.X+c.Left,offset.Y+c.Top);
            if ((c is Label || c is LabelX) && (c == title || c.Text.Trim() == "." ||
                parents.Contains(title) && (c.Text.Trim() == caption.Trim() || c.Text.Trim() == title.Text.Trim()))) return;
            if (title != null && parents.Contains(title) && IsAction(c) &&
                (string.IsNullOrWhiteSpace(c.Text) && (c.Dock == DockStyle.Left || c.Dock == DockStyle.Right) || c.Text.Trim() == "×"))
            { c.TabStop=false; c.Visible=false; return; }
            if(IsTab(c))
            {
                foreach(var tab in c.Controls.Cast<Control>().Where(IsPage).ToArray())
                {
                    if(Descendants(tab).Any(n=>n is DataGridView) || IsPreview(tab)) continue;
                    var leaves=new List<RecordFieldBoard.Item>();
                    var original=tab.Controls.Cast<Control>().ToArray();
                    foreach(var child in original) Collect(child,tab,Point.Empty,new List<Control>(),leaves,null);
                    if(leaves.Count==0) continue;
                    var inside=new RecordFieldBoard(this, leaves, false, compactTreeReport);
                    boards.Add(inside);
                    // The single-account tab is measured at its full width. Its outer card
                    // already scrolls when the window is too short for the measured rows.
                    bool singleAccount = form is dataAcess.forms.frmAccountsReports && leaves.Any(i=>i.Control.Name=="lbxAccounts");
                    var scroller=new Panel{Dock=DockStyle.Fill,AutoScroll=!singleAccount && !FitsDialog,BackColor=Paper};
                    foreach(var old in original.Where(n=>n.Parent==tab)){old.SuspendLayout();old.Dock=DockStyle.None;old.Bounds=Rectangle.Empty;}
                    scroller.Controls.Add(inside);tab.Controls.Add(scroller);scroller.BringToFront();
                    scroller.Layout+=(s,e)=>{
                        scroller.AutoScroll = !singleAccount && !FitsDialog;
                        int w=Math.Max(1,scroller.ClientSize.Width-8);
                        var bounds=new Rectangle(4,3,w,inside.HeightFor(w));
                        if(inside.Bounds!=bounds) inside.Bounds=bounds;
                    };
                }
                if ((compactTreeReport || dialogContent) && c is SuperTabControl super)
                    super.SelectedTabChanged += (s,e) => RequestMeasure();
                if ((compactTreeReport || dialogContent) && c is TabControl winTabs)
                    winTabs.SelectedIndexChanged += (s,e) => RequestMeasure();
            }
            else if(IsContainer(c) && !(c is PetroXLabeledField) && !(c is UserControl) && !IsPreview(c) &&
                !(dialogContent && c is PanelEx && c != title && !c.HasChildren && !string.IsNullOrWhiteSpace(c.Text)))
            {
                var gates=new List<Control>{c};gates.AddRange(parents);
                if(c is GroupBox box && !UsesCurrencyAndInventoryLayout && !UsesFinancialReportLayout && !string.IsNullOrWhiteSpace(box.Text) && box.Text!=caption &&
                    !box.Text.StartsWith("groupBox",StringComparison.OrdinalIgnoreCase))
                {
                    var label=new Label{Text=box.Text,Name=box.Name+"Caption",AutoSize=false,TextAlign=ContentAlignment.MiddleRight};
                    box.TextChanged+=(s,e)=>label.Text=box.Text;
                    items.Add(new RecordFieldBoard.Item{Control=label,Design=new Rectangle(pos,new Size(box.Width,box.Font.Height)),Parents=gates.ToArray()});
                }
                foreach(var child in c.Controls.Cast<Control>().ToArray()) Collect(child,root,pos,gates,items,title);
                return;
            }
            else if(c is System.Windows.Forms.Integration.ElementHost || c is ToolStrip || c is StatusStrip || c is UserControl || c is ListView || IsInput(c) ||
                    c is Label || c is LabelX || c is PictureBox || c is ProgressBar || c is DevComponents.DotNetBar.Controls.CircularProgress || c is LinkLabel || c is MonthCalendar || c.HasChildren)
            { /* Preserve the native editor or user control as a unit. */ }
            else if(!string.IsNullOrWhiteSpace(c.Text) || c is TrackBar) { }
            else return;
            if (dialogContent && c is Label captionLabel) captionLabel.AutoSize = false;
            c.RightToLeft=c.RightToLeft;
            items.Add(new RecordFieldBoard.Item{Control=c,Design=new Rectangle(pos,c.Size),Parents=parents.ToArray()});
        }

        internal static bool IsReport(Form f) => f!=null && (f.GetType().Name.IndexOf("Report",StringComparison.OrdinalIgnoreCase)>=0 ||
            f.GetType().Name.Contains("Reprt") || f.Text.Contains("تقرير") || f.Text.Contains("كشف") || f.Text.Contains("ميزان") ||
            f is PL.frm_ConstLocks || f is PL.frm_arbahLock || f is PL.frm_MoniesCenterMenu || f is PL.frm_ProfessorNoteBook);

        private void ApplyStyle(DisplayPreferences prefs)
        {
            if(applied==prefs)return;
            applied=prefs;
            var style=prefs.Title;
            heading.Caption.FontFamily=new System.Windows.Media.FontFamily(style.FontFamily);
            heading.Caption.FontSize=style.FontSize*96d/72*PetroXDpi.PointScale*PetroXDisplay.DesignPercentFactor(form);
            heading.Caption.Padding=new System.Windows.Thickness(style.PaddingLeft,style.PaddingTop,style.PaddingRight,style.PaddingBottom);
            if (UsesStandardVoucherLayout) heading.Stripe.MinHeight = RecordDisplay.TitleHeight(style);
            foreach(var c in Controls.Cast<Control>().Where(c=>c.Name!="recordLayoutSources" && c!=titleHost))
                RecordNativeStyle.Apply(c,prefs,form,settings,UsesStandardVoucherLayout);
            if (invoiceHistory != null)
            {
                var label = prefs.Label;
                invoiceHistory.Tabs.FontFamily = new System.Windows.Media.FontFamily(label.FontFamily);
                invoiceHistory.Tabs.FontSize = label.FontSize * 96d / 72 * PetroXDpi.PointScale * PetroXDisplay.DesignPercentFactor(form);
                invoiceHistory.Grid.ApplyDisplay(prefs);
            }
            if (form is PL.frm_DisplaySettings settingsForm) settingsForm.ApplyEditorSpacing(prefs);
            foreach(var b in boards){b.MeasureCaptions();b.PerformLayout();}
            PerformLayout();Invalidate();
        }

        private int S(int n)=>Math.Max(1,(int)Math.Round(n*DesignScaleFactor));
        private int FitDialog(int gap, int inset, ref int titleHeight)
        {
            Rectangle work = PetroXDpi.DialogWorkArea(form);
            var available = work.Size - (form.Size - form.ClientSize);
            var title = applied.Title;
            heading.Caption.Measure(new System.Windows.Size(double.PositiveInfinity, double.PositiveInfinity));
            var text = heading.Caption.DesiredSize;
            int titleWidth = (int)Math.Ceiling(text.Width * DeviceDpi / 96d) + title.MarginLeft + title.MarginRight + 2;
            titleHeight = Math.Max(titleHeight, (int)Math.Ceiling(text.Height * DeviceDpi / 96d) + title.MarginTop + title.MarginBottom);
            int frame = 2 * (gap + inset);
            int maxWidth = Math.Max(1, available.Width - frame);
            int maxHeight = Math.Max(1, available.Height - frame - titleHeight);
            int minWidth = Math.Min(maxWidth, Math.Max(1, titleWidth - 2 * inset));
            if (tree != null) maxWidth = Math.Max(1, (int)(maxWidth * .65) - gap);
            Size body = board.MeasureDialog(Math.Min(minWidth,maxWidth), new Size(maxWidth,maxHeight));
            if (tree != null) body.Width = Math.Min(available.Width - frame, (int)Math.Ceiling((body.Width + gap) / .65));
            PetroXDpi.SetDialogClientSize(form, body + new Size(frame,frame + titleHeight), work);
            return Math.Max(1,form.ClientSize.Width - 2 * gap);
        }

        private int ArrangeReportMessages(int width,bool apply)
        {
            int top=0;
            foreach(var message in reportMessages)
            {
                if(!LocalVisible(message))continue;
                if (ReportFiltersCollapsed)
                {
                    if (apply) message.Bounds = Rectangle.Empty;
                    continue;
                }
                int height=message.GetPreferredSize(new Size(width,0)).Height;
                if(apply)message.SetBounds(0,top,width,height);
                top+=height+S(4);
            }
            return top;
        }

        private void ArrangeReceiptVoucher()
        {
            var outer = RecordPage.CardMargin;
            var content = RecordPage.CardContentMargin;
            var ledger = RecordPage.LedgerMargin;
            int border = VoucherPixels(1);
            int top = VoucherPixels(outer.Top);
            int bottomGap = VoucherPixels(outer.Bottom);
            int inset = VoucherPixels(content.Left + 1);
            int bodyTop = VoucherPixels(content.Top) + border;
            int bodyBottom = VoucherPixels(content.Bottom + 1);
            int minimumWidth = board.MinimumReceiptCardWidth(applied);
            int width = Math.Max(1, Math.Min(ClientSize.Width, minimumWidth));
            int left = (ClientSize.Width - width) / 2;
            int titleHeight = VoucherPixels(RecordDisplay.TitleHeight(applied.Title));
            int innerWidth = Math.Max(1, width - 2 * inset);
            int minimumContentWidth = Math.Max(board.IdealWidth, minimumWidth - 2 * inset);
            int contentWidth = Math.Max(innerWidth, minimumContentWidth);
            int wanted = board.HeightFor(contentWidth);
            int horizontalBar = contentWidth > innerWidth ? SystemInformation.HorizontalScrollBarHeight : 0;
            int matchedHeight = titleHeight + bodyTop + wanted + horizontalBar + bodyBottom;
            int reserved = Math.Min(VoucherPixels(108), ClientSize.Height / 3);
            int maxHeight = Math.Max(titleHeight + bodyTop + bodyBottom + 1, ClientSize.Height - top - bottomGap - reserved);
            int height = Math.Min(matchedHeight, maxHeight);
            int viewportHeight = Math.Max(1, height - titleHeight - bodyTop - bodyBottom);
            if (wanted + horizontalBar > viewportHeight)
                contentWidth = Math.Max(minimumContentWidth, innerWidth - SystemInformation.VerticalScrollBarWidth);

            AutoScroll = false;
            cardBounds = new Rectangle(left, top, width, height);
            titleHost.SetBounds(left + border, top + border, Math.Max(1, width - 2 * border), titleHeight);
            viewport.SetBounds(left + inset, top + titleHeight + bodyTop, innerWidth, viewportHeight);
            fields.Size = new Size(contentWidth, board.HeightFor(contentWidth));
            board.SetBounds(0, 0, fields.Width, fields.Height);

            int ledgerTop = cardBounds.Bottom + bottomGap;
            int ledgerSide = VoucherPixels(ledger.Left);
            ledgerBounds = new Rectangle(ledgerSide, ledgerTop, Math.Max(1, ClientSize.Width - 2 * ledgerSide),
                Math.Max(1, ClientSize.Height - ledgerTop - VoucherPixels(ledger.Bottom)));
            var area = Rectangle.Inflate(ledgerBounds, -VoucherPixels(RecordPage.LedgerInset + 2), -VoucherPixels(RecordPage.LedgerInset + 2));
            for (int i = 0; i < results.Count; i++)
            {
                int start = area.Left + area.Width * i / results.Count;
                int end = area.Left + area.Width * (i + 1) / results.Count;
                results[i].SetBounds(start, area.Top, Math.Max(1, end - start), Math.Max(1, area.Height));
            }
        }

        protected override void OnLayout(LayoutEventArgs le)
        {
            base.OnLayout(le);
            if(arranging || applied==null || titleHost==null || ClientSize.Width<1 || ClientSize.Height<1)return;
            arranging=true;
            try
            {
                if (UsesStandardVoucherLayout)
                {
                    ArrangeReceiptVoucher();
                    Invalidate();
                    return;
                }
                bool detachedTree = TreeDetached;
                int h=ClientSize.Height, w=detachedTree ? Math.Max(1, ClientSize.Width * 4 / 5) : ClientSize.Width;
                if (detachedTree) tree.SetBounds(w, 0, ClientSize.Width - w, h);
                int gap=S(10),free=Math.Max(1,w-2*gap);
                var ts=applied.Title;
                int titleH=Math.Max(S(42),(int)Math.Ceiling((ts.FontSize*1.9+ts.PaddingTop+ts.PaddingBottom)*DesignScaleFactor));
                int inset=S(form is PL.frmDailySalse2 ? 6 : 8);
                bool showTree = tree != null && !detachedTree && !ReportFiltersCollapsed;
                bool sidePanel = side && !ReportFiltersCollapsed;
                bool fit = FitsDialog && board != null;
                if (popupGrid)
                {
                    ArrangeGridPopup(titleH);
                    return;
                }
                if (fit) {gap=0; inset=S(4);}
                int ideal = fit ? 0 : board?.IdealWidth ?? S(900);
                if (!fit) board?.ResetDialogColumns();
                AutoScroll = !fit && !detachedTree;
                int cardW;
                if (fit)
                {
                    cardW = FitDialog(gap, inset, ref titleH);
                    w = form.ClientSize.Width;
                    h = form.ClientSize.Height;
                }
                else if(intact!=null)cardW=settings?Math.Max(1,w*90/100):free;
                else if(UsesJournalLayout)cardW=Math.Min(free,Math.Max(VoucherPixels(VoucherLayout.PreferredReceiptCardWidth*1.2),board.JournalPreferredWidth+2*inset));
                else if(IsStationReport)cardW=Math.Min(free,Math.Max(S(680),ideal+2*inset));
                else if(sidePanel)cardW=Math.Min(Math.Max(S(240),ideal+2*inset),Math.Max(1,free*65/100));
                else if(compactTreeReport && showTree)
                {
                    int filterWidth = Math.Min(Math.Max(S(560), PetroXDisplay.StyleFont(applied.Button, FontStyle.Regular, form).Height * 29), ideal);
                    int singleWidth = boards.Where(b => b.Visible).Select(b => b.StatementPreferredWidth).DefaultIfEmpty(0).Max();
                    if (singleWidth > 0) filterWidth = Math.Max(filterWidth, singleWidth + S(12));
                    cardW = Math.Min(free, (filterWidth + gap) * 100 / 65 + 2 * inset);
                }
                else if(board!=null && board.IsVoucher)cardW=Math.Min(free,Math.Max(S(860),ideal+2*inset));
                else if(showTree)cardW=Math.Min(free,Math.Max(S(740),Math.Min(S(1250),(ideal+2*inset)*100/65)));
                else if(form is PL.frm_BasicSystemSettings)cardW=Math.Min(free,w*90/100);
                else if(results.Count==0 && ideal>S(760))cardW=free*90/100;
                else cardW=Math.Min(free,Math.Max(S(180),Math.Min(S(1100),ideal+2*inset)));
                int actionWidth = !fit && intact == null ? board?.ActionRowsWidth() ?? 0 : 0;
                int requiredInputWidth = showTree && UsesFinancialReportLayout ? Math.Max(ideal, actionWidth) : actionWidth;
                if (requiredInputWidth > 0)
                {
                    int contentWidth = showTree ? (int)Math.Ceiling((requiredInputWidth + gap + 1) / .65) : requiredInputWidth;
                    int availableWidth = sidePanel ? Math.Max(1, free * 65 / 100) : free;
                    cardW = Math.Min(availableWidth, Math.Max(cardW, contentWidth + 2 * inset));
                }
                int tabsH = 0;
                if (invoiceHistory != null)
                {
                    int preferredCardWidth = Math.Max(cardW, invoiceHistory.MinimumBarWidth + 2 * inset);
                    if (form is PL.frmDailySalse2)
                        preferredCardWidth = (int)Math.Round(preferredCardWidth * 1.20, MidpointRounding.AwayFromZero);
                    cardW = Math.Min(free, preferredCardWidth);
                    invoiceHistory.Tabs.Measure(new System.Windows.Size(double.PositiveInfinity, double.PositiveInfinity));
                    tabsH = Math.Max(S(30), (int)Math.Ceiling(invoiceHistory.Tabs.DesiredSize.Height * DeviceDpi / 96d));
                    AutoScroll = false;
                }
                if(ReportFiltersCollapsed && expandedFilterCardWidth>0)
                    cardW=Math.Min(free,Math.Max(cardW,expandedFilterCardWidth));
                int inner=Math.Max(1,cardW-2*inset);
                int x=sidePanel || detachedTree ? w-gap-cardW : (w-cardW)/2;
                int TreeWidth(int contentWidth)
                {
                    if (!showTree) return 0;
                    int width = (int)Math.Round(contentWidth * .35);
                    return requiredInputWidth == 0 ? width : Math.Min(width,
                        Math.Max(Math.Min(width, S(150)), contentWidth - gap - requiredInputWidth));
                }
                int treeW=TreeWidth(inner);
                int inputW=Math.Max(1,inner-(showTree?treeW+gap:0));
                int wanted=intact!=null?Math.Max(S(260),intact.GetPreferredSize(new Size(inner,0)).Height):board.HeightFor(inputW)+ArrangeReportMessages(inner,false);
                if(settings && intact is TableLayoutPanel settingsTable)
                {
                    var settingsRows=Descendants(intact).FirstOrDefault(n=>n.Name=="displayStyleEditors");
                    var footer=settingsTable.Controls.Cast<Control>().Where(n=>settingsTable.GetRow(n)>=2);
                    if(settingsRows!=null)wanted=settingsRows.GetPreferredSize(new Size(inner,0)).Height+
                        footer.Sum(n=>n.GetPreferredSize(new Size(inner,0)).Height+n.Margin.Vertical)+S(55);
                }
                if(intact!=null && !settings)wanted=Math.Max(1,h-titleH-2*gap-2*inset);
                int top=gap;
                int cardH=Math.Min(Math.Max(titleH+tabsH+S(35),h-2*gap-(results.Count>0 && !sidePanel?Math.Min(S(110),h/3):0)),titleH+tabsH+2*inset+wanted);
                if (invoiceHistory != null && invoiceHistory.Tabs.SelectedIndex == 1)
                {
                    ArrangeInvoiceHistory(gap, x, cardW, titleH, tabsH, h, cardH, free);
                    return;
                }
                cardBounds=new Rectangle(x,top,cardW,Math.Max(titleH+1,cardH));
                titleHost.SetBounds(x+1+ts.MarginLeft,top+1+ts.MarginTop,Math.Max(1,cardW-2-ts.MarginLeft-ts.MarginRight),Math.Max(1,titleH-ts.MarginTop-ts.MarginBottom));
                invoiceHistory?.TabHost.SetBounds(x + inset, top + titleH + S(3), inner, tabsH);
                viewport.AutoScroll = !fit || wanted > cardH - titleH - 2 * inset;
                viewport.SetBounds(x+inset,top+titleH+tabsH+inset,inner,Math.Max(1,cardH-titleH-tabsH-2*inset));
                if(wanted>viewport.Height && intact==null)
                {
                    inner=Math.Max(1,inner-SystemInformation.VerticalScrollBarWidth);
                    treeW=TreeWidth(inner);
                    inputW=Math.Max(1,inner-(showTree?treeW+gap:0));
                    wanted=board.HeightFor(inputW)+ArrangeReportMessages(inner,false);
                }
                fields.Size=new Size(inner,Math.Max(1,wanted));
                if(board!=null)
                {
                    int messageHeight=ArrangeReportMessages(inner,true);
                    board.SetBounds(showTree && !treeRight?treeW+gap:0,messageHeight,inputW,Math.Max(1,wanted-messageHeight));
                    if (UsesFinancialReportLayout) board.RefreshFinancialPeriodLayout();
                    if(showTree)
                    {
                        Control tabs=Descendants(board).FirstOrDefault(IsTab);
                        int y=messageHeight,th=board.Height;
                        if(treeRight && tabs!=null && tabs.IsHandleCreated && board.IsHandleCreated)
                        { y=board.Top+board.PointToClient(tabs.PointToScreen(Point.Empty)).Y; th=tabs.Height; }
                        tree.SetBounds(treeRight?inner-treeW:0,Math.Max(0,y),treeW,Math.Max(1,th));
                    }
                }
                ledgerBounds=Rectangle.Empty;
                if(results.Count>0)
                {
                    int y=sidePanel?gap:cardBounds.Bottom+gap;
                    ledgerBounds=new Rectangle(gap,y,sidePanel?Math.Max(1,x-2*gap):free,Math.Max(1,h-gap-y));
                    var area=Rectangle.Inflate(ledgerBounds,-S(6),-S(6));
                    for(int i=0;i<results.Count;i++)
                    {
                        int l=area.Left+area.Width*i/results.Count,r=area.Left+area.Width*(i+1)/results.Count;
                        results[i].SetBounds(l,area.Top,Math.Max(1,r-l),Math.Max(1,area.Height));
                    }
                }
                Invalidate();
            }finally{arranging=false;}
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if(ClientSize.Width<1 || ClientSize.Height<1)return;
            using(var bg=new LinearGradientBrush(ClientRectangle,Color.FromArgb(246,248,254),Color.FromArgb(225,235,250),40f))
                e.Graphics.FillRectangle(bg,ClientRectangle);
            e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;
            Frame(e.Graphics,cardBounds,Paper);
            if (!ledgerBounds.IsEmpty)
            {
                Frame(e.Graphics,ledgerBounds,Color.FromArgb(242,246,254));
                if (UsesStandardVoucherLayout && ledgerBounds.Width > VoucherPixels(20) && ledgerBounds.Height > VoucherPixels(20))
                {
                    var rim = Rectangle.Inflate(ledgerBounds, -VoucherPixels(RecordPage.LedgerInset), -VoucherPixels(RecordPage.LedgerInset));
                    using (var outline = Round(rim, VoucherPixels(5)))
                    using (var brush = new SolidBrush(Color.FromArgb(216,231,251)))
                    using (var pen = new Pen(Color.FromArgb(174,197,228)))
                    {
                        e.Graphics.FillPath(brush, outline);
                        e.Graphics.DrawPath(pen, outline);
                    }
                }
            }
        }
        private void Frame(Graphics g,Rectangle r,Color fill)
        {
            if(r.Width<6 || r.Height<6)return;
            for(int i=3;i>=0;i--)
            {
                var rect=r;rect.Offset(0,i);rect.Inflate(i/2,i/2);
                using(var path=Round(rect,UsesStandardVoucherLayout ? VoucherPixels(9) : S(8)))
                using(var brush=new SolidBrush(i==0?fill:Color.FromArgb(18,52,88,136)))
                {g.FillPath(brush,path);if(i==0)using(var pen=new Pen(Color.FromArgb(157,184,219)))g.DrawPath(pen,path);}
            }
        }
        internal static GraphicsPath Round(Rectangle r,int radius)
        {
            int d=Math.Max(1,Math.Min(radius*2,Math.Min(r.Width-1,r.Height-1)));
            var p=new GraphicsPath();p.AddArc(r.Left,r.Top,d,d,180,90);p.AddArc(r.Right-d-1,r.Top,d,d,270,90);
            p.AddArc(r.Right-d-1,r.Bottom-d-1,d,d,0,90);p.AddArc(r.Left,r.Bottom-d-1,d,d,90,90);p.CloseFigure();return p;
        }
    }
}
