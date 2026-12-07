using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Threading;
using System.Windows.Forms;
using dataAcess.Presentation;
using Wpf = System.Windows;
using W = System.Windows.Controls;

internal static partial class MenuLayoutRegression
{
    private static W.UserControl CustomerView(Form form)
    {
        return (W.UserControl)form.GetType().GetField("view", flags).GetValue(form);
    }

    private static T Part<T>(W.UserControl view, string name) where T : class
    {
        return (T)view.FindName(name);
    }

    private static void DrainWpf()
    {
        Dispatcher.CurrentDispatcher.Invoke(DispatcherPriority.ApplicationIdle, new Action(delegate { }));
        Application.DoEvents();
    }

    private static DataTable Choices(string caption)
    {
        var table = new DataTable();
        table.Columns.Add("id", typeof(long)); table.Columns.Add("name");
        table.Rows.Add(1L, caption); table.Rows.Add(2L, caption + " ٢");
        return table;
    }

    private static void SeedChoices(Form form)
    {
        foreach (string name in new[] { "cmbCurrencies", "cmbBranch" })
        {
            var source = (ComboBox)Named(form, name);
            source.DataSource = Choices(name == "cmbCurrencies" ? "يمني" : "<كافة الفروع>");
            source.DisplayMember = "name"; source.ValueMember = "id"; source.SelectedIndex = 0;
        }
        var accounts = new DataTable();
        accounts.Columns.Add("id", typeof(long)); accounts.Columns.Add("accountName");
        accounts.Columns.Add("accountNumber"); accounts.Columns.Add("fatherNumber");
        accounts.Rows.Add(1L, "الصندوق الرئيسي", "121101", "1211");
        accounts.Rows.Add(2L, "حساب العميل", "122001", "1220");
        string[] names = form.Name == "frmSpending" ? new[] { "cmbFund", "cmbAccount" } : new[] { "cmbFromAccount", "cmbToAccount" };
        foreach (string name in names)
        {
            var source = (ComboBox)Named(form, name);
            source.DataSource = accounts.Copy(); source.DisplayMember = "accountName"; source.ValueMember = "id";
            source.SelectedIndex = name == names[0] ? 0 : 1;
        }
        var mode = (ComboBox)Named(form, "cmbShowType");
        var date = (DateTimePicker)Named(form, "dtpShow");
        var modes = new DataTable();
        modes.Columns.Add("thevalue"); modes.Columns.Add("theText");
        modes.Rows.Add("0", "عرض حسب تاريخ"); modes.Rows.Add("1", "عرض كافة السجلات");
        Type dataClass = form.GetType().Assembly.GetType("dataAcess.dataClass", true);
        FieldInfo modeTable = dataClass.GetField("dtShowTypes", flags);
        object previousModes = modeTable.GetValue(null);
        modeTable.SetValue(null, modes);
        try
        {
            dataClass.GetMethod("ComboboxShowType", flags, null,
                new[] { mode.GetType().MakeByRefType(), typeof(DateTimePicker).MakeByRefType(), typeof(bool) }, null)
                .Invoke(null, new object[] { mode, date, true });
        }
        finally { modeTable.SetValue(null, previousModes); }
        date.Value = new DateTime(2026, 12, 4);
        ((DateTimePicker)Named(form, "dtpDate")).Value = date.Value;
        ((TextBox)Named(form, "txtAmount")).Text = "1250.5";
        ((TextBox)Named(form, "txtNumber")).Text = "25";
        ((TextBox)Named(form, "txtNote")).Text = "ملاحظات تجريبية";
    }

    private static void SeedReference(Form form)
    {
        W.UserControl view = CustomerView(form);
        var currency = Part<W.ComboBox>(view, "Currency"); currency.Items.Add("يمني"); currency.SelectedIndex = 0;
        var branch = Part<W.ComboBox>(view, "Branch"); branch.Items.Add("<كافة الفروع>"); branch.SelectedIndex = 0;
        Part<NumberBox>(view, "Amount").Text = "1250.5";
        Part<NumberBox>(view, "Number").Text = "25";
        Part<DateSelector>(view, "EntryDate").Value = new DateTime(2026, 12, 4);
        Part<RecordFilter>(view, "Filter").Date.Value = new DateTime(2026, 12, 4);
        var mode = Part<RecordFilter>(view, "Filter").Mode;
        mode.Items.Add("عرض حسب تاريخ"); mode.Items.Add("عرض كافة السجلات"); mode.SelectedIndex = 0;
        Part<AccountEntry>(view, "Fund").Choose(new Station_System.PL.DailySalesPaymentAccount(1L, "121101", "الصندوق الرئيسي", "1211"));
        Part<W.TextBox>(view, "Notes").Text = "ملاحظات تجريبية";
    }

    private static void SameFont(Wpf.DependencyObject actual, Wpf.DependencyObject reference, string message)
    {
        Check(new[] { W.Control.FontFamilyProperty, W.Control.FontSizeProperty, W.Control.FontWeightProperty, W.Control.FontStyleProperty }
            .All(property => Equals(actual.GetValue(property), reference.GetValue(property))), message);
    }

    private static void CustomerGeometry(Form form, Form reference, Size viewport, string context)
    {
        W.UserControl view = CustomerView(form), receipt = CustomerView(reference);
        var page = ((IRecordPageHost)form).Page;
        var model = ((IRecordPageHost)reference).Page;
        Check(page.LayoutTransform.Value == model.LayoutTransform.Value, context + " uses receipt compression");
        SameFont(page.TitleText, model.TitleText, context + " title font");
        Check(page.TitleText.Foreground.ToString() == model.TitleText.Foreground.ToString(), context + " title ink");
        string[] local = { "Number", "EntryDate", "Branch", "Amount", "Currency", "FirstAccount", "SecondAccount", "Notes", "Handler" };
        string[] expected = { "Number", "EntryDate", "Branch", "Amount", "Currency", "Fund", "Account", "Notes", "Handler" };
        var fields = (W.Grid)page.Fields;
        var card = (Wpf.FrameworkElement)page.FindName("InputCard");
        Wpf.Rect cardBounds = card.TransformToAncestor(view).TransformBounds(new Wpf.Rect(card.RenderSize));
        foreach (InputField field in fields.Children.OfType<InputField>())
        {
            if (field.Visibility != Wpf.Visibility.Visible) continue;
            Wpf.Rect bounds = field.TransformToAncestor(view).TransformBounds(new Wpf.Rect(field.RenderSize));
            Check(bounds.Left >= cardBounds.Left - 1 && bounds.Right <= cardBounds.Right + 1 &&
                bounds.Top >= cardBounds.Top && bounds.Bottom <= cardBounds.Bottom, context + " card contains " + field.Caption);
            var caption = (W.TextBlock)field.Template.FindName("LabelText", field);
            Check(caption.FontWeight == Wpf.FontWeights.SemiBold && caption.Foreground.ToString() == "#FF133D70",
                context + " receipt caption weight and ink " + field.Caption);
        }
        for (int index = 0; index < local.Length; index++)
        {
            var actual = Part<W.Control>(view, local[index]);
            var standard = Part<W.Control>(receipt, expected[index]);
            SameFont(actual, standard, context + " editor font " + local[index]);
            if (local[index] != "Notes")
                Check(Math.Abs(actual.ActualHeight - standard.ActualHeight) < 1, context + " editor height " + local[index]);
            var field = actual.Parent as InputField;
            var standardField = standard.Parent as InputField;
            if (field != null && standardField != null)
            {
                SameFont(field, standardField, context + " label font " + local[index]);
                Check(field.Margin == standardField.Margin && field.EditorMargin == standardField.EditorMargin &&
                    field.CaptionMargin == standardField.CaptionMargin, context + " receipt field spacing " + local[index]);
            }
        }
        var amount = Part<NumberBox>(view, "Amount");
        var number = Part<NumberBox>(view, "Number");
        Check(W.Grid.GetColumn((Wpf.UIElement)amount.Parent) == 2 && W.Grid.GetRow((Wpf.UIElement)number.Parent) == 0,
            context + " original amount/currency and number positions");
        Check(W.Grid.GetRow((Wpf.UIElement)Part<AccountEntry>(view, "FirstAccount").Parent) == 1 &&
            W.Grid.GetRow((Wpf.UIElement)Part<AccountEntry>(view, "SecondAccount").Parent) == 2 &&
            W.Grid.GetRow((Wpf.UIElement)Part<W.TextBox>(view, "Notes").Parent) == 3,
            context + " original account rows and multiline notes");
        Check(fields.RowDefinitions.Count == 5 && fields.RowDefinitions.All(row => row.ActualHeight > 0), context + " compact measured rows");
        Check(Part<InputField>(view, "HandlerField").Visibility == (form.Name == "frmSpending" ? Wpf.Visibility.Visible : Wpf.Visibility.Hidden),
            context + " original handling field or opposite-note blank");
        var filter = Part<RecordFilter>(view, "Filter");
        var modelFilter = Part<RecordFilter>(receipt, "Filter");
        Check(filter.Orientation == W.Orientation.Horizontal && W.Grid.GetRow((Wpf.UIElement)filter.Parent) == 4,
            context + " original inline filter position");
        SameFont(filter.Mode, modelFilter.Mode, context + " inline mode font");
        SameFont(filter.Date, modelFilter.Date, context + " inline date font");
        Check(Math.Abs(filter.DateFrame.ActualHeight - modelFilter.DateFrame.ActualHeight) < .01 &&
            Math.Abs(filter.ModeFrame.ActualHeight - modelFilter.ModeFrame.ActualHeight) < .01 &&
            filter.DateFrame.Margin == modelFilter.DateFrame.Margin, context + " reference compound filter shape");
        for (int index = 0; index < page.Buttons.Children.Count; index++)
        {
            var button = (W.Button)page.Buttons.Children[index];
            var standard = (W.Button)model.Buttons.Children[index];
            SameFont(button, standard, context + " action font " + button.Content);
            Check(button.Height == standard.Height && button.Margin == standard.Margin && button.Tag.ToString() == standard.Tag.ToString(),
                context + " action height, spacing and icon " + button.Content);
            Wpf.Rect bounds = button.TransformToAncestor(view).TransformBounds(new Wpf.Rect(button.RenderSize));
            Check(bounds.Bottom <= cardBounds.Bottom && bounds.Left >= cardBounds.Left && bounds.Right <= cardBounds.Right,
                context + " action stays inside measured card " + button.Content);
        }
        Check(page.Records.RowHeight == model.Records.RowHeight && page.Records.ColumnHeaderHeight == model.Records.ColumnHeaderHeight,
            context + " reference record row/header heights");
        foreach (var column in page.Columns)
        {
            var standard = model.Columns.FirstOrDefault(candidate => Equals(candidate.Header, column.Header));
            if (standard != null) Check(Math.Abs(column.MinWidth - standard.MinWidth) < .001,
                context + " reference record header width " + column.Header + " actual=" + column.MinWidth + " expected=" + standard.MinWidth);
        }
        foreach (Wpf.DependencyProperty property in new[] { W.Control.FontFamilyProperty, W.Control.FontSizeProperty, W.Control.PaddingProperty })
            foreach (var pair in new[] { new[] { page.Records.CellStyle, model.Records.CellStyle }, new[] { page.Records.ColumnHeaderStyle, model.Records.ColumnHeaderStyle } })
                Check(Equals(pair[0].Setters.OfType<Wpf.Setter>().Single(setter => setter.Property == property).Value,
                    pair[1].Setters.OfType<Wpf.Setter>().Single(setter => setter.Property == property).Value), context + " reference ledger " + property.Name);
        Wpf.Rect recordsBounds = page.Records.TransformToAncestor(view).TransformBounds(new Wpf.Rect(page.Records.RenderSize));
        Wpf.Rect modelRecordsBounds = model.Records.TransformToAncestor(receipt).TransformBounds(new Wpf.Rect(model.Records.RenderSize));
        Check(Math.Abs(recordsBounds.Width - modelRecordsBounds.Width) < 1 &&
            Math.Abs(recordsBounds.Bottom - modelRecordsBounds.Bottom) < 1 && page.Records.ActualHeight > 100,
            context + " records fill remaining tab like receipt");
    }

    private static void CheckWpfRecordCellAppearance(RecordPage page, string context)
    {
        var grid = page.Records;
        var column = grid.Columns.First(candidate => candidate.Visibility == Wpf.Visibility.Visible);
        object item = grid.Items[0];
        grid.ScrollIntoView(item, column);
        DrainWpf();
        var size = grid.RenderSize;
        var widths = grid.Columns.Select(candidate => candidate.ActualWidth).ToArray();
        double headerHeight = grid.ColumnHeaderHeight;
        object original = TypeOf("PetroXDisplay").GetField("current", flags).GetValue(null);
        object prefs = original.GetType().GetMethod("Clone").Invoke(original, null);
        object style = prefs.GetType().GetProperty("GridCell").GetValue(prefs, null);
        var kind = style.GetType();
        kind.GetProperty("FontFamily").SetValue(style, "Tahoma", null);
        kind.GetProperty("FontSize").SetValue(style, 11.25f, null);
        kind.GetProperty("PaddingLeft").SetValue(style, 7, null);
        kind.GetProperty("PaddingRight").SetValue(style, 9, null);
        try
        {
            foreach (var weight in new[] { FontStyle.Bold | FontStyle.Italic, FontStyle.Regular })
            {
                kind.GetProperty("FontStyle").SetValue(style, weight, null);
                Call("RecordDisplay", "Apply", page, prefs);
                DrainWpf();
                var content = column.GetCellContent(item) as W.TextBlock;
                Wpf.DependencyObject element = content;
                while (element != null && !(element is W.DataGridCell))
                    element = Wpf.Media.VisualTreeHelper.GetParent(element);
                var cell = element as W.DataGridCell;
                Check(content != null && cell != null && content.FontFamily.Source == "Tahoma" && content.FontSize == 15 &&
                    content.FontWeight == (weight == FontStyle.Regular ? Wpf.FontWeights.Normal : Wpf.FontWeights.Bold) &&
                    content.FontStyle == (weight == FontStyle.Regular ? Wpf.FontStyles.Normal : Wpf.FontStyles.Italic) &&
                    cell.Padding == new Wpf.Thickness(7, 0, 9, 0), context + " displayed text and padding follow " + weight +
                    " text=" + (content == null ? "-" : content.FontFamily.Source + "/" + content.FontSize + "/" + content.FontWeight + "/" + content.FontStyle) +
                    " cell=" + (cell == null ? "-" : cell.FontFamily.Source + "/" + cell.FontSize + "/" + cell.FontWeight + "/" + cell.FontStyle + "/" + cell.Padding));
                Check(size == grid.RenderSize && headerHeight == grid.ColumnHeaderHeight &&
                    widths.Zip(grid.Columns, (width, candidate) => Math.Abs(width - candidate.ActualWidth)).All(change => change < 1),
                    context + " keeps ledger and column sizes " + size + " → " + grid.RenderSize +
                    " | " + string.Join(",", widths) + " → " + string.Join(",", grid.Columns.Select(candidate => candidate.ActualWidth)));
            }
        }
        finally
        {
            Call("RecordDisplay", "Apply", page, original);
            DrainWpf();
        }
    }

    private static void CustomerInteractions(Form form)
    {
        W.UserControl view = CustomerView(form);
        string context = form.Name + " interactions";
        var amount = Part<NumberBox>(view, "Amount");
        var sourceAmount = (TextBox)Named(form, "txtAmount");
        int textEvents = 0;
        sourceAmount.TextChanged += delegate { textEvents++; };
        amount.Text = "843.75";
        Check(sourceAmount.Text == "843.75" && textEvents == 1, context + " amount updates original editor/event once");
        sourceAmount.Text = "912.25";
        Check(amount.Text == "912.25", context + " original amount updates WPF");
        var currency = Part<W.ComboBox>(view, "Currency");
        var sourceCurrency = (ComboBox)Named(form, "cmbCurrencies");
        currency.SelectedIndex = 1;
        Check(sourceCurrency.SelectedIndex == 1 && Convert.ToInt64(sourceCurrency.SelectedValue) == 2L,
            context + " currency selection reaches original value member");
        sourceCurrency.DataSource = Choices("دولار");
        sourceCurrency.SelectedIndex = 0;
        Check(currency.Items.Count == 2 && Convert.ToString(((DataRowView)currency.SelectedItem)["name"]) == "دولار",
            context + " refreshed currency catalog and selection reach WPF");
        var account = Part<AccountEntry>(view, "SecondAccount");
        var sourceAccount = (ComboBox)Named(form, form.Name == "frmSpending" ? "cmbAccount" : "cmbToAccount");
        account.SelectId(1L);
        Check(Convert.ToInt64(sourceAccount.SelectedValue) == 1L, context + " account ID reaches original combo");
        sourceAccount.SelectedIndex = 1;
        Check(account.SelectedAccount != null && account.SelectedAccount.Id == 2L, context + " native account selection reaches WPF");
        var sourceAccounts = ((DataTable)sourceAccount.DataSource).Copy();
        sourceAccounts.Rows[1]["accountName"] = "حساب محدث";
        sourceAccount.DataSource = sourceAccounts; sourceAccount.SelectedIndex = 1;
        Check(account.SelectedAccount != null && account.SelectedAccount.Name == "حساب محدث", context + " refreshed account catalog reaches WPF");
        var date = Part<DateSelector>(view, "EntryDate");
        var sourceDate = (DateTimePicker)Named(form, "dtpDate");
        date.Value = new DateTime(2026, 11, 23);
        Check(sourceDate.Value.Date == date.Value.Date, context + " date reaches original picker");
        sourceDate.Value = new DateTime(2026, 10, 5);
        Check(date.Value.Date == sourceDate.Value.Date, context + " original date reaches WPF");
        var filter = Part<RecordFilter>(view, "Filter");
        filter.Mode.SelectedIndex = 1;
        Check(((ComboBox)Named(form, "cmbShowType")).SelectedIndex == 1 && !filter.Date.IsEnabled,
            context + " all-records mode disables linked date through original events");
        filter.Mode.SelectedIndex = 0;
        Check(filter.Date.IsEnabled, context + " date mode restores linked date");
        var userOnly = Part<W.CheckBox>(view, "UserOnly");
        var sourceUser = (CheckBox)Named(form, "chkUser");
        userOnly.IsChecked = true;
        Check(sourceUser.Checked, context + " user checkbox reaches original source");
        sourceUser.Checked = false;
        Check(userOnly.IsChecked == false, context + " original user state reaches WPF");
        string[] actions = { "btnClose_Click", "btnSearch_Click", "buttonX1_Click", "btnRefersh_Click", "btnEdit_Click", "btnDelete_Click", "btnAdd_Click" };
        var page = ((IRecordPageHost)form).Page;
        for (int index = 0; index < VoucherActions.Length; index++)
        {
            var source = Named(form, VoucherActions[index]);
            var original = (EventHandler)Delegate.CreateDelegate(typeof(EventHandler), form, form.GetType().GetMethod(actions[index], flags));
            source.GetType().GetEvent("Click").RemoveEventHandler(source, original);
            int calls = 0;
            EventHandler counter = delegate(object sender, EventArgs args) { if (ReferenceEquals(sender, source)) calls++; };
            source.Click += counter;
            var button = (W.Button)page.Buttons.Children[index];
            try
            {
                source.Enabled = true;
                button.RaiseEvent(new Wpf.RoutedEventArgs(W.Button.ClickEvent));
                Check(calls == 1, context + " dispatches original button once with original sender: " + source.Name);
                if (index == 0)
                {
                    var escape = new System.Windows.Input.KeyEventArgs(System.Windows.Input.Keyboard.PrimaryDevice,
                        Wpf.PresentationSource.FromVisual(view), 0, System.Windows.Input.Key.Escape)
                        { RoutedEvent = System.Windows.Input.Keyboard.KeyDownEvent };
                    view.RaiseEvent(escape);
                    Check(calls == 2 && escape.Handled, context + " Escape dispatches original close event");
                    calls = 1;
                }
                source.Enabled = false;
                button.RaiseEvent(new Wpf.RoutedEventArgs(W.Button.ClickEvent));
                Check(calls == 1 && !button.IsEnabled, context + " original button availability: " + source.Name);
            }
            finally { source.Click -= counter; source.Click += original; source.Enabled = true; }
        }
        ((dataAcess.IHostedFormPermissions)form).ApplyRestrictedControls(new[] { "txtAmount", "cmbCurrencies", "cmbShowType", "btnAdd" });
        Named(form, "btnAdd").Enabled = false; Named(form, "btnAdd").Enabled = true;
        Check(!amount.IsEnabled && !currency.IsEnabled && !filter.Mode.IsEnabled && !((W.Button)page.Buttons.Children[6]).IsEnabled,
            context + " permissions survive original enabled-state changes");
        ((dataAcess.IHostedFormPermissions)form).ApplyRestrictedControls(new string[0]);
        Check(amount.IsEnabled && currency.IsEnabled && filter.Mode.IsEnabled && ((W.Button)page.Buttons.Children[6]).IsEnabled,
            context + " unrestricted state restores editors/actions");
        var records = new DataTable();
        string[] headers = form.Name == "frmSpending"
            ? new[] { "الرقم", "الدفع", "مبلغ الدفع", "عملة الدفع", "مبلغ الحساب", "عملة الحساب", "اسم الحساب", "التاريخ", "ملاحظات", "مناولة", "الصندوق", "المستخدم", "الطبعات", "وقت الإدخال", "EntryID" }
            : new[] { "الرقم", "المبلغ", "العملة", "من حساب", "الى حساب", "التاريخ", "ملاحظات", "المستخدم", "الطبعات", "وقت الإدخال", "EntryID" };
        foreach (string header in headers) records.Columns.Add(header, header == "التاريخ" ? typeof(DateTime) : typeof(string));
        foreach (int record in new[] { 1, 2 })
        {
            DataRow row = records.NewRow();
            foreach (string header in headers) row[header] = header == "التاريخ" ? (object)new DateTime(2026, 12, record) : "";
            row["الرقم"] = record.ToString(); row["EntryID"] = (90 + record).ToString();
            row[form.Name == "frmSpending" ? "عملة الدفع" : "العملة"] = "دولار";
            row[form.Name == "frmSpending" ? "مبلغ الدفع" : "المبلغ"] = (100 * record).ToString();
            row[form.Name == "frmSpending" ? "اسم الحساب" : "الى حساب"] = "حساب محدث";
            row[form.Name == "frmSpending" ? "الصندوق" : "من حساب"] = "الصندوق الرئيسي";
            records.Rows.Add(row);
        }
        form.GetType().GetField("dtViews", flags).SetValue(form, records);
        var grid = (DataGridView)Named(form, "dgv");
        grid.DataSource = records;
        grid.Columns["EntryID"].Visible = false;
        DrainWpf();
        Check(page.Records.Items.Count == 2 && page.Columns.Count == headers.Length - 1 &&
            page.Columns.All(column => Convert.ToString(column.Header) != "EntryID"), context + " keeps Arabic record columns and hides entry ID");
        page.Records.SelectedItem = records.DefaultView[1];
        DrainWpf();
        Check(grid.CurrentRow != null && ((DataRowView)grid.CurrentRow.DataBoundItem).Row == records.Rows[1] && amount.Text == "200" &&
            Convert.ToString(form.GetType().GetField("EntryID", flags).GetValue(form)) == "92", context + " record selection runs original handlers and fills original fields");
        Check(((W.Button)page.Buttons.Children[4]).IsEnabled && ((W.Button)page.Buttons.Children[5]).IsEnabled &&
            ((W.Button)page.Buttons.Children[2]).IsEnabled, context + " original record selection enables edit/delete/print");
        var pinned = (InputField)account.Parent;
        pinned.IsPinned = true;
        form.GetType().GetMethod("clear", flags).Invoke(form, null);
        Check(account.SelectedAccount != null && account.SelectedAccount.Id == 2L && Convert.ToInt64(sourceAccount.SelectedValue) == 2L,
            context + " pinned WPF account survives original reset and restores native ID");
        Check(page.Records.SelectedItem == null && amount.Text == "" && !((W.Button)page.Buttons.Children[4]).IsEnabled,
            context + " original reset clears entry and disables editing");
        pinned.IsPinned = false;
    }

    private static void CustomerVoucherCases(Assembly data, string output)
    {
        Console.WriteLine("Verifying WPF customer vouchers from " + data.Location);
        object preferences = TypeOf("PetroXDisplay").GetField("current", flags).GetValue(null);
        try
        {
            Check(Convert.ToInt32(Call("DisplayPreferences", "CreateDefaults").GetType().GetProperty("ScreenDesignPercent")
                .GetValue(Call("DisplayPreferences", "CreateDefaults"), null)) == 80, "Default compression remains 80%");
            using (var receipt = (Form)Activator.CreateInstance(data.GetType("dataAcess.forms.frmRecivingFound", true)))
            using (var spending = (Form)Activator.CreateInstance(data.GetType("dataAcess.forms.frmSpending", true)))
            using (var journal = (Form)Activator.CreateInstance(data.GetType("dataAcess.forms.frmSimpleTies", true)))
            {
                Check(!spending.Visible && !journal.Visible, "WPF voucher construction does not display or load records");
                foreach (Form form in new[] { spending, journal })
                {
                    Apply(form, 9f, 80);
                    double expectedScale = Convert.ToDouble(Call("PetroXDpi", "get_PointScale")) * .8;
                    Check(!form.Visible && Math.Abs(((IRecordPageHost)form).Page.LayoutTransform.Value.M11 - expectedScale) < .000001,
                        form.Name + " applies compression before first display");
                    Check(Part<NumberBox>(CustomerView(form), "Number").IsReadOnly && Part<NumberBox>(CustomerView(form), "Number").IsEnabled,
                        form.Name + " number uses receipt read-only appearance");
                }
                SeedReference(receipt); SeedChoices(spending); SeedChoices(journal);
                Control[] spendingSources = All(spending).ToArray(), journalSources = All(journal).ToArray();
                Size initial = new Size(1280, 720);
                using (var receiptHost = VoucherHost(receipt, initial))
                using (var spendingHost = VoucherHost(spending, initial))
                using (var journalHost = VoucherHost(journal, initial))
                {
                    CustomerInteractions(spending); CustomerInteractions(journal);
                    foreach (Size viewport in new[] { initial, new Size(815, 724), new Size(1600, 900) })
                    foreach (float font in new[] { 9f, 14f })
                    foreach (int percent in new[] { 70, 80, 100 })
                    {
                        string context = viewport + "/" + font + "pt/" + percent + "%";
                        ArrangeVoucherFixture(receipt, receiptHost, viewport, font, percent);
                        ArrangeVoucherFixture(spending, spendingHost, viewport, font, percent);
                        ArrangeVoucherFixture(journal, journalHost, viewport, font, percent);
                        object current = TypeOf("PetroXDisplay").GetField("current", flags).GetValue(null);
                        foreach (string category in new[] { "GridHeader", "GridCell" })
                        {
                            object style = current.GetType().GetProperty(category).GetValue(current, null);
                            style.GetType().GetProperty("FontSize").SetValue(style, font, null);
                        }
                        foreach (Form form in new[] { receipt, spending, journal })
                            Call("RecordDisplay", "Apply", ((IRecordPageHost)form).Page, current);
                        DrainWpf();
                        CustomerGeometry(spending, receipt, viewport, "Spending " + context);
                        CustomerGeometry(journal, receipt, viewport, "Journal " + context);
                    }
                    Check(spendingSources.All(control => !control.IsDisposed && All(spending).Contains(control)) &&
                        journalSources.All(control => !control.IsDisposed && All(journal).Contains(control)), "Original data controls survive all WPF display changes");
                    CustomerInteractions(spending); CustomerInteractions(journal);
                    CustomerGeometry(spending, receipt, new Size(1600, 900), "Spending refreshed records with large font");
                    CustomerGeometry(journal, receipt, new Size(1600, 900), "Journal refreshed records with large font");
                    CheckWpfRecordCellAppearance(((IRecordPageHost)spending).Page, "Spending");
                    CheckWpfRecordCellAppearance(((IRecordPageHost)journal).Page, "Journal");
                    foreach (var pair in new[] { new[] { receipt, receiptHost }, new[] { spending, spendingHost }, new[] { journal, journalHost } })
                    {
                        ArrangeVoucherFixture(pair[0], pair[1], initial, 9f, 80);
                        var view = CustomerView(pair[0]);
                        using (var file = File.Create(Path.Combine(output, pair[0].Name + ".png")))
                            VoucherBitmap(view, initial).Save(file);
                    }
                }
            }
        }
        finally { TypeOf("PetroXDisplay").GetField("current", flags).SetValue(null, preferences); }
    }
}
