using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using dataAcess.Presentation;

internal static partial class MenuLayoutRegression
{
    private static void StatementDrain(RecordPage page)
    {
        System.Windows.Forms.Application.DoEvents();
        page.UpdateLayout();
        page.Dispatcher.Invoke(DispatcherPriority.ApplicationIdle, new Action(delegate { }));
        System.Windows.Forms.Application.DoEvents();
    }

    private static void CaptureStatement(FrameworkElement page, string target)
    {
        var image = new RenderTargetBitmap((int)Math.Ceiling(page.ActualWidth), (int)Math.Ceiling(page.ActualHeight), 96, 96, PixelFormats.Pbgra32);
        image.Render(page);
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(image));
        using (var stream = File.Create(target)) encoder.Save(stream);
    }

    private static FrameworkElement LedgerFrame(RecordPage page)
    {
        FrameworkElement element = page.Records;
        while (!(element is Border)) element = (FrameworkElement)VisualTreeHelper.GetParent(element);
        return element;
    }

    private static void StatementCheckLayout(RecordPage page, string context)
    {
        var view = page.Fields;
        var tree = (TreeView)view.FindName("treeVew");
        var tabs = (TabControl)view.FindName("superTabControl1");
        var button = (Button)view.FindName(tabs.SelectedIndex == 0 ? "btnRefersh" : "btnRefresh2");
        var exit = (Button)view.FindName(tabs.SelectedIndex == 0 ? "btnClose" : "buttonX6");
        var ledger = LedgerFrame(page);
        Rect treeBounds = StatementBounds(tree, page);
        Rect tabsBounds = StatementBounds(tabs, page);
        Rect ledgerBounds = StatementBounds(ledger, page);
        FrameworkElement viewport = tree;
        while (!(viewport is ScrollContentPresenter)) viewport = (FrameworkElement)VisualTreeHelper.GetParent(viewport);
        Rect visibleTree = Rect.Intersect(treeBounds, StatementBounds(viewport, page));
        Check(treeBounds.Left >= tabsBounds.Right - 1 && treeBounds.Height > 110, context + " account tree to the right of the tabs");
        Check(Math.Abs(treeBounds.Top - tabsBounds.Top) < 2 && Math.Abs(treeBounds.Height - tabsBounds.Height) < 2, context + " tree and filters use the same bounds");
        Check(button.ActualWidth >= button.MinWidth - 1 && exit.ActualWidth >= exit.MinWidth - 1, context + " refresh and exit fit");
        Check(!visibleTree.IsEmpty && ledgerBounds.Top >= visibleTree.Bottom - 1 && ledgerBounds.Height >= 85 &&
            ledgerBounds.Bottom >= page.ActualHeight - 15, context + " ledger uses the space below the card " + ledgerBounds);
        Check(ledger.ActualWidth >= page.ActualWidth - 38, context + " ledger fills the host width");
        Check(Math.Abs((treeBounds.Right + tabsBounds.Left) / 2 - page.ActualWidth / 2) < 12, context + " card is centered");
    }

    private static CheckBox StatementTreeOption(RecordPage page)
    {
        var tabs = (TabControl)page.Fields.FindName("superTabControl1");
        return (CheckBox)tabs.Template.FindName("IncludeAccountTree", tabs);
    }

    private static System.Windows.Forms.Form StatementWithSettings(Assembly data, string path)
    {
        return (System.Windows.Forms.Form)Activator.CreateInstance(data.GetType("dataAcess.forms.frmAccountsReports", true),
            BindingFlags.Instance | BindingFlags.NonPublic, null, new object[] { false, path }, null);
    }

    private static int ReadStatementPreference(Assembly data, string path, bool expected)
    {
        using (var form = StatementWithSettings(data, path))
        {
            var page = ((IRecordPageHost)form).Page;
            bool actual = StatementTreeOption(page).IsChecked == true;
            var tree = (TreeView)page.Fields.FindName("treeVew");
            bool embedded = ReferenceEquals(tree.Parent, page.Fields.FindName("FieldsLayout"));
            return actual == expected && embedded == expected ? 0 : 1;
        }
    }

    private static void CheckStatementPreferenceProcess(string path, bool expected)
    {
        var start = new ProcessStartInfo
        {
            FileName = Assembly.GetExecutingAssembly().Location,
            Arguments = "\"" + Path.GetDirectoryName(product.Location) + "\" \"" + Path.GetDirectoryName(path) +
                "\" --statement-layout-read \"" + path + "\" " + expected,
            UseShellExecute = false, CreateNoWindow = true, WindowStyle = ProcessWindowStyle.Hidden,
            RedirectStandardOutput = true, RedirectStandardError = true
        };
        using (var process = Process.Start(start))
        {
            bool exited = process.WaitForExit(20000);
            Check(exited && process.ExitCode == 0, "statement preference survives a new process: embedded=" + expected);
            if (!exited) process.Kill();
            else if (process.ExitCode != 0) Console.Error.WriteLine(process.StandardError.ReadToEnd());
        }
    }

    private static void VerifyStatementPersistence(Assembly data, string output)
    {
        string path = Path.Combine(output, "statement-settings-fixture-" + Guid.NewGuid().ToString("N") + ".xml");
        try
        {
            using (var form = StatementWithSettings(data, path))
            {
                var option = StatementTreeOption(((IRecordPageHost)form).Page);
                Check(option.IsChecked == true, "statement tree is embedded by default without saved settings");
                typeof(ToggleButton).GetMethod("OnClick", flags).Invoke(option, null);
                Check(option.IsChecked == false && File.ReadAllText(path).Contains(">false<"), "unchecking saves the detached preference immediately");
            }
            using (var reopened = StatementWithSettings(data, path))
                Check(StatementTreeOption(((IRecordPageHost)reopened).Page).IsChecked == false, "reopening the statement restores detached mode");
            CheckStatementPreferenceProcess(path, false);
            using (var form = StatementWithSettings(data, path))
            {
                var option = StatementTreeOption(((IRecordPageHost)form).Page);
                typeof(ToggleButton).GetMethod("OnClick", flags).Invoke(option, null);
                Check(option.IsChecked == true && File.ReadAllText(path).Contains(">true<"), "checking replaces the saved preference with embedded mode");
            }
            CheckStatementPreferenceProcess(path, true);
            File.WriteAllText(path, "<AccountStatementLayout/>");
            Check(ReadStatementPreference(data, path, true) == 0, "missing preference defaults to embedded mode");
            File.WriteAllText(path, "<AccountStatementLayout>");
            Check(ReadStatementPreference(data, path, true) == 0, "invalid settings fall back to embedded mode");
        }
        finally
        {
            if (File.Exists(path)) File.Delete(path);
        }
    }

    private static void StatementDetachedLayout(RecordPage page, string context)
    {
        var screen = (Grid)page.Parent;
        var tree = (TreeView)page.Fields.FindName("treeVew");
        var treeHost = (FrameworkElement)tree.Parent;
        Rect treeBounds = StatementBounds(treeHost, screen);
        Rect pageBounds = StatementBounds(page, screen);
        Rect ledgerBounds = StatementBounds(LedgerFrame(page), screen);
        Check(Math.Abs(treeBounds.Width - screen.ActualWidth * .2) < 2, context + " detached tree uses 20 percent of the screen");
        Check(Math.Abs(treeBounds.Top) < 2 && Math.Abs(treeBounds.Bottom - screen.ActualHeight) < 2,
            context + " detached tree fills the screen height");
        Check(Math.Abs(pageBounds.Width - screen.ActualWidth * .8) < 2 && Math.Abs(treeBounds.Left - pageBounds.Right) < 2,
            context + " fields and records use the remaining 80 percent");
        Check(ledgerBounds.Right <= treeBounds.Left + 1 && ledgerBounds.Width >= pageBounds.Width - 38,
            context + " records fill the area beside the tree without overlap");
        Check(ledgerBounds.Height >= 85 && ledgerBounds.Bottom >= screen.ActualHeight - 15,
            context + " records keep the remaining height");
        Check(Math.Abs(tree.LayoutTransform.Value.M11 - page.LayoutTransform.Value.M11) < .001,
            context + " detached tree follows the page design scale");
        Check(tree.Parent != page.Fields && double.IsNaN(tree.Height), context + " detached tree has an independent scrolling viewport");
    }

    private static void VerifyStatementOption(RecordPage page, string context)
    {
        var option = StatementTreeOption(page);
        var tabs = (TabControl)page.Fields.FindName("superTabControl1");
        Rect optionBounds = StatementBounds(option, page);
        Rect firstTab = StatementBounds((FrameworkElement)tabs.Items[0], page);
        Rect lastTab = StatementBounds((FrameworkElement)tabs.Items[1], page);
        Check(option.IsVisible && Convert.ToString(option.Content) == "تضمين شجرة الحسابات", context + " tree option is available on both tabs");
        Check(optionBounds.Right <= lastTab.Left + 2 && Math.Abs(optionBounds.Top - firstTab.Top) < firstTab.Height,
            context + " tree option sits to the left of the tab titles");
    }

    private static void VerifyStatementReferenceRows(RecordPage page, bool single)
    {
        var periodChoice = (ComboBox)page.Fields.FindName(single ? "cmbShowType2" : "cmbShowType1");
        int selected = periodChoice.SelectedIndex;
        periodChoice.SelectedIndex = 2;
        StatementDrain(page);
        Func<string, Rect> bounds = name => StatementBounds((FrameworkElement)page.Fields.FindName(name), page);
        const double tolerance = 3;
        if (!single)
        {
            var report = bounds("cmbRptType1");
            var currency = bounds("cmbCurrency1");
            var from = bounds("dtp_1");
            var to = bounds("dtpTo_1");
            var accountType = bounds("cmbAccountType");
            var period = bounds("cmbShowType1");
            Check(Math.Abs(report.Top - currency.Top) < tolerance && report.Left >= currency.Right - tolerance &&
                report.Width > currency.Width * 2, "all accounts: wide report selector next to currency");
            Check(Math.Abs(from.Top - period.Top) < tolerance && Math.Abs(period.Top - accountType.Top) < tolerance &&
                from.Right <= period.Left + tolerance && period.Right <= accountType.Left + tolerance,
                "all accounts: date, period and account filter ordered across the middle row");
            Check(Math.Abs(to.Left - from.Left) < tolerance && to.Top > from.Bottom &&
                to.Width <= report.Width / 2, "all accounts: both dates aligned in the left column");
            var refresh = bounds("btnRefersh");
            var exit = bounds("btnClose");
            Check(Math.Abs(refresh.Top - exit.Top) < tolerance && Math.Abs(exit.Left - currency.Left) < tolerance + 3 &&
                refresh.Right > bounds("btnPrintAll1").Right && bounds("btnPrintAll1").Right > bounds("btnPrintOne1").Right,
                "all accounts: exit on the left and refresh and print group on the right");
            VerifyStatementChecks(page, new[] { "chkShowEradatDetails", "chkHideEradat", "chkHideZero" });
        }
        else
        {
            var document = bounds("cmbDoc");
            var currency = bounds("cmbCurrency2");
            var accounts = bounds("lbxAccounts");
            var refresh = bounds("btnRefresh2");
            var edit = bounds("btnEditDoc");
            var match = bounds("btnEditDoc2");
            var exit = bounds("buttonX6");
            var period = bounds("cmbShowType2");
            var from = bounds("dtp_2");
            var to = bounds("dtpTo_2");
            Check(document.Right <= currency.Left + tolerance && Math.Abs(document.Top - currency.Top) < tolerance &&
                Math.Abs(accounts.Left - document.Left) < tolerance && Math.Abs(accounts.Bottom - exit.Bottom) < 7,
                "single account: document, search and account list occupy the left column");
            Check(Math.Abs(period.Top - from.Top) < tolerance && Math.Abs(from.Top - to.Top) < tolerance &&
                to.Right <= from.Left + tolerance && from.Right <= period.Left + tolerance,
                "single account: both dates and period selector share a row");
            VerifyStatementChecks(page, new[] { "chkWithDetials", "chkWithoutBackAmount", "chkInvoiceDetails" });
            Check(refresh.Left > accounts.Right - tolerance && Math.Abs(refresh.Top - bounds("btnPrintOne2").Top) < tolerance &&
                edit.Top > refresh.Bottom && Math.Abs(edit.Top - exit.Top) < tolerance &&
                exit.Right <= match.Left + tolerance && match.Right <= edit.Left + tolerance,
                "single account: actions occupy two rows beside the account list");
        }
        periodChoice.SelectedIndex = selected;
        StatementDrain(page);
    }

    private static void VerifyStatementDateVisibility(RecordPage page, int tab)
    {
        var view = page.Fields;
        string suffix = tab == 0 ? "1" : "2";
        var period = (ComboBox)view.FindName("cmbShowType" + suffix);
        var from = (DateSelector)view.FindName("dtp_" + suffix);
        var end = (DateSelector)view.FindName("dtpTo_" + suffix);
        var frame = (FrameworkElement)view.FindName(tab == 0 ? "AllEnd" : "SingleEnd");
        var option = StatementTreeOption(page);
        DateTime initialFrom = from.Value, initialEnd = end.Value;
        int initialMode = period.SelectedIndex;
        foreach (bool embedded in new[] { true, false })
        {
            option.IsChecked = embedded;
            foreach (int mode in new[] { 0, 2, 1, 2, 3, 2, 4, 0 })
            {
                period.SelectedIndex = mode;
                StatementDrain(page);
                string context = "statement tab " + tab + " embedded=" + embedded + " mode=" + mode;
                Check(from.IsVisible, context + " retains the first date");
                Check(frame.Visibility == (mode == 2 ? Visibility.Visible : Visibility.Collapsed) && end.IsVisible == (mode == 2),
                    context + " shows the complete end-date field only for a range");
                Check(end.IsEnabled == (mode == 2), context + " end-date editing follows range mode");
                Check(from.Value == initialFrom && end.Value == initialEnd, context + " preserves both dates while switching");
            }
        }
        option.IsChecked = true;
        period.SelectedIndex = initialMode;
        StatementDrain(page);
    }

    private static void VerifyStatementChecks(RecordPage page, string[] names)
    {
        var checks = names.Select(name => (CheckBox)page.Fields.FindName(name)).ToArray();
        Rect panelBounds = StatementBounds((FrameworkElement)checks[0].Parent, page);
        for (int index = 0; index < checks.Length; index++)
        {
            Rect current = StatementBounds(checks[index], page);
            Check(current.Left >= panelBounds.Left - 1 && current.Right <= panelBounds.Right + 1 &&
                current.Top >= panelBounds.Top - 1 && current.Bottom <= panelBounds.Bottom + 1,
                checks[index].Name + " fits naturally within the wrapping options row");
            for (int previous = 0; previous < index; previous++)
            {
                Rect overlap = Rect.Intersect(current, StatementBounds(checks[previous], page));
                Check(overlap.IsEmpty || overlap.Width < 1 || overlap.Height < 1, checks[index].Name + " does not overlap another option");
            }
        }
    }

    private static Rect StatementBounds(FrameworkElement element, FrameworkElement page)
    {
        return element.TransformToAncestor(page).TransformBounds(new Rect(new Point(0, 0), element.RenderSize));
    }

    private static void VerifyStatementActions(System.Windows.Forms.Form form, RecordPage page)
    {
        FrameworkElement view = page.Fields;
        var tabs = (TabControl)view.FindName("superTabControl1");
        var period = (ComboBox)view.FindName("cmbShowType2");
        var currency = (ComboBox)view.FindName("cmbCurrency2");
        var end = (DateSelector)view.FindName("dtpTo_2");
        var from = (DateSelector)view.FindName("dtp_2");
        tabs.SelectedIndex = 1;
        VerifyStatementDateVisibility(page, 1);
        tabs.SelectedIndex = 0;
        VerifyStatementDateVisibility(page, 0);
        tabs.SelectedIndex = 1;
        period.SelectedIndex = 3;
        Check(((FrameworkElement)view.FindName("SingleEnd")).Visibility == Visibility.Collapsed && !end.IsEnabled && from.PeriodFormat == DatePeriodFormat.Month,
            "statement month collapses the end-date field");
        period.SelectedIndex = 4;
        Check(from.PeriodFormat == DatePeriodFormat.Year, "statement year has a yearly editor");
        currency.SelectedIndex = 1;
        var detailed = (CheckBox)view.FindName("chkWithDetials");
        Check(detailed.IsChecked == true && detailed.IsEnabled && period.SelectedIndex == 1, "detailed report enables the existing detail defaults");
        currency.SelectedIndex = 0;
        Check(detailed.IsChecked == false && !detailed.IsEnabled && period.SelectedIndex == 0, "aggregate report resets detail controls");

        DataTable accounts = new DataTable();
        foreach (string name in new[] { "id", "fatherID", "accountName", "accountNumber", "fatherNumber", "accounttype" }) accounts.Columns.Add(name);
        accounts.Rows.Add("1", "0", "الأصول", "1", "0", "رئيسي");
        accounts.Rows.Add("2", "1", "عميل تجريبي", "11", "1", "فرعي");
        Type nodeType = form.GetType().Assembly.GetType("dataAcess.forms.StatementAccountNode", true);
        object root = nodeType.GetMethod("Build", flags).Invoke(null, new object[] { accounts });
        form.GetType().GetMethod("PublishBranch", flags).Invoke(form, new[] { root, accounts.Select("id='2'").CopyToDataTable() });
        var list = (ListBox)view.FindName("lbxAccounts");
        Check(list.Items.Count == 1, "statement lists the checked leaf account");
        object parent = ((System.Collections.IList)nodeType.GetProperty("Children").GetValue(root, null))[0];
        VerifyStatementTree(page, root, parent);
        var treeControl = (TreeView)view.FindName("treeVew");
        object treeSource = treeControl.ItemsSource;
        var treeOption = StatementTreeOption(page);
        nodeType.GetProperty("Expanded").SetValue(parent, true, null);
        treeOption.IsChecked = false;
        StatementDrain(page);
        Check(ReferenceEquals(treeSource, treeControl.ItemsSource) && (bool)nodeType.GetProperty("Expanded").GetValue(parent, null),
            "detaching preserves the original tree and expanded branch");
        treeOption.IsChecked = true;
        StatementDrain(page);
        Check(ReferenceEquals(treeControl, view.FindName("treeVew")) && (bool)nodeType.GetProperty("Checked").GetValue(parent, null),
            "reembedding keeps the tree control and checked accounts");
        nodeType.GetProperty("Checked").SetValue(parent, false, null);
        form.GetType().GetMethod("getLstAccounts", flags).Invoke(form, null);
        Check(list.Items.Count == 0, "unchecking a branch clears its account list");
        nodeType.GetProperty("Checked").SetValue(parent, true, null);
        form.GetType().GetMethod("getLstAccounts", flags).Invoke(form, null);
        Check(list.Items.Count == 1, "checking a branch restores its account list");

        var results = new DataTable();
        foreach (string name in new[] { "مدين", "دائن", "الرصيد", "حالته", "العملة", "العملية", "رقمها", "التاريخ", "البيان", "Conf", "EntryID", "Currency" }) results.Columns.Add(name);
        results.Rows.Add("125", "", "125", "عليه", "يمني", "قبض عملاء", "31", "4/12/2026", "سجل تجريبي", "0", "42", "يمني");
        GridSummaryRows.Mark(results.Rows.Add("", "125", "الرصيد", "", "", "", "", "", "الرصيد عليكم", "-1", "", ""));
        form.GetType().GetMethod("BindLedger", flags).Invoke(form, new object[] { results });
        Check(page.Records.Columns.Count == 9 && page.Records.Items.Count == 2, "statement binds data and hides metadata columns");
        CheckWpfRecordCellAppearance(page, "Account statement");
        page.Records.CurrentCell = new DataGridCellInfo(results.DefaultView[0], page.Records.Columns[0]);
        page.Records.SelectedCells.Add(page.Records.CurrentCell);
        object recordSource = page.Records.ItemsSource;
        var currentCell = page.Records.CurrentCell;
        int selectedCurrency = currency.SelectedIndex;
        treeOption.IsChecked = false;
        StatementDrain(page);
        Check(ReferenceEquals(recordSource, page.Records.ItemsSource) && page.Records.CurrentCell.Equals(currentCell) &&
            currency.SelectedIndex == selectedCurrency, "detaching preserves loaded records, selected document and filters");
        treeOption.IsChecked = true;
        StatementDrain(page);
        var button = (RecordButton)view.FindName("btnEditDoc");
        var match = (RecordButton)view.FindName("btnEditDoc2");
        Check(button.IsEnabled && match.IsEnabled, "record selection enables edit and matching");
        StatementDocument opened = null;
        StatementDocuments.OpenRequested = delegate(StatementDocument doc) { opened = doc; return true; };
        try { button.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent)); }
        finally { StatementDocuments.OpenRequested = null; }
        Check(opened != null && opened.EntryId == 42 && opened.Number == 31 && opened.Type == "قبض عملاء" && opened.Date == new DateTime(2026, 12, 4),
            "edit document forwards the exact selected entry and date");
        var prints = (DataRow[])form.GetType().GetMethod("PrintRows", flags).Invoke(form, new object[] { 1 });
        Check(prints.Length == 1 && ReferenceEquals(prints[0], results.Rows[0]), "print selected maps cells to unique selected rows");
        page.Records.CurrentCell = new DataGridCellInfo(results.DefaultView[1], page.Records.Columns[0]);
        Check(!button.IsEnabled && !match.IsEnabled, "summary rows cannot initiate editing or matching");
        ((dataAcess.IHostedFormPermissions)form).ApplyRestrictedControls(new[] { "btnEditDoc", "chkWithDetials" });
        currency.SelectedIndex = 1;
        page.Records.CurrentCell = new DataGridCellInfo(results.DefaultView[0], page.Records.Columns[0]);
        Check(!button.IsEnabled && !detailed.IsEnabled, "permissions still apply after rebinding and selection");
    }

    private static void VerifyStatementTree(RecordPage page, object root, object parent)
    {
        var tree = (TreeView)page.Fields.FindName("treeVew");
        StatementDrain(page);
        var rootItem = (TreeViewItem)tree.ItemContainerGenerator.ContainerFromItem(root);
        var parentItem = (TreeViewItem)rootItem.ItemContainerGenerator.ContainerFromItem(parent);
        var expander = (ToggleButton)parentItem.Template.FindName("NodeExpander", parentItem);
        Check(expander.IsVisible && expander.IsChecked == false &&
            StatementVisual<FrameworkElement>(parentItem, "FolderIcon", true) != null,
            "statement tree: collapsed parent shows a plus and a folder");
        typeof(ToggleButton).GetMethod("OnClick", flags).Invoke(expander, null);
        StatementDrain(page);
        var childItem = (TreeViewItem)parentItem.ItemContainerGenerator.ContainerFromIndex(0);
        Check(parentItem.IsExpanded && expander.IsChecked == true && childItem != null &&
            StatementVisual<FrameworkElement>(childItem, "UserIcon", true) != null &&
            StatementVisual<FrameworkElement>(childItem, "FolderIcon", true) == null,
            "statement tree: expand control reveals the leaf user icon");
        Check(StatementVisual<FrameworkElement>(parentItem, "BranchGuides", true) != null,
            "statement tree: folder has classic branch guides");
    }

    private static void VerifyPopulatedStatement(System.Windows.Forms.Form form, RecordPage page, System.Drawing.Size viewport, string output)
    {
        var tabs = (TabControl)page.Fields.FindName("superTabControl1");
        var option = StatementTreeOption(page);
        var tree = (TreeView)page.Fields.FindName("treeVew");
        var source = new DataTable();
        foreach (string name in new[] { "id", "fatherID", "accountName", "accountNumber", "fatherNumber", "accounttype" }) source.Columns.Add(name);
        string[] names = { "الأصول", "الخصوم", "المصروفات", "الإيرادات" };
        for (int index = 0; index < names.Length; index++)
            source.Rows.Add(index + 1, "0", names[index], index + 1, "0", "رئيسي");
        for (int account = 10; account < 130; account++)
            source.Rows.Add(account, "1", "حساب تجريبي " + account, "1" + account, "1", "فرعي");
        Type nodeType = form.GetType().Assembly.GetType("dataAcess.forms.StatementAccountNode", true);
        object root = nodeType.GetMethod("Build", flags).Invoke(null, new object[] { source });
        form.GetType().GetMethod("PublishBranch", flags).Invoke(form, new[] { root, source.Select("accounttype='فرعي'").CopyToDataTable() });
        var results = new DataTable();
        foreach (string name in new[] { "مدين", "دائن", "الرصيد", "حالته", "العملة", "العملية", "رقمها", "التاريخ", "البيان", "Conf", "EntryID", "Currency" }) results.Columns.Add(name);
        for (int index = 0; index < 120; index++)
            results.Rows.Add("125", "", "125", "عليه", "يمني", "قبض عملاء", index + 1, "5/12/2026", "سجل تجريبي للتحقق من التخطيط", "0", index + 1, "يمني");
        Apply(form, 9, 80);
        foreach (bool include in new[] { true, false })
        {
            option.IsChecked = include;
            for (int tabIndex = 0; tabIndex < 2; tabIndex++)
            {
                tabs.SelectedIndex = tabIndex;
                form.GetType().GetMethod("BindLedger", flags).Invoke(form, new object[] { results });
                StatementDrain(page);
                var scroll = FindScrollViewer(page.Records);
                Check(scroll != null && scroll.ScrollableHeight > 0, "populated statement scrolls rows inside the grid, embedded=" + include);
                object parent = ((System.Collections.IList)nodeType.GetProperty("Children").GetValue(root, null))[0];
                nodeType.GetProperty("Expanded").SetValue(parent, true, null);
                StatementDrain(page);
                var treeScroll = FindScrollViewer(tree);
                Check(treeScroll != null && treeScroll.ScrollableHeight > 0, "expanded accounts scroll inside the tree, embedded=" + include);
                nodeType.GetProperty("Expanded").SetValue(parent, false, null);
                StatementDrain(page);
                if (!include) StatementDetachedLayout(page, "populated statement tab " + tabIndex);
                if (viewport.Width == 1600)
                    CaptureStatement((Grid)page.Parent, Path.Combine(output, "statement-" + (include ? "embedded" : "detached") + "-tab-" + tabIndex + ".png"));
            }
        }
        option.IsChecked = true;
        tabs.SelectedIndex = 0;
        form.GetType().GetMethod("BindLedger", flags).Invoke(form, new object[] { results });
        StatementDrain(page);
        Check(page.Records.Items.Count == 120, "switching populated layouts retains every record");
    }

    private static ScrollViewer FindScrollViewer(DependencyObject root)
    {
        var scroll = root as ScrollViewer;
        if (scroll != null) return scroll;
        for (int index = 0; index < VisualTreeHelper.GetChildrenCount(root); index++)
        {
            var match = FindScrollViewer(VisualTreeHelper.GetChild(root, index));
            if (match != null) return match;
        }
        return null;
    }

    private static T StatementVisual<T>(DependencyObject root, string name, bool visible) where T : FrameworkElement
    {
        var match = root as T;
        if (match != null && match.Name == name && (!visible || match.IsVisible)) return match;
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = StatementVisual<T>(VisualTreeHelper.GetChild(root, i), name, visible);
            if (child != null) return child;
        }
        return null;
    }

    private static bool RunWpfAccountStatement(System.Windows.Forms.Form form, System.Drawing.Size viewport, float[] points, string output)
    {
        var host = form as IRecordPageHost;
        if (host == null || form.Name != "frmAccountsReports") return false;
        var page = host.Page;
        Check(form.Controls.Count == 1 && form.Controls[0] is System.Windows.Forms.Integration.ElementHost, "statement owns one WPF host");
        foreach (int designPercent in new[] { 100, 80, 70 })
        foreach (float size in points)
        {
            Apply(form, size, designPercent);
            string context = "WPF statement " + viewport.Width + "x" + viewport.Height + "/" + size + "/" + designPercent;
            var tabs = (TabControl)page.Fields.FindName("superTabControl1");
            for (int i = 0; i < 2; i++)
            {
                tabs.SelectedIndex = i;
                Apply(form, size, designPercent);
                StatementDrain(page);
                StatementCheckLayout(page, context + " tab " + i);
                VerifyStatementOption(page, context + " tab " + i);
                if (viewport.Width == 1280 && size == 9 && designPercent == 100)
                {
                    VerifyStatementReferenceRows(page, i == 1);
                    CaptureStatement(page, Path.Combine(output, "account-statement-wpf-tab-" + i + ".png"));
                }
                var period = (ComboBox)page.Fields.FindName("cmbShowType" + (i + 1));
                int selectedPeriod = period.SelectedIndex;
                period.SelectedIndex = 2;
                StatementDrain(page);
                StatementCheckLayout(page, context + " range tab " + i);
                if(i==1)
                {
                    var start=(DateSelector)page.Fields.FindName("dtp_2");
                    var end=(DateSelector)page.Fields.FindName("dtpTo_2");
                    var mode=(ComboBox)page.Fields.FindName("cmbShowType2");
                    Point startAt=start.TransformToAncestor(page).Transform(new Point(0,0));
                    Point endAt=end.TransformToAncestor(page).Transform(new Point(0,0));
                    Point modeAt=mode.TransformToAncestor(page).Transform(new Point(0,0));
                    Check(start.IsVisible && end.IsVisible && endAt.X+end.ActualWidth<=startAt.X+1 && startAt.X+start.ActualWidth<=modeAt.X+1,context+": range starts on the right beside the mode, and ends on the left");
                }
                if (viewport.Width == 1280 && size == 9 && designPercent == 100)
                    CaptureStatement(page, Path.Combine(output, "account-statement-range-tab-" + i + ".png"));
                period.SelectedIndex = selectedPeriod;
                var option = StatementTreeOption(page);
                option.IsChecked = false;
                StatementDrain(page);
                StatementDetachedLayout(page, context + " tab " + i);
                VerifyStatementOption(page, context + " detached tab " + i);
                if (viewport.Width == 1280 && size == 9 && designPercent == 100)
                    CaptureStatement((Grid)page.Parent, Path.Combine(output, "account-statement-detached-tab-" + i + ".png"));
                period.SelectedIndex = 2;
                StatementDrain(page);
                StatementDetachedLayout(page, context + " detached range tab " + i);
                if (viewport.Width == 1280 && size == 9 && designPercent == 100)
                    CaptureStatement((Grid)page.Parent, Path.Combine(output, "account-statement-detached-range-tab-" + i + ".png"));
                period.SelectedIndex = selectedPeriod;
                option.IsChecked = true;
                StatementDrain(page);
            }
        }
        VerifyStatementActions(form, page);
        VerifyPopulatedStatement(form, page, viewport, output);
        return true;
    }
}
