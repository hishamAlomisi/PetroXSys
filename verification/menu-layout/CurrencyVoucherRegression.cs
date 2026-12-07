using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Windows.Forms.Integration;
using dataAcess;
using dataAcess.forms;
using dataAcess.Presentation;
using Wpf = System.Windows;
using WpfControls = System.Windows.Controls;

internal static partial class MenuLayoutRegression
{
    private static void CurrencyVoucherCases(string output)
    {
        TypeOf("PetroXDpi").GetField("<SystemDpi>k__BackingField", flags).SetValue(null, 96);
        var store = TypeOf("GridLayoutStore").GetField("DirectoryPath", flags);
        object original = store.GetValue(null);
        store.SetValue(null, Path.Combine(output, "currency-column-settings"));
        try
        {
            using (var buy = new frmBuyCurrencies()) CheckCurrencyVoucher(buy, buy.Page);
            using (var sell = new frmSellCurrencies()) CheckCurrencyVoucher(sell, sell.Page);
        }
        finally { store.SetValue(null, original); }
    }

    private static void CheckCurrencyVoucher(Form form, RecordPage page)
    {
        using (var host = new Form { ClientSize = new Size(1920, 870), ShowInTaskbar = false, Opacity = 0,
            StartPosition = FormStartPosition.Manual, Location = new Point(-30000, -30000) })
        {
            RemoveBusinessEvents(form);
            var view = (CurrencyVoucherView)form.GetType().GetField("view", flags).GetValue(form);
            var grid = (DataGridView)form.GetType().GetField("dgv", flags).GetValue(form);
            form.TopLevel = false;
            form.Dock = DockStyle.Fill;
            host.Controls.Add(form);
            Apply(form, 9);
            ShowGeometryOnly(form, host);
            Check(ReferenceEquals(((WindowsFormsHost)page.CustomLedger).Child, grid) && grid.IsHandleCreated,
                form.Name + " original grid is hosted");
            Check(!All(form).Any(c => c is Panel || c.GetType().Name == "PanelEx"),
                form.Name + " has no native layout panels");
            var amount = CurrencyPart<NumberBox>(view, "Amount");
            var price = CurrencyPart<NumberBox>(view, "Price");
            var value = CurrencyPart<NumberBox>(view, "ValueAmount");
            var account = CurrencyPart<AccountEntry>(view, "Account");
            var customer = CurrencyPart<WpfControls.ComboBox>(view, "Customer");
            var notes = CurrencyPart<WpfControls.TextBox>(view, "Notes");
            var number = CurrencyPart<NumberBox>(view, "Number");
            var date = CurrencyPart<DateSelector>(view, "EntryDate");
            var branch = CurrencyPart<WpfControls.ComboBox>(view, "Branch");
            var filter = CurrencyPart<RecordFilter>(view, "Filter");
            var userOnly = CurrencyPart<WpfControls.CheckBox>(view, "UserOnly");
            var currency = CurrencyPart<WpfControls.ComboBox>(view, "Currency");
            var valueCurrency = CurrencyPart<WpfControls.ComboBox>(view, "ValueCurrency");
            var entryRows = new Wpf.FrameworkElement[] { amount, price, value, account, customer };
            var detailRows = new Wpf.FrameworkElement[] { number, branch, notes, notes, filter };
            BindCurrencyFilter(form);
            foreach (var size in new[] { new Size(1920, 870), new Size(1024, 660), new Size(1280, 720) })
            foreach (int points in new[] { 9, 14 })
            {
                host.ClientSize = size;
                form.Bounds = host.ClientRectangle;
                Apply(form, points);
                page.UpdateLayout();
                string context = form.Name + " " + size + "/" + points;
                var heading = CurrencyBounds(page, page.TitleStripe);
                var ledger = CurrencyBounds(page, page.CustomLedger);
                Check(Math.Abs(heading.Left + heading.Width / 2 - page.ActualWidth / 2) <= 2, context + " title centered");
                Check(ledger.Left <= 18 && page.ActualWidth - ledger.Right <= 18 && page.ActualHeight - ledger.Bottom <= 20 &&
                    ledger.Height >= 100, context + " grid fills the remaining area " + ledger);
                Check(entryRows.Zip(detailRows, (right, left) => CurrencyBounds(page, right).Left > CurrencyBounds(page, left).Right)
                    .All(pair => pair), context + " entry and detail columns");
                var singleLine = entryRows.Concat(new Wpf.FrameworkElement[] { number, date, branch, filter, currency, valueCurrency });
                Check(singleLine.All(editor => editor.ActualHeight > 0 && editor.ActualHeight <= points * 2 + 18),
                    context + " compact inputs");
                Check(entryRows.Zip(entryRows.Skip(1), (upper, lower) => CurrencyBounds(page, upper).Bottom <= CurrencyBounds(page, lower).Top)
                    .All(pair => pair), context + " entry row order");
                var noteField = CurrencyBounds(page, (InputField)notes.Parent);
                var dateField = CurrencyBounds(page, (InputField)date.Parent);
                var numberField = CurrencyBounds(page, (InputField)number.Parent);
                var branchField = CurrencyBounds(page, (InputField)branch.Parent);
                var valueField = CurrencyBounds(page, (InputField)value.Parent);
                var accountField = CurrencyBounds(page, (InputField)account.Parent);
                Check(dateField.Right <= numberField.Left && dateField.Top == numberField.Top &&
                    Math.Abs(branchField.Left - dateField.Left) <= 1 && Math.Abs(branchField.Right - numberField.Right) <= 1,
                    context + " date and voucher number share the row above the branch");
                Check(notes.AcceptsReturn && notes.TextWrapping == Wpf.TextWrapping.Wrap &&
                    Math.Abs(noteField.Top - valueField.Top) <= 1 && Math.Abs(noteField.Bottom - accountField.Bottom) <= 1,
                    context + " multiline notes span the value and account rows");
                var userBounds = CurrencyBounds(page, userOnly);
                var filterDate = CurrencyBounds(page, filter.DateFrame);
                var filterMode = CurrencyBounds(page, filter.ModeFrame);
                var filterStrip = CurrencyBounds(page, (Wpf.FrameworkElement)filter.Parent);
                Check(userBounds.Left >= filterStrip.Left && userBounds.Right <= filterDate.Left && filterDate.Right <= filterMode.Left &&
                    Math.Abs(filterMode.Top - filterDate.Top) <= 1 && Math.Abs(filterMode.Height - filterDate.Height) <= 1 &&
                    Math.Abs(filterMode.Top + filterMode.Height / 2 - userBounds.Top - userBounds.Height / 2) <= 1,
                    context + " user option, filter date and mode share the row beside the customer");
                var actions = page.Buttons.Children.OfType<WpfControls.Button>().ToArray();
                Check(actions.Length == 7 && actions.Zip(actions.Skip(1), (left, right) => CurrencyBounds(page, left).Right <= CurrencyBounds(page, right).Left)
                    .All(pair => pair) && actions.All(button => CurrencyBounds(page, button).Bottom <= ledger.Top),
                    context + " complete action row above the records");
                if (size.Width == 1920 && points == 9)
                {
                    double actionsTop = CurrencyBounds(page, actions[0]).Top;
                    Check(Math.Abs(heading.Width - 844) <= 2 && Math.Abs(actionsTop - heading.Top - 217) <= 6,
                        context + " reference card width and action position " + heading + " " + actionsTop);
                }
            }
            var showDate = (DateTimePicker)Named(form, "dtpShow");
            filter.Mode.SelectedIndex = 0;
            filter.Date.Value = new DateTime(2024, 5, 3);
            userOnly.IsChecked = true;
            Check(showDate.Enabled && filter.Date.IsEnabled && showDate.Value.Date == filter.Date.Value &&
                ((CheckBox)Named(form, "chkUser")).Checked, form.Name + " date filter and user option retain their bindings");
            filter.Mode.SelectedIndex = 1;
            Check(!showDate.Enabled && !filter.Date.IsEnabled && filter.Date.IsVisible, form.Name + " all records disables the date in place");

            var customerSource = (ComboBox)Named(form, "cmbCustomer");
            customer.ApplyTemplate();
            var edit = (WpfControls.TextBox)customer.Template.FindName("PART_EditableTextBox", customer);
            edit.Text = "زبون جديد";
            Check(customerSource.Text == edit.Text, form.Name + " typed customer reaches the original control");
            var customers = new DataTable();
            customers.Columns.Add("CashCustomerName");
            customers.Rows.Add("زبون سابق");
            form.GetType().GetMethod("BindCustomers", flags).Invoke(form, new object[] { customers });
            Check(customerSource.Text == "زبون جديد" && customer.Text == "زبون جديد", form.Name + " lookup preserves new customer text");
            customer.SelectedIndex = 0;
            Check(customerSource.Text == "زبون سابق", form.Name + " selected customer reaches the original control");
            customerSource.Text = "";
            Check(String.IsNullOrEmpty(customer.Text), form.Name + " reset clears customer text");

            var accounts = new DataTable();
            accounts.Columns.Add("id", typeof(long));
            accounts.Columns.Add("accountName");
            accounts.Rows.Add(17L, "الصندوق");
            var accountSource = (ComboBox)Named(form, "cmbAccount");
            accountSource.DataSource = accounts;
            accountSource.SelectedIndex = 0;
            Check(account.SelectedAccount != null && account.SelectedAccount.Id == 17, form.Name + " original account selection reaches the field");
            var dateSource = (DateTimePicker)Named(form, "dtpDate");
            date.Value = new DateTime(2024, 4, 11);
            var amountSource = Named(form, "txtAmount");
            NativeInputState.Register(amountSource, () => true);
            price.Text = "2";
            amount.Text = "41.50";
            notes.Text = "السطر الأول\nالسطر الثاني";
            Check(dateSource.Value.Date == date.Value, form.Name + " date reaches the original control " + dateSource.Value + " " + date.Value);
            decimal entered, calculated;
            Check(MoneyText.TryParse(amountSource.Text, out entered) && entered == 41.50m &&
                value.TryNumber(out calculated) && calculated == 83m, form.Name + " amount reaches the original calculation handler");
            Check(Named(form, "txtNote").Text.Replace("\r\n", "\n") == notes.Text.Replace("\r\n", "\n"), form.Name + " notes reach the original control");
            ((IHostedFormPermissions)form).ApplyRestrictedControls(new List<string> { "btnAdd", "cmbAccount" });
            Check(!CurrencyPart<WpfControls.Button>(view, "Add").IsEnabled && !account.IsEnabled, form.Name + " visible controls honor restrictions");
            CurrencyPart<WpfControls.Button>(view, "Exit").RaiseEvent(new Wpf.RoutedEventArgs(WpfControls.Button.ClickEvent));
            Check(form.IsDisposed, form.Name + " exit calls the original action");
        }
    }

    private static void BindCurrencyFilter(Form form)
    {
        var modes = new DataTable();
        modes.Columns.Add("thevalue");
        modes.Columns.Add("theText");
        modes.Rows.Add("0", "عرض حسب تاريخ");
        modes.Rows.Add("1", "عرض كافة السجلات");
        var original = dataClass.dtShowTypes;
        try
        {
            dataClass.dtShowTypes = modes;
            var mode = (ComboBox)Named(form, "cmbShowType");
            var date = (DateTimePicker)Named(form, "dtpShow");
            var bind = typeof(dataClass).GetMethod("ComboboxShowType",
                new[] { mode.GetType().MakeByRefType(), typeof(DateTimePicker).MakeByRefType(), typeof(bool) });
            bind.Invoke(null, new object[] { mode, date, false });
            mode.SelectedIndex = 1;
        }
        finally { dataClass.dtShowTypes = original; }
    }

    private static T CurrencyPart<T>(CurrencyVoucherView view, string name)
    {
        return (T)view.GetType().GetField(name, flags).GetValue(view);
    }

    private static Wpf.Rect CurrencyBounds(RecordPage page, Wpf.FrameworkElement child)
    {
        return child.TransformToAncestor(page).TransformBounds(new Wpf.Rect(child.RenderSize));
    }

    [DllImport("user32.dll")]
    private static extern bool IsWindowVisible(IntPtr window);

    private static void CheckTabPresentation()
    {
        var assembly = Assembly.LoadFrom(Path.Combine(Path.GetDirectoryName(product.Location), "special layout.dll"));
        var type = assembly.GetType("special_layout.CustomTabControl", true);
        var add = type.GetMethod("addNewTab");
        using (var shell = new Form { IsMdiContainer = true, ShowInTaskbar = false, Opacity = 0 })
        using (var tabs = (Control)Activator.CreateInstance(type))
        using (var screen = new Form())
        {
            shell.Controls.Add(tabs);
            tabs.BringToFront();
            shell.Show();
            bool load = false, shown = false, veto = true;
            screen.Load += (sender, args) => { load = true; Check(!IsWindowVisible(tabs.Handle), "tab redraw deferred while loading"); };
            screen.Shown += (sender, args) => { shown = true; Check(!IsWindowVisible(tabs.Handle), "tab redraw deferred through Shown"); };
            screen.FormClosing += (sender, args) => args.Cancel = veto;
            add.Invoke(tabs, new object[] { shell, "اختبار", screen });
            Check(!IsWindowVisible(tabs.Handle), "tab redraw stays deferred after sizing");
            Application.DoEvents();
            Check(load && shown && IsWindowVisible(screen.Handle), "completed tab becomes visible after setup");
            screen.Close();
            Application.DoEvents();
            Check(!screen.IsDisposed && IsWindowVisible(screen.Handle), "canceled close keeps tab visible");
            veto = false;
            screen.Close();
            Application.DoEvents();
            Check(screen.IsDisposed && !IsWindowVisible(tabs.Handle), "last closed tab hides its host");
        }
    }
}
