using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using dataAcess.Presentation;
using Wpf = System.Windows;
using WpfControls = System.Windows.Controls;
using WpfInput = System.Windows.Input;

internal static partial class MenuLayoutRegression
{
    private static void PumpNavigation(Func<bool> finished)
    {
        var until = DateTime.UtcNow.AddSeconds(8);
        while (!finished() && DateTime.UtcNow < until) { Application.DoEvents(); Thread.Sleep(10); }
        if (!finished()) throw new TimeoutException("Navigation fixture did not complete.");
    }

    private static void InstallNavigation(Form form, Func<IReadOnlyList<NavigationField>> collect, Control root, Func<string[]> read, Action<string[]> write)
    {
        typeof(ScreenNavigation).GetMethods(flags).Single(method => method.Name == "Install" && method.GetParameters().Length == 5)
            .Invoke(null, new object[] { form, collect, new[] { root }, read, write });
    }

    private static NavigationField NativeNavigation(Control editor, bool field)
    {
        return new NavigationField(editor, "fixture:" + editor.Name, editor.AccessibleName ?? editor.Name, field,
            delegate { return editor.Enabled && editor.Visible; }, delegate { return editor.ContainsFocus; },
            delegate { editor.Select(); return editor.ContainsFocus; });
    }

    private static void EditNavigation(ContextMenuStrip menu, int item, Action<Form> edit)
    {
        Exception error = null;
        bool completed = false;
        using (var timer = new System.Windows.Forms.Timer { Interval = 40 })
        {
            timer.Tick += delegate
            {
                var dialog = Application.OpenForms.Cast<Form>().FirstOrDefault(form => form.Name == "screenNavigationDialog");
                if (dialog == null) return;
                timer.Stop();
                try { edit(dialog); }
                catch (Exception exception) { error = exception; dialog.Close(); }
                completed = true;
            };
            timer.Start();
            ((ToolStripMenuItem)menu.Items[item]).PerformClick();
            PumpNavigation(delegate { return completed && !Application.OpenForms.Cast<Form>().Any(form => form.Name == "screenNavigationDialog"); });
        }
        if (error != null) throw error;
    }

    private static void NavigationOrderCases(Assembly data, string output)
    {
        using (var form = new Form { ClientSize = new Size(700, 450), StartPosition = FormStartPosition.Manual, Left = -30000, Top = -30000, ShowInTaskbar = false })
        using (var root = new Panel { Dock = DockStyle.Fill })
        {
            var amount = new TextBox { Name = "amount", AccessibleName = "المبلغ", Top = 20 };
            var currency = new ComboBox { Name = "currency", AccessibleName = "العملة", Top = 60 };
            var notes = new TextBox { Name = "notes", AccessibleName = "الملاحظات", Top = 100, Multiline = true };
            var action = new Button { Name = "action", Text = "إضافة", Top = 160 };
            root.Controls.AddRange(new Control[] { amount, currency, notes, action }); form.Controls.Add(root); form.Show();
            var targets = new[] { NativeNavigation(amount, true), NativeNavigation(currency, true), NativeNavigation(notes, true), NativeNavigation(action, false) };
            string[] persisted = { "fixture:notes", "fixture:currency", "fixture:amount" };
            int writes = 0;
            InstallNavigation(form, delegate { return targets; }, root, delegate { return persisted.ToArray(); }, delegate(string[] value) { persisted = value.ToArray(); Interlocked.Increment(ref writes); });
            PumpNavigation(delegate { return ScreenNavigation.Start(form) && notes.Focused; });
            Check(root.ContextMenuStrip.Items.Count == 2, "navigation menu: exactly order and restore commands");
            InstallNavigation(form, delegate { return targets; }, root, delegate { return persisted; }, delegate { writes++; });
            Check(root.ContextMenuStrip.Items.Count == 2, "navigation menu: repeat installation preserves one menu");
            Check(ScreenNavigation.MoveNative(form, false) && currency.Focused, "navigation: Tab follows saved field order");
            Check(ScreenNavigation.MoveNative(form, false) && amount.Focused, "navigation: next Tab reaches next saved field");
            Check(ScreenNavigation.MoveNative(form, true) && currency.Focused, "navigation: Shift+Tab reverses saved order");
            currency.Enabled = false; notes.Focus(); ScreenNavigation.MoveNative(form, false);
            Check(amount.Focused, "navigation: disabled field skipped");
            amount.Hide(); notes.Focus(); ScreenNavigation.MoveNative(form, false);
            Check(action.Focused, "navigation: hidden fields skipped and actions retained after fields");
            amount.Show(); currency.Enabled = true;
            EditNavigation(root.ContextMenuStrip, 0, delegate(Form dialog)
            {
                dialog.GetType().GetMethod("MoveSelected", flags).Invoke(dialog, new object[] { 1 });
                ((Button)dialog.GetType().GetField("close", flags).GetValue(dialog)).PerformClick();
            });
            Check(writes == 0 && persisted[0] == "fixture:notes", "navigation dialog: close discards reordered draft");
            EditNavigation(root.ContextMenuStrip, 1, delegate(Form dialog)
            {
                ((Button)dialog.GetType().GetField("close", flags).GetValue(dialog)).PerformClick();
            });
            Check(writes == 0, "navigation dialog: cancelled reset does not write database");
            EditNavigation(root.ContextMenuStrip, 0, delegate(Form dialog)
            {
                var list = (ListBox)dialog.GetType().GetField("fields", flags).GetValue(dialog);
                Check(list.Items.Count == 3 && ((NavigationField)list.Items[0]).Caption == "الملاحظات", "navigation dialog: human field names shown in saved order");
                dialog.GetType().GetMethod("MoveSelected", flags).Invoke(dialog, new object[] { 1 });
                ((Button)dialog.GetType().GetField("save", flags).GetValue(dialog)).PerformClick();
            });
            Check(writes == 1 && persisted.SequenceEqual(new[] { "fixture:currency", "fixture:notes", "fixture:amount" }), "navigation dialog: save persists complete edited order once");
            using (var reopened = new Form { StartPosition = FormStartPosition.Manual, Left = -30000, Top = -30000, ShowInTaskbar = false })
            {
                var reopenedAmount = new TextBox { Name = "amount", Top = 10 };
                var reopenedCurrency = new ComboBox { Name = "currency", Top = 45 };
                var reopenedNotes = new TextBox { Name = "notes", Top = 80 };
                reopened.Controls.AddRange(new Control[] { reopenedAmount, reopenedCurrency, reopenedNotes }); reopened.Show();
                var reopenedFields = new[] { NativeNavigation(reopenedAmount, true), NativeNavigation(reopenedCurrency, true), NativeNavigation(reopenedNotes, true) };
                InstallNavigation(reopened, delegate { return reopenedFields; }, reopened, delegate { return persisted.ToArray(); }, delegate { });
                PumpNavigation(delegate { return ScreenNavigation.Start(reopened) && reopenedCurrency.Focused; });
                Check(ScreenNavigation.MoveNative(reopened, false) && reopenedNotes.Focused, "navigation: reopening screen reloads and uses persisted order");
                reopened.Close();
            }
            notes.Focus(); ScreenNavigation.MoveNative(form, true);
            Check(currency.Focused, "navigation dialog: saved order applies immediately to open screen");
            EditNavigation(root.ContextMenuStrip, 1, delegate(Form dialog)
            {
                var list = (ListBox)dialog.GetType().GetField("fields", flags).GetValue(dialog);
                Check(((NavigationField)list.Items[0]).Key == "fixture:amount", "navigation dialog: restore shows original defaults");
                ((Button)dialog.GetType().GetField("save", flags).GetValue(dialog)).PerformClick();
            });
            Check(writes == 2 && persisted.Length == 0 && !ScreenNavigation.MoveNative(form, false), "navigation dialog: saved reset returns control to original navigation");
            var merged = ScreenNavigation.OrderedFields(targets, new[] { "removed", "fixture:notes", "fixture:notes" });
            Check(merged.Select(field => field.Key).SequenceEqual(new[] { "fixture:notes", "fixture:amount", "fixture:currency" }), "navigation: stale or duplicated saved keys ignored and new fields appended");
            var longKey = new NavigationField(amount, new string('x', 500), "اسم", true, delegate { return true; }, delegate { return false; }, delegate { return true; });
            Check(longKey.Key.Length <= 240, "navigation: long editor paths fit database key without truncation collisions");
        }
        NavigationWpfCases();
        NavigationCoverage(data);
        NavigationDialogGeometry(output);
        System.IO.File.WriteAllText(System.IO.Path.Combine(output, "navigation-database-access.txt"), "DatabaseAccess=false; UserSettingsModified=false");
    }

    private static void NavigationWpfCases()
    {
        using (var form = new Form { ClientSize = new Size(1150, 680), StartPosition = FormStartPosition.Manual, Left = -30000, Top = -30000, ShowInTaskbar = false })
        using (var host = new System.Windows.Forms.Integration.ElementHost { Name = "receiptScreen", Dock = DockStyle.Fill })
        {
            var view = new dataAcess.forms.ReceiptView();
            host.Child = view; form.Controls.Add(host); form.Show(); Application.DoEvents(); view.UpdateLayout();
            Func<IReadOnlyList<NavigationField>> collect = delegate { return WpfScreenNavigation.Collect(view, host.Name); };
            var all = collect();
            var account = (AccountEntry)view.FindName("Account");
            var date = (DateSelector)view.FindName("EntryDate");
            var notes = (WpfControls.TextBox)view.FindName("Notes");
            Check(all.Count(field => ReferenceEquals(field.Editor, account)) == 1, "WPF navigation: account is one atomic field");
            Check(all.Count(field => ReferenceEquals(field.Editor, date)) == 1, "WPF navigation: date is one atomic field");
            Check(!all.Any(field => field.IsField && (field.Key.EndsWith("/Query") || field.Key.EndsWith("/DateText"))), "WPF navigation: internal search and template editors excluded");
            var fields = new[] { all.Single(field => ReferenceEquals(field.Editor, notes)), all.Single(field => ReferenceEquals(field.Editor, date)), all.Single(field => ReferenceEquals(field.Editor, account)) };
            InstallNavigation(form, collect, form, delegate { return fields.Select(field => field.Key).ToArray(); }, delegate { });
            PumpNavigation(delegate { return ScreenNavigation.Start(form) && notes.IsKeyboardFocusWithin; });
            Check(view.Page.NavigationContextHost.ContextMenu.Items.Count == 2, "WPF navigation: field card receives both context commands");
            Check(ScreenNavigation.MoveNative(form, false) == false, "WPF navigation: native message route leaves WPF key handling intact");
            var source = Wpf.PresentationSource.FromVisual(view);
            view.Page.RaiseEvent(new WpfInput.KeyEventArgs(WpfInput.Keyboard.PrimaryDevice, source, 0, WpfInput.Key.Tab) { RoutedEvent = WpfInput.Keyboard.KeyDownEvent });
            Check(date.IsKeyboardFocusWithin, "WPF navigation: actual Tab event uses saved field order");
            Check(ScreenNavigation.Move(view.Page, false) && account.IsKeyboardFocusWithin, "WPF navigation: saved order focuses account editor");
            Check(ScreenNavigation.Move(view.Page, true) && date.IsKeyboardFocusWithin, "WPF navigation: reverse order focuses date text");
            var table = new System.Data.DataTable(); table.Columns.Add("الرقم", typeof(int)); table.Rows.Add(1);
            view.Page.Records.ItemsSource = table.DefaultView;
            view.Page.Records.IsReadOnly = false; view.Page.Records.Focus(); view.UpdateLayout(); Application.DoEvents();
            Check(view.Page.Records.IsKeyboardFocusWithin, "WPF navigation fixture: editable grid owns keyboard focus");
            Check(!ScreenNavigation.Move(view.Page, false), "WPF navigation: editable grid retains its own cell traversal");
            view.Page.RaiseEvent(new WpfInput.KeyEventArgs(WpfInput.Keyboard.PrimaryDevice, source, 0, WpfInput.Key.Tab) { RoutedEvent = WpfInput.Keyboard.KeyDownEvent });
            Check(view.Page.Records.IsKeyboardFocusWithin, "WPF navigation: actual Tab event does not leave editable grid");
        }
    }

    private static void NavigationCoverage(Assembly data)
    {
        int screens = 0, fields = 0;
        foreach (string name in new[] { "frmBuies", "frmDailySalse3", "frmSpecialBuies", "frmDailySalesPayment", "frm_AccountingReport", "frm_TrialBalance", "frmReports", "frm_accounts", "dataAcess.forms.frmRecivingFound", "dataAcess.forms.frmSpending", "dataAcess.forms.frmMixTies", "dataAcess.forms.frmFirstAmounts", "dataAcess.forms.frmAccountsReports", "dataAcess.forms.frm_TrialBalance", "dataAcess.forms.frmMultiReceipt" })
        {
            using (var form = Construct(name))
            {
                RemoveBusinessEvents(form); Apply(form, 9f);
                var targets = (IReadOnlyList<NavigationField>)Call("ScreenFieldNavigation", "Collect", form);
                var inputs = targets.Where(field => field.IsField).ToArray();
                Check(inputs.Length > 0, "navigation coverage: editable fields discovered on " + name);
                Check(inputs.All(field => !string.IsNullOrWhiteSpace(field.Caption) && field.Key.Length <= 240), "navigation coverage: captions and stable keys available on " + name);
                Check(inputs.Select(field => field.Key).Distinct(StringComparer.OrdinalIgnoreCase).Count() == inputs.Length, "navigation coverage: distinct field keys on " + name);
                screens++; fields += inputs.Length;
            }
        }
        Console.WriteLine("Navigation coverage: screens=" + screens + " fields=" + fields);
    }

    private static void NavigationDialogGeometry(string output)
    {
        var editor = new TextBox { Name = "amount", AccessibleName = "المبلغ" };
        var fields = new[] { NativeNavigation(editor, true), new NavigationField(editor, "fixture:account", "الحساب الفرعي — الحساب المحدد في سند القبض", true, delegate { return true; }, delegate { return false; }, delegate { return true; }) };
        var type = typeof(ScreenNavigation).Assembly.GetType("dataAcess.Presentation.ScreenNavigationDialog", true);
        foreach (float size in new[] { 10f, 14f, 18f })
        using (var dialog = (Form)Activator.CreateInstance(type, flags, null, new object[] { "سند قبض متعدد", fields, fields, new Action<string[]>(delegate { }), false }, null))
        {
            dialog.Font = new Font("Tahoma", size); dialog.StartPosition = FormStartPosition.Manual; dialog.Location = new Point(-30000, -30000);
            Call("PetroXDisplay", "Apply", dialog);
            dialog.Show(); Application.DoEvents();
            Check(!(bool)Call("RecordFormLayout", "IsInstalled", dialog), "navigation dialog: application display policy preserves its own layout");
            foreach (Control button in new[] { (Control)type.GetField("save", flags).GetValue(dialog), (Control)type.GetField("close", flags).GetValue(dialog), (Control)type.GetField("restore", flags).GetValue(dialog), (Control)type.GetField("up", flags).GetValue(dialog), (Control)type.GetField("down", flags).GetValue(dialog) })
            {
                var bounds = dialog.RectangleToClient(button.RectangleToScreen(button.ClientRectangle));
                Check(dialog.ClientRectangle.Contains(bounds), "navigation dialog: action fits at font " + size + " / " + button.Text);
            }
            if (size == 10f) using (var image = new Bitmap(dialog.Width, dialog.Height))
            { dialog.DrawToBitmap(image, new Rectangle(Point.Empty, image.Size)); image.Save(System.IO.Path.Combine(output, "navigation-order-dialog.png")); }
            dialog.Close();
        }
        editor.Dispose();
    }
}
