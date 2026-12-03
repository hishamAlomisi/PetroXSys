using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Threading;
using Station_System.PL;
using Forms = System.Windows.Forms;
using Input = System.Windows.Input;
using Wpf = System.Windows;
using WpfControls = System.Windows.Controls;

internal static class AccountPaymentRegression
{
    private const BindingFlags members = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
    private static int passed, failed;
    private static Assembly product, data;

    private static void Check(bool condition, string message)
    {
        if (condition) passed++;
        else { failed++; Console.Error.WriteLine(message); }
    }

    private static T Named<T>(Forms.Control root, string name) where T : Forms.Control
    {
        return (T)root.Controls.Find(name, true).Single();
    }

    private static void Pump()
    {
        Forms.Application.DoEvents();
        Dispatcher.CurrentDispatcher.Invoke(DispatcherPriority.ApplicationIdle, new Action(delegate { }));
    }

    private static PropertyInfo AccountPreference()
    {
        return data.GetType("dataAcess.Presentation.AccountSearchPreferences", true).GetProperty("MatchAnywhere", members);
    }

    private static List<DailySalesPaymentAccount> SearchAccounts()
    {
        return new List<DailySalesPaymentAccount> {
            new DailySalesPaymentAccount(1, "451201", "صندوق الشمال", "1211"),
            new DailySalesPaymentAccount(2, "945120", "حساب صندوق الشرق", "1211"),
            new DailySalesPaymentAccount(3, "521483", "عميل الغرب", "1221")
        };
    }

    private static void ReportSearchPattern()
    {
        const string query = "  حساب[%_]  ";
        const string literal = "حساب[[][%][_]]";
        AccountPreference().SetValue(null, true, null);
        Check(dataAcess.Presentation.AccountTypingSearch.NameLikePattern(query) == "%" + literal + "%",
            "report contains pattern keeps [%_] as literal text");
        AccountPreference().SetValue(null, false, null);
        Check(dataAcess.Presentation.AccountTypingSearch.NameLikePattern(query) == literal + "%",
            "report prefix pattern keeps [%_] as literal text");
    }

    private static void WpfKey(Wpf.FrameworkElement target, Input.Key key)
    {
        target.RaiseEvent(new Input.KeyEventArgs(Input.Keyboard.PrimaryDevice, Wpf.PresentationSource.FromVisual(target),
            Environment.TickCount, key) { RoutedEvent = Input.Keyboard.PreviewKeyDownEvent });
        Pump();
    }

    private static void HostedSearch()
    {
        var accounts = SearchAccounts();
        var editor = new dataAcess.Presentation.AccountEntry { Width = 280, Height = 34 };
        var host = new Wpf.Window { Content = editor, Width = 320, Height = 130, ShowInTaskbar = false, ShowActivated = false,
            WindowStartupLocation = Wpf.WindowStartupLocation.Manual, Left = -10000, Top = -10000, Opacity = 0 };
        var preference = AccountPreference();
        try
        {
            editor.SetAccounts(accounts);
            host.Show();
            Pump();
            var matches = (WpfControls.ListBox)editor.FindName("Matches");
            Func<long[]> ids = () => matches.Items.Cast<DailySalesPaymentAccount>().Select(a => a.Id).OrderBy(id => id).ToArray();
            preference.SetValue(null, true, null);
            editor.Editor.Text = " صندوق ";
            Pump();
            Check(ids().SequenceEqual(new[] { 1L, 2L }), "embedded account search finds Arabic name fragments when enabled");
            editor.Editor.Text = "451";
            Pump();
            Check(ids().SequenceEqual(new[] { 1L, 2L }), "embedded account search finds middle digits of account numbers");
            preference.SetValue(null, false, null);
            editor.Editor.Text = "صندوق";
            Pump();
            Check(ids().SequenceEqual(new[] { 1L }), "embedded account search in prefix mode only returns name prefixes");
            editor.Editor.Text = "451";
            Pump();
            Check(ids().Length == 0, "embedded account prefix search does not match an account number");
            editor.Editor.Text = "صندوق";
            WpfKey(editor.Editor, Input.Key.Down);
            WpfKey(editor.Editor, Input.Key.Enter);
            Check(editor.SelectedAccount != null && editor.SelectedAccount.Id == 1 && editor.Editor.Text == accounts[0].Name,
                "embedded keyboard selection commits the filtered account by ID");
        }
        finally { editor.CloseList(); host.Close(); }
    }

    private static Forms.Form NativeHost()
    {
        return new Forms.Form { ShowInTaskbar = false, Opacity = 0, StartPosition = Forms.FormStartPosition.Manual,
            Location = new Point(-10000, -10000), ClientSize = new Size(420, 160) };
    }

    private static object PopupFor(Forms.ComboBox input)
    {
        Type suggestions = product.GetType("Station_System.RecordAccountSuggestions", true);
        object table = suggestions.GetField("attached", members).GetValue(null);
        var lookup = new object[] { input, null };
        return (bool)table.GetType().GetMethod("TryGetValue").Invoke(table, lookup) ? lookup[1] : null;
    }

    private static void NativeSearch()
    {
        var accounts = SearchAccounts();
        var rows = new DataTable();
        rows.Columns.Add("id", typeof(long));
        rows.Columns.Add("accountName");
        rows.Columns.Add("accountNumber");
        foreach (var account in accounts) rows.Rows.Add(account.Id, account.Name, account.Number);
        var preferences = AccountPreference();
        var suggestions = product.GetType("Station_System.RecordAccountSuggestions", true);
        using (var host = NativeHost())
        using (var input = new Forms.ComboBox { Name = "cmbDestination", DataSource = rows, DisplayMember = "accountName",
             ValueMember = "id", Width = 280, DropDownStyle = Forms.ComboBoxStyle.DropDown, RightToLeft = Forms.RightToLeft.Yes })
        {
            host.Controls.Add(input);
            host.Show();
            input.Focus();
            Pump();
            suggestions.GetMethod("Attach", members).Invoke(null, new object[] { input, "" });
            object popup = PopupFor(input);
            Check(popup != null, "a native ComboBox with account columns gets inline search even without an account name or caption");
            if (popup != null)
            {
                var options = (Forms.ListBox)suggestions.GetField("options", members).GetValue(popup);
                var show = suggestions.GetMethod("Show", members);
                preferences.SetValue(null, true, null);
                show.Invoke(popup, new object[] { "451" });
                Pump();
                Check(options.Items.Count == 2, "native bound inline search matches account numbers anywhere");
                preferences.SetValue(null, false, null);
                show.Invoke(popup, new object[] { "صندوق" });
                Pump();
                Check(options.Items.Count == 1 && options.Items[0].ToString() == accounts[0].Name,
                    "native bound inline prefix search ignores embedded account-name matches");
                preferences.SetValue(null, true, null);
                show.Invoke(popup, new object[] { "صندوق" });
                Pump();
                int textChanges = 0;
                input.TextChanged += (sender, args) => textChanges++;
                int beforeNavigation = textChanges;
                var keyMessage = Forms.Message.Create(IntPtr.Zero, 0x100, (IntPtr)Forms.Keys.Down, IntPtr.Zero);
                var filter = (Forms.IMessageFilter)popup;
                Check(filter.PreFilterMessage(ref keyMessage) && Equals(input.SelectedValue, accounts[1].Id) &&
                    input.Text == accounts[1].Name && textChanges == beforeNavigation,
                    "native account arrow navigation updates the selected value without firing TextChanged");
                keyMessage = Forms.Message.Create(IntPtr.Zero, 0x100, (IntPtr)Forms.Keys.Up, IntPtr.Zero);
                filter.PreFilterMessage(ref keyMessage);
                keyMessage = Forms.Message.Create(IntPtr.Zero, 0x100, (IntPtr)Forms.Keys.Tab, IntPtr.Zero);
                bool tabConsumed = filter.PreFilterMessage(ref keyMessage);
                Check(!tabConsumed && !((Forms.ToolStripDropDown)suggestions.GetField("popup", members).GetValue(popup)).Visible &&
                    Equals(input.SelectedValue, accounts[0].Id) && input.Text == accounts[0].Name && textChanges == beforeNavigation,
                    "Tab closes native account suggestions and keeps the final arrow selection without TextChanged");
                preferences.SetValue(null, false, null);
                show.Invoke(popup, new object[] { "451" });
                Check(options.Items.Count == 0, "native bound inline prefix search ignores account number matches");
                suggestions.GetMethod("Close", members).Invoke(popup, null);
            }
        }
        var basicAccount = new BasicSystemAccount();
        foreach (var pair in new Dictionary<string, object> { { "Id", 1L }, { "Name", accounts[0].Name }, { "Number", accounts[0].Number } })
            typeof(BasicSystemAccount).GetProperty(pair.Key).SetValue(basicAccount, pair.Value, null);
        using (var host = NativeHost())
        using (var input = new Forms.ComboBox { Name = "cmbSettingsAccount", DataSource = new[] { basicAccount }, DisplayMember = "Display",
            ValueMember = "Id", Width = 280 })
        {
            host.Controls.Add(input);
            host.Show();
            input.Focus();
            Pump();
            suggestions.GetMethod("Attach", members).Invoke(null, new object[] { input, "حساب" });
            object popup = PopupFor(input);
            Check(popup != null && input.GetItemText(basicAccount).StartsWith(accounts[0].Number, StringComparison.Ordinal),
                "basic settings fixture displays a numeric prefix and has inline search");
            if (popup != null)
            {
                var options = (Forms.ListBox)suggestions.GetField("options", members).GetValue(popup);
                var show = suggestions.GetMethod("Show", members);
                preferences.SetValue(null, false, null);
                show.Invoke(popup, new object[] { "صندوق" });
                Check(options.Items.Count == 1, "basic settings prefix mode matches the underlying name after its displayed account number");
                show.Invoke(popup, new object[] { "451" });
                Check(options.Items.Count == 0, "basic settings prefix mode does not match a leading displayed account number");
                suggestions.GetMethod("Close", members).Invoke(popup, null);
            }
        }
        preferences.SetValue(null, false, null);
        using (var lookup = new dataAcess.Presentation.AccountSearchDialog(accounts, "451"))
        {
            var list = (Forms.ListBox)lookup.GetType().GetField("list", members).GetValue(lookup);
            Check(((IList)list.DataSource).Count == 2, "the separate lookup dialog still searches account numbers anywhere in prefix mode");
        }
    }

    private static void ApplyDisplay(Forms.Form form, float fontSize)
    {
        Type display = product.GetType("Station_System.PetroXDisplay", true);
        var prefs = product.GetType("Station_System.DisplayPreferences", true).GetMethod("CreateDefaults", members).Invoke(null, null);
        foreach (string key in new[] { "Label", "Title", "Button", "ComboBox", "TextBox", "GridHeader", "GridCell" })
        {
            object style = prefs.GetType().GetProperty(key).GetValue(prefs, null);
            style.GetType().GetProperty("FontSize").SetValue(style, fontSize, null);
        }
        display.GetField("current", members).SetValue(null, prefs);
        var revision = display.GetField("revision", members);
        revision.SetValue(null, (int)revision.GetValue(null) + 1);
        display.GetMethod("Apply", members).Invoke(null, new object[] { form });
        Pump();
    }

    private static string Money(decimal amount)
    {
        return dataAcess.DisplayNumbers.Format(amount);
    }

    private static void Totals(Forms.Form form, decimal cash, decimal bank, decimal credit)
    {
        decimal remaining = 1000m - cash - bank - credit;
        Check(Named<Forms.Label>(form, "labelCashValue").Text == Money(cash) &&
            Named<Forms.Label>(form, "labelBankValue").Text == Money(bank) &&
            Named<Forms.Label>(form, "labelCreditValue").Text == Money(credit) &&
            Named<Forms.Label>(form, "labelRemainingValue").Text == Money(remaining) &&
            Named<Forms.Label>(form, "labelBottomRemainingValue").Text == Money(remaining),
            "payment totals refresh together after a row operation: " + cash + "/" + bank + "/" + credit + "/" + remaining);
    }

    private static void Tabs(Forms.TabControl tabs, float fontSize)
    {
        using (var bold = new Font(tabs.Font, tabs.Font.Style | FontStyle.Bold))
        {
            Check(tabs.TabPages.Count == 3, "cash, combined wallets/banks and credit stay in three tabs");
            for (int i = 0; i < tabs.TabCount; i++)
            {
                tabs.SelectedIndex = i;
                Pump();
                Rectangle header = tabs.GetTabRect(i);
                int textWidth = Forms.TextRenderer.MeasureText(tabs.TabPages[i].Text, bold, Size.Empty,
                    Forms.TextFormatFlags.NoPadding | Forms.TextFormatFlags.SingleLine | Forms.TextFormatFlags.NoPrefix).Width;
                Check(header.Width >= textWidth + 4 && header.Height >= bold.Height &&
                    tabs.ClientRectangle.Contains(header), "complete tab caption at " + fontSize + " pt: " + tabs.TabPages[i].Text
                    + " bounds " + header + " text " + textWidth + " client " + tabs.ClientRectangle);
            }
        }
    }

    private static void DeletePaymentRow(Forms.TabControl tabs, Forms.DataGridView grid)
    {
        tabs.SelectedTab = tabs.TabPages.Cast<Forms.TabPage>().Single(tab => tab.Contains(grid));
        Pump();
        var buttons = grid.Columns.OfType<Forms.DataGridViewButtonColumn>().Where(column => column.Visible).ToArray();
        Check(buttons.Length == 1, grid.Name + " exposes one delete action per payment row");
        if (buttons.Length != 1) return;
        var columnIndex = buttons[0].Index;
        var rows = grid.Rows.Cast<Forms.DataGridViewRow>().Where(row => !row.IsNewRow).ToArray();
        Check(rows.Length == 2, grid.Name + " has two test rows before deletion");
        if (rows.Length != 2) return;
        object kept = rows[1].Cells[0].Value;
        grid.CurrentCell = rows[1].Cells[0];
        var bounds = grid.GetCellDisplayRectangle(columnIndex, rows[0].Index, true);
        Check(bounds.Width > 0 && bounds.Height > 0, grid.Name + " first-row delete button is visibly reachable");
        int x = bounds.Left + bounds.Width / 2, y = bounds.Top + bounds.Height / 2;
        var hit = grid.HitTest(x, y);
        Check(hit.RowIndex == rows[0].Index && hit.ColumnIndex == columnIndex,
            grid.Name + " delete glyph is hit-tested in that row: " + hit);
        grid.GetType().GetMethod("OnMouseDown", members).Invoke(grid,
            new object[] { new Forms.MouseEventArgs(Forms.MouseButtons.Left, 1, x, y, 0) });
        Pump();
        var remaining = grid.Rows.Cast<Forms.DataGridViewRow>().Where(row => !row.IsNewRow).ToArray();
        Check(remaining.Length == 1 && Equals(remaining[0].Cells[0].Value, kept),
            grid.Name + " removes the clicked row even when a different payment row was selected; remaining IDs " +
            string.Join(", ", remaining.Select(row => Convert.ToString(row.Cells[0].Value, CultureInfo.InvariantCulture))) +
            " expected " + kept);
    }

    private static void PaymentGridSearch(Forms.TabControl tabs, Forms.DataGridView grid)
    {
        tabs.SelectedTab = tabs.TabPages.Cast<Forms.TabPage>().Single(tab => tab.Contains(grid));
        Pump();
        grid.CurrentCell = grid.Rows[0].Cells[0];
        grid.BeginEdit(true);
        Pump();
        var combo = grid.EditingControl as Forms.ComboBox;
        object popup = combo == null ? null : PopupFor(combo);
        Check(popup != null && combo.DropDownStyle == Forms.ComboBoxStyle.DropDown,
            "the original native payment account cell supports an inline editable popup");
        if (popup != null)
        {
            var type = popup.GetType();
            var options = (Forms.ListBox)type.GetField("options", members).GetValue(popup);
            var show = type.GetMethod("Show", members);
            AccountPreference().SetValue(null, true, null);
            show.Invoke(popup, new object[] { "اختبار" });
            Check(options.Items.Count == 2, "the payment cell finds text within account names with anywhere matching");
            AccountPreference().SetValue(null, false, null);
            show.Invoke(popup, new object[] { "اختبار" });
            Check(options.Items.Count == 0, "the payment cell uses the same prefix setting");
            type.GetMethod("Close", members).Invoke(popup, null);
        }
        grid.CancelEdit();
        Pump();
    }

    private static DailySalesPaymentPlan PaymentDialog(List<DailySalesPaymentAccount> accounts, string shortage)
    {
        var original = new DailySalesPaymentPlan(1000m) { DifferenceAccountId = 7 };
        original.Lines.Add(new DailySalesPaymentLine(1, 100m, DailySalesPaymentKind.Cash, "نقد أول"));
        original.Lines.Add(new DailySalesPaymentLine(2, 75m, DailySalesPaymentKind.Cash, "نقد ثان"));
        original.Lines.Add(new DailySalesPaymentLine(3, 200m, DailySalesPaymentKind.Bank, "محفظة أولى"));
        original.Lines.Add(new DailySalesPaymentLine(4, 60m, DailySalesPaymentKind.Bank, "محفظة ثانية"));
        original.Lines.Add(new DailySalesPaymentLine(5, 300m, DailySalesPaymentKind.Credit, "آجل أول"));
        original.Lines.Add(new DailySalesPaymentLine(6, 90m, DailySalesPaymentKind.Credit, "آجل ثان"));
        using (var form = new frmDailySalesPayment(original, accounts.Take(2), accounts.Skip(2).Take(2), accounts.Skip(4).Take(2), accounts.Skip(6)))
        {
            form.StartPosition = Forms.FormStartPosition.Manual;
            form.Location = new Point(-10000, -10000);
            form.ShowInTaskbar = false;
            form.Opacity = 0;
            form.ClientSize = new Size(1250, 650);
            ApplyDisplay(form, 9f);
            form.Show();
            Pump();
            var tabs = Named<Forms.TabControl>(form, "paymentTabs");
            Tabs(tabs, 9f);
            ApplyDisplay(form, 16f);
            Tabs(tabs, 16f);
            ApplyDisplay(form, 9f);
            PaymentGridSearch(tabs, Named<Forms.DataGridView>(form, "dgvCash"));
            Totals(form, 175m, 260m, 390m);
            DeletePaymentRow(tabs, Named<Forms.DataGridView>(form, "dgvCash"));
            Totals(form, 75m, 260m, 390m);
            DeletePaymentRow(tabs, Named<Forms.DataGridView>(form, "dgvBank"));
            Totals(form, 75m, 60m, 390m);
            DeletePaymentRow(tabs, Named<Forms.DataGridView>(form, "dgvCredit"));
            Totals(form, 75m, 60m, 90m);

            var description = Named<Forms.TextBox>(form, "txtShortageDescription");
            Check(description.Visible && description.Enabled, "shortage description is editable with a debit difference");
            description.Text = shortage;
            Named<Forms.ComboBox>(form, "cmbDifferenceAccount").SelectedValue = 7L;
            Pump();
            var save = Named<Forms.Button>(form, "btnSave");
            Check(save.Enabled, "payment dialog can confirm valid unequal allocations");
            save.PerformClick();
            Pump();
            Check(original.Lines.Count == 6 && original.Remaining == 175m, "row actions leave the caller's unconfirmed plan intact");
            Check(form.PaymentPlan != null && form.PaymentPlan.Lines.Count == 3 && form.PaymentPlan.Remaining == 775m,
                "payment confirmation returns precisely the three remaining allocations");
            return form.PaymentPlan;
        }
    }

    private static void Journal(DailySalesPaymentPlan plan, List<DailySalesPaymentAccount> accounts, string shortage)
    {
        if (plan == null) return;
        const string original = "ملاحظة الفاتورة 'الأصلية'";
        const string invoice = "825";
        var description = typeof(DailySalesPaymentPlan).GetProperty("ShortageDescription", members);
        Check(Equals(description.GetValue(plan, null), shortage), "confirmed plan keeps the shortage description");
        string sql = DailySalesPaymentJournal.BuildSql(plan, 1, 1m, original, 1, new DateTime(2026,12,3));
        string[] rows = sql.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
            .Where(row => row.StartsWith("insert into tblEntriesDetails", StringComparison.Ordinal)).ToArray();
        var postings = plan.GetAccountingPostings();
        Check(rows.Length == postings.Count, "journal emits each payment and the difference row once");
        Check(!sql.Contains("@docID"), "journal display notes omit the invoice prefix");
        if (rows.Length != postings.Count) return;
        var entries = new DataTable();
        entries.Columns.Add("Notes"); entries.Columns.Add("AccountID", typeof(long)); entries.Columns.Add("Amount", typeof(decimal));
        entries.Columns.Add("PaymentKind", typeof(int)); entries.Columns.Add("LineNote");
        var legacy = new DataTable();
        legacy.Columns.Add("Notes"); legacy.Columns.Add("AccountID", typeof(long)); legacy.Columns.Add("Amount", typeof(decimal));
        for (int i = 0; i < rows.Length; i++)
        {
            Match note = Regex.Match(rows[i], @",N'(?<text>(?:''|[^'])*)',0,");
            Check(note.Success, "journal uses a safe Unicode note literal");
            if (!note.Success) return;
            var posting = postings[i];
            string stored = note.Groups["text"].Value.Replace("''", "'");
            Check(stored == posting.Note + " " + original, "journal stores the row note followed by the invoice note");
            int kind = posting.IsDifference ? 3 : (int)posting.Kind.Value;
            entries.Rows.Add(stored, posting.AccountId, posting.Amount, kind, posting.Note);
            string prefix = posting.IsDifference ? DailySalesPaymentJournal.DifferencePrefix :
                kind == (int)DailySalesPaymentKind.Cash ? DailySalesPaymentJournal.CashPrefix :
                kind == (int)DailySalesPaymentKind.Bank ? DailySalesPaymentJournal.BankPrefix : DailySalesPaymentJournal.CreditPrefix;
            legacy.Rows.Add(prefix + invoice + " " + original + " " + posting.Note, posting.AccountId, posting.Amount);
        }
        foreach (DataTable source in new[] { entries, legacy })
        {
            var restored = DailySalesPaymentJournal.Restore(1000m, source, accounts, "", 7, original, invoice);
            Check(Equals(description.GetValue(restored, null), shortage) && restored.Remaining == plan.Remaining &&
                restored.Lines.Select(line => line.Note).SequenceEqual(plan.Lines.Select(line => line.Note)) &&
                restored.Lines.Select(line => line.Kind).SequenceEqual(plan.Lines.Select(line => line.Kind)),
                "reopening journal rows restores shortage description, payment types and independent line notes");
        }
        var surplus = plan.Clone();
        surplus.InvoiceTotal = 0m;
        string surplusSql = DailySalesPaymentJournal.BuildSql(surplus, 1, 1m, original, 1, new DateTime(2026,12,3));
        Check(surplus.Remaining < 0m && !surplusSql.Contains(shortage.Replace("'", "''")),
            "credit difference does not append the shortage description; remaining " + surplus.Remaining);
    }

    private static void WorkerSuggestions()
    {
        var pumps = new DataTable();
        foreach (string name in new[] { "pumpID", "materialID", "المادة", "فارق القراءة", "سعر اللتر", "القيمة", "workerID" })
            pumps.Columns.Add(name);
        pumps.Rows.Add("1", "3", "بنزين", "2", "150", "300", "5");
        pumps.Rows.Add("2", "3", "بنزين", "3", "150", "450", "5");
        pumps.Rows.Add("3", "3", "بنزين", "3", "200", "600", "6");
        pumps.Rows.Add("4", "4", "سولار", "1", "100", "100", "5");
        pumps.Rows.Add("5", "3", "بنزين", "0", "200", "0", "7");
        var workers = new DataTable();
        workers.Columns.Add("id"); workers.Columns.Add("workerName");
        workers.Rows.Add("5", "علي"); workers.Rows.Add("6", "عمر"); workers.Rows.Add("7", "حسن");
        var suggestions = DailySalesPaymentSuggestionContext.FromRows(pumps, "يمني", workers).GetSuggestions(1000m);
        Check(suggestions.Count == 3, "payment suggestions group the sold pumps by material and worker");
        Check(suggestions.Contains("مقابل بيع 6.66 لتر بنزين من سعر 150 يمني من العامل علي"), "worker name follows the price");
        Check(suggestions.Contains("مقابل بيع 5 لتر بنزين من سعر 200 يمني من العامل عمر"), "same material can have two suggestions");
        Check(!suggestions.Any(text => text.Contains("حسن")), "a pump with no sale creates no description");
    }

    private static void AutomaticInvoicePostings()
    {
        var pumps = new DataTable();
        foreach (string name in new[] { "pumpID", "materialID", "المادة", "فارق القراءة", "سعر اللتر", "القيمة", "workerID" })
            pumps.Columns.Add(name);
        pumps.Rows.Add("1", "3", "بنزين", "١٢٫٢٥", "150", "1837.5", "5");
        pumps.Rows.Add("2", "3", "بنزين", "7.75", "150", "1162.5", "5");
        pumps.Rows.Add("3", "3", "بنزين", "3", "155", "465", "5");
        pumps.Rows.Add("4", "3", "بنزين", "4", "150", "600", "6");
        pumps.Rows.Add("5", "4", "سولار", "11", "200", "2200", "6");
        pumps.Rows.Add("6", "3", "بنزين", "0", "150", "0", "7");
        pumps.Rows.Add("0", "3", "إجمالي البنزين", "27", "150", "4065", "5");
        var workers = new[] { new KeyValuePair<long, string>(5, "علي"), new KeyValuePair<long, string>(6, "عمر"),
            new KeyValuePair<long, string>(7, "حسن") }.ToLookup(worker => worker.Key, worker => worker.Value);
        string invoiceNote = " ملاحظة 'الوردية'\nالتفصيل الثاني ";
        var buildNote = typeof(DailySalesPaymentSuggestionContext).GetMethod("BuildInvoicePostingNote", members);
        var rows = pumps.Rows.Cast<DataRow>();
        string description = (string)buildNote.Invoke(null, new object[] { rows, "يمني", workers, invoiceNote });
        string expected = "مقابل بيع 20 لتر من مادة بنزين بسعر 150 يمني للعامل علي، " +
            "و3 لتر من مادة بنزين بسعر 155 يمني للعامل علي، و4 لتر من مادة بنزين بسعر 150 يمني للعامل عمر، " +
            "و11 لتر من مادة سولار بسعر 200 يمني للعامل عمر ملاحظة 'الوردية'\nالتفصيل الثاني";
        Check(description == expected, "automatic postings use quantities from pump readings, group matching prices and append the invoice note");
        Check((string)buildNote.Invoke(null, new object[] { rows.Skip(5), "يمني", workers, invoiceNote }) == invoiceNote.Trim(),
            "a zero reading and subtotal do not generate a sales description");
        string large = (string)buildNote.Invoke(null, new object[] { rows, "يمني", workers, new string('م', 501) });
        Check(large.Length > 500 && large.EndsWith(new string('م', 501)), "long invoice notes are retained by the formatter");

        var buildSql = typeof(DailySalesPaymentJournal).GetMethod("BuildInvoicePostingsSql", members);
        string sql = (string)buildSql.Invoke(null, new object[] { 6265m, 1L, 1.25m, description, 3L, new DateTime(2026, 12, 3) });
        Check(Regex.Matches(sql, "insert into tblEntriesDetails", RegexOptions.IgnoreCase).Count == 3,
            "the automatic journal still produces purchase cost, inventory and sales postings");
        foreach (string account in new[] { "194", "179", "@saleAccountID" })
            Check(sql.Contains("," + account + ",N'" + expected.Replace("'", "''") + "',0,"),
                "automatic journal posts the Unicode description to " + account);
        Check(!sql.Contains(DailySalesPaymentJournal.CashPrefix), "automatic journal does not create a payment allocation");
    }

    private static void DialogTemplateAndScale()
    {
        Func<string, Forms.MessageBoxButtons, Forms.MessageBoxDefaultButton, Action<Forms.Form>, Forms.DialogResult> show =
            delegate(string text, Forms.MessageBoxButtons buttons, Forms.MessageBoxDefaultButton defaultButton, Action<Forms.Form> assert)
            {
                using (var timer = new Forms.Timer { Interval = 60 })
                {
                    timer.Tick += delegate
                    {
                        var modal = Forms.Application.OpenForms.Cast<Forms.Form>().FirstOrDefault(form => form.Text == "اختبار القالب");
                        if (modal == null) return;
                        timer.Stop();
                        assert(modal);
                    };
                    timer.Start();
                    return dataAcess.Presentation.MessageDialog.Show(text, "اختبار القالب", buttons, Forms.MessageBoxIcon.Question, defaultButton);
                }
            };
        int shortHeight = 0;
        var decision = show("هل تريد الحفظ؟", Forms.MessageBoxButtons.YesNo, Forms.MessageBoxDefaultButton.Button2, delegate(Forms.Form dialog)
        {
            shortHeight = dialog.Height;
            dialog.GetType().GetMethod("ProcessDialogKey", members).Invoke(dialog, new object[] { Forms.Keys.Escape });
            Check(dialog.Visible && dialog.DialogResult == Forms.DialogResult.None, "Escape leaves a Yes/No dialog open");
            Check(((Forms.Button)dialog.AcceptButton).Text == "لا", "the second button is the configured default");
            dialog.GetType().GetMethod("ProcessDialogKey", members).Invoke(dialog, new object[] { Forms.Keys.Enter });
            if (dialog.DialogResult == Forms.DialogResult.None) ((Forms.Button)dialog.AcceptButton).PerformClick();
        });
        Check(decision == Forms.DialogResult.No, "the configured No action returns DialogResult.No");
        var cancel = show(string.Join("\n", Enumerable.Repeat("نص عربي طويل لاختبار تمدد القالب", 12)),
            Forms.MessageBoxButtons.OKCancel, Forms.MessageBoxDefaultButton.Button1, delegate(Forms.Form dialog)
        {
            Check(dialog.Height > shortHeight, "a multiline message increases dialog height");
            dialog.GetType().GetMethod("ProcessDialogKey", members).Invoke(dialog, new object[] { Forms.Keys.Escape });
        });
        Check(cancel == Forms.DialogResult.Cancel, "Escape chooses the real Cancel action");

        var scale = product.GetType("Station_System.PetroXDpi").GetMethod("ScaleForWorkArea", members);
        Func<int, int, float> at = (width, height) => (float)scale.Invoke(null, new object[] { new Size(width, height) });
        Check(at(1920, 1140) == 1.25f, "capture point retains the original physical scale");
        Check(at(960, 570) == .625f && at(3840, 2280) == 2.5f, "scale follows available pixels at the reference aspect ratio");
    }

    private static void HostedReportAndJournals()
    {
        var display = product.GetType("Station_System.PetroXDisplay");
        var install = product.GetType("Station_System.RecordFormLayout").GetMethod("TryApply", members);
        object preferences = display.GetProperty("Current", members).GetValue(null, null);
        var scenarios = new[] { typeof(frmReports), typeof(frmStoreReport), typeof(frm_TankQuantityReport), typeof(dataAcess.forms.frmMixTies), typeof(dataAcess.forms.frmFirstAmounts) };
        foreach (Type formType in scenarios)
        {
            using (var form = formType == typeof(frm_TankQuantityReport) ? new frm_TankQuantityReport() : Designer(formType))
            {
                form.TopLevel = false;
                form.ClientSize = new Size(1440, 800);
                bool installed = (bool)install.Invoke(null, new[] { form, preferences });
                Check(installed, formType.Name + " uses the normal record layout");
                if (!installed) continue;
                foreach (Forms.Control surface in form.Controls.Find("recordFormSurface", true))
                {
                    surface.PerformLayout();
                    var heading = ((System.Windows.Forms.Integration.ElementHost)surface.Controls.Find("recordTitle", true).Single()).Child
                        as dataAcess.Presentation.RecordHeading;
                    if (form is frmReports || form is frmStoreReport || form is frm_TankQuantityReport)
                    {
                        if (heading.Filters.Visibility != Wpf.Visibility.Visible) continue;
                        var grid = surface.Controls.OfType<Forms.DataGridView>().First();
                        var date = surface.Controls.Find(form is frm_TankQuantityReport ? "dtpFrom" : "dtpSale", true).OfType<Forms.DateTimePicker>().Single();
                        int oldTop = grid.Top;
                        Check(date.Width >= 90 && date.CustomFormat == "dd/MM/yyyy", formType.Name + " reserves room for the complete date");
                        heading.Filters.RaiseEvent(new Wpf.RoutedEventArgs(WpfControls.Button.ClickEvent));
                        Check(grid.Top < oldTop, formType.Name + " results gain space after folding filters");
                        heading.Filters.RaiseEvent(new Wpf.RoutedEventArgs(WpfControls.Button.ClickEvent));
                        Check(grid.Top == oldTop, formType.Name + " expands the same filter layout again");
                    }
                    else
                    {
                        var posted = Named<Forms.RadioButton>(surface, "chkDepit");
                        var unposted = Named<Forms.RadioButton>(surface, "chkNotDepit");
                        Check(posted.Parent.Top == unposted.Parent.Top, formType.Name + " shows both posting states on one row");
                        var amount = Named<Forms.TextBox>(surface, "txtAmount");
                        var currency = Named<Forms.ComboBox>(surface, "cmbCurrencies");
                        Check(amount.Parent.Parent.Top == currency.Parent.Parent.Top, formType.Name + " places amount and currency on the same row");
                        var value = Named<Forms.TextBox>(surface, "txtValue");
                        Check(value.Enabled && value.TabStop, formType.Name + " enables direct value entry and keyboard focus");
                        if (formType == typeof(dataAcess.forms.frmMixTies) || formType == typeof(dataAcess.forms.frmFirstAmounts))
                        {
                            int receiptWidth = (int)data.GetType("dataAcess.Presentation.VoucherLayout", true)
                                .GetField("PreferredReceiptCardWidth").GetRawConstantValue();
                            int expectedWidth = (int)product.GetType("Station_System.RecordFormLayout")
                                .GetMethod("VoucherPixels", members).Invoke(null, new object[] { receiptWidth * 1.2 });
                            Rectangle card = (Rectangle)surface.GetType().GetField("cardBounds", members).GetValue(surface);
                            if (expectedWidth < surface.ClientSize.Width - 64)
                                Check(Math.Abs(card.Width - expectedWidth) <= 2, formType.Name + " keeps the field card at 120% of receipt width: " + card.Width + "/" + expectedWidth);
                        }
                    }
                }
            }
        }
    }

    private static void JournalPrecisionAndPostingActions()
    {
        var table = new DataTable();
        table.Columns.Add("parentId", typeof(long));
        table.Columns.Add("mcAmount", typeof(string));
        table.Columns.Add("الحساب", typeof(string));
        table.Columns.Add("المقابل مدين", typeof(string));
        table.Columns.Add("المقابل دائن", typeof(string));
        table.Rows.Add(1L, "0.123456789012345678", "نقد", "", "");
        table.Rows.Add(1L, "-0.123456789012345678", "بنك", "", "");
        var total = table.Rows.Add(1L, "1", "الاجمالي", "1", "1");
        var balance = table.Rows.Add(1L, "0.000000000000000001", "الرصيد", "", "");
        table.Rows.Add(2L, "0.000000000000000001", "نقد", "", "");
        var residual = table.Rows.Add(2L, "0", "الرصيد", "", "");

        var summaries = data.GetType("dataAcess.Presentation.GridSummaryRows", true);
        summaries.GetMethod("NormalizeJournalBalances").Invoke(null, new object[] { table });
        Check(Convert.ToString(total["المقابل مدين"]) == "0.123456789012345678" &&
            Convert.ToString(total["المقابل دائن"]) == "0.123456789012345678", "journal debit and credit totals sum the precise detail values");
        Check(Convert.ToDecimal(balance["mcAmount"], CultureInfo.InvariantCulture) == 0m && Convert.ToString(balance["المقابل مدين"]) == "" &&
            Convert.ToString(balance["المقابل دائن"]) == "", "equal opposing detail values produce an exact zero balance: " +
            Convert.ToString(balance["mcAmount"]) + "/" + Convert.ToString(balance["المقابل مدين"]) + "/" + Convert.ToString(balance["المقابل دائن"]));
        Check(Convert.ToString(residual["mcAmount"]) == "0.000000000000000001" &&
            Convert.ToString(residual["المقابل دائن"]) == "0.000000000000000001", "a genuine sub-cent balance is not rounded away");

        object[] arabicNumber = { "١٢٫٥", 0m };
        bool parsed = (bool)data.GetType("dataAcess.Presentation.MoneyText", true).GetMethod("TryParse")
            .Invoke(null, arabicNumber);
        Check(parsed && (decimal)arabicNumber[1] == 12.5m, "money input parses Arabic digits and decimal separators exactly");

        var buttonKind = product.GetType("Station_System.PL.PetroXIcons", true).GetMethod("ButtonKind", members);
        Check((string)buttonKind.Invoke(null, new object[] { "btnSend", "ترحيل" }) == "post" &&
            (string)buttonKind.Invoke(null, new object[] { "btnUnSend", "إلغاء الترحيل" }) == "unpost",
            "journal posting controls use their dedicated action icons");
    }

    private static void ReportDateEditors(string output)
    {
        var layout = product.GetType("Station_System.RecordFormLayout");
        var install = layout.GetMethod("TryApply", members);
        var reportTypes = new[] { typeof(frmReports), typeof(frmBuyReports), typeof(frmGeneralReport), typeof(frmStoreReport),
            typeof(frmAjoorReprt), typeof(frmAmanatReport), typeof(frm_TankQuantityReport), typeof(frm_TankConsumptionHistory),
            typeof(frm_AccountingReport), typeof(frm_BranchesAccountingReport), typeof(frm_CurrenciesExchDeffReport),
            typeof(frm_SellsAndBuyReports), typeof(dataAcess.forms.frmAccountsReports) };
        foreach (Type type in reportTypes)
        {
            bool tank = type == typeof(frm_TankQuantityReport);
            using (var form = tank || type == typeof(frm_TankConsumptionHistory) ? (Forms.Form)Activator.CreateInstance(type) : Designer(type))
            {
                form.TopLevel = false;
                foreach (int font in new[] { 9, 18 })
                {
                    object preferences = product.GetType("Station_System.DisplayPreferences").GetMethod("CreateDefaults", members).Invoke(null, null);
                    foreach (string category in new[] { "Label", "ComboBox", "DateTime" })
                    {
                        object style = preferences.GetType().GetProperty(category).GetValue(preferences, null);
                        style.GetType().GetProperty("FontSize").SetValue(style, (float)font, null);
                    }
                    form.ClientSize = new Size(font == 9 ? 1440 : 1040, 780);
                    Check((bool)install.Invoke(null, new[] { form, preferences }), type.Name + " installs the report layout");
                    string primaryName = tank ? "dtpFrom" : "dtpSale";
                    if (tank)
                    {
                        var mode = Named<Forms.ComboBox>(form, "cmbPeriod");
                        var start = Named<Forms.DateTimePicker>(form, "dtpFrom");
                        var end = Named<Forms.DateTimePicker>(form, "dtpTo");
                        var visible = layout.GetMethod("LocalVisible", members);
                        Check(mode.Parent == start.Parent && start.Parent == end.Parent && mode.Parent.GetType().Name == "PetroXPeriodField",
                            "tank report uses the shared period frame with the original controls");
                        mode.SelectedIndex = 4;
                        Check((bool)visible.Invoke(null, new object[] { end }), "tank date range activates its second date");
                        mode.SelectedIndex = 2;
                        Check(!(bool)visible.Invoke(null, new object[] { end }) && start.ShowUpDown, "tank month uses its existing spinner and one date");
                        mode.SelectedIndex = font == 9 ? 0 : 4;
                    }

                    foreach (var date in Descendants(form).OfType<Forms.DateTimePicker>())
                    {
                        Check(date.RightToLeft == Forms.RightToLeft.No && !date.RightToLeftLayout, type.Name + "/" + date.Name + " draws the numeric date and arrow in one direction");
                        if (date.Name != primaryName && !(tank && date.Name == "dtpTo" && font == 18)) continue;
                        IntPtr native = date.Handle;
                        date.Parent.PerformLayout();
                        date.Value = new DateTime(2026, 12, 3);
                        int text = Forms.TextRenderer.MeasureText("88/88/8888", date.Font, Size.Empty, Forms.TextFormatFlags.NoPadding).Width;
                        Check(date.CustomFormat == "dd/MM/yyyy" && date.ClientSize.Width >= text + Forms.SystemInformation.VerticalScrollBarWidth + 6,
                            type.Name + " has space for the complete date and native arrow at " + font + "pt");
                        Check(date.Parent.ClientRectangle.Contains(date.Bounds), type.Name + " date fits inside its frame at " + font + "pt");
                        if ((type == typeof(frmReports) || tank) && date.Name == primaryName && font == 9)
                            using (var image = new Bitmap(date.Width, date.Height))
                            {
                                date.DrawToBitmap(image, new Rectangle(Point.Empty, image.Size));
                                image.Save(Path.Combine(output, type.Name + "-date.png"));
                            }
                    }
                    foreach (var material in Descendants(form).OfType<Forms.ComboBox>().Where(combo => combo.Name == "cmbMaterialSale" || combo.Name == "cmbMaterial"))
                        Check(material.Width >= 160, type.Name + " gives the material editor its own readable width");
                }
            }
        }
    }

    private static IEnumerable<Forms.Control> Descendants(Forms.Control form)
    {
        foreach (Forms.Control child in form.Controls)
        {
            yield return child;
            foreach (var nested in Descendants(child)) yield return nested;
        }
    }

    private static Forms.Form Designer(Type type)
    {
        var form = (Forms.Form)FormatterServices.GetUninitializedObject(type);
        var constructor = type.BaseType.GetConstructor(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance, null, Type.EmptyTypes, null);
        var initializer = new DynamicMethod("InitializeGeometryOnly", typeof(void), new[] { typeof(object) }, type, true);
        var instructions = initializer.GetILGenerator();
        instructions.Emit(OpCodes.Ldarg_0);
        instructions.Emit(OpCodes.Castclass, type.BaseType);
        instructions.Emit(OpCodes.Call, constructor);
        instructions.Emit(OpCodes.Ret);
        ((Action<object>)initializer.CreateDelegate(typeof(Action<object>)))(form);
        type.GetMethod("InitializeComponent", members).Invoke(form, null);
        return form;
    }

    [STAThread]
    private static int Main(string[] args)
    {
        string runtime = Path.GetFullPath(args[0]), output = Path.GetFullPath(args[1]);
        Directory.CreateDirectory(output);
        AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs e)
        {
            string name = new AssemblyName(e.Name).Name;
            string dll = Path.Combine(runtime, name + ".dll");
            string exe = Path.Combine(runtime, name + ".exe");
            return File.Exists(dll) ? Assembly.LoadFrom(dll) : File.Exists(exe) ? Assembly.LoadFrom(exe) : null;
        };
        try
        {
            product = Assembly.LoadFrom(Path.Combine(runtime, "PetroX.exe"));
            data = Assembly.LoadFrom(Path.Combine(runtime, "dataAcess.dll"));
            Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("ar-EG");
            product.GetType("Station_System.PetroXDpi", true).GetMethod("InitializeApplication", members).Invoke(null, null);
            Forms.Application.EnableVisualStyles();
            Forms.Application.SetUnhandledExceptionMode(Forms.UnhandledExceptionMode.ThrowException);
            Run();
            WorkerSuggestions();
            AutomaticInvoicePostings();
            JournalPrecisionAndPostingActions();
            DialogTemplateAndScale();
            HostedReportAndJournals();
            ReportDateEditors(output);
        }
        catch (Exception error) { failed++; Console.Error.WriteLine(error); }
        string summary = "Passed=" + passed + " Failed=" + failed + " DatabaseAccess=false";
        File.WriteAllText(Path.Combine(output, "account-payment-results.txt"), summary);
        Console.WriteLine(summary);
        return failed == 0 ? 0 : 1;
    }

    private static void Run()
    {
        var preference = AccountPreference();
        var original = preference.GetValue(null, null);
        FieldInfo store = product.GetType("Station_System.GridLayoutStore").GetField("DirectoryPath", members);
        string previousStore = (string)store.GetValue(null);
        string temporaryStore = Path.Combine(Path.GetTempPath(), "PetroX-AccountPayment-" + Guid.NewGuid().ToString("N"));
        store.SetValue(null, temporaryStore);
        try
        {
            ReportSearchPattern();
            HostedSearch();
            NativeSearch();
            var accounts = new List<DailySalesPaymentAccount>();
            for (int i = 1; i <= 7; i++)
                accounts.Add(new DailySalesPaymentAccount(i, "400" + i, "حساب اختبار " + i,
                    i <= 2 ? "1211" : i <= 4 ? "1212" : "1222"));
            const string shortage = "عجز 'اختبار' إضافي";
            Journal(PaymentDialog(accounts, shortage), accounts, shortage);
        }
        finally
        {
            preference.SetValue(null, original, null);
            store.SetValue(null, previousStore);
            if (Directory.Exists(temporaryStore))
            {
                foreach (string file in Directory.GetFiles(temporaryStore)) File.Delete(file);
                Directory.Delete(temporaryStore);
            }
        }
    }
}
