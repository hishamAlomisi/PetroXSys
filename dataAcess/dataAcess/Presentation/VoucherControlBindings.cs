using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Station_System.PL;
using Forms = System.Windows.Forms;

namespace dataAcess.Presentation
{
    internal sealed partial class VoucherControlBindings
    {
        private readonly RecordPage page;
        internal OpeningRecords OpeningRecords { get; }
        private readonly List<Func<bool>> commit = new List<Func<bool>>();
        private readonly List<Action> pullChoices = new List<Action>();
        private bool bindingChoices;
        private (DataTable Accounts, DataTable Funds, DataTable Currencies, long Revision) catalogs;
        private static readonly BindingFlags eventFlags = BindingFlags.Instance | BindingFlags.NonPublic;

        internal VoucherControlBindings(Forms.Form form, FrameworkElement view, RecordPage recordPage,
            string hostName = "customerVoucherScreen")
        {
            using var timing = FormOpeningTiming.Measure("Voucher source reparenting and ElementHost");
            OpeningRecords = new OpeningRecords(view.Dispatcher, form);
            page = recordPage;
            var sources = new Forms.Control { Name = "voucherDataSources", Visible = false, TabStop = false,
                BindingContext = form.BindingContext };
            foreach (Forms.Control control in form.Controls.Cast<Forms.Control>().ToArray()) sources.Controls.Add(control);
            form.Controls.Add(sources);
            form.AcceptButton = null;
            form.CancelButton = null;
            form.RightToLeft = Forms.RightToLeft.No;
            form.RightToLeftLayout = false;
            form.Controls.Add(RecordTemplates.Host(view, hostName));
            form.Disposed += (sender, args) => OpeningRecords.Cancel();
        }

        private void State(Forms.Control source, UIElement target, bool readOnly = false)
        {
            void Update() => target.IsEnabled = source.Enabled || readOnly;
            source.EnabledChanged += (sender, args) => Update();
            Update();
        }

        private static void Raise(Forms.Control source, string method, EventArgs args) =>
            typeof(Forms.Control).GetMethod(method, eventFlags).Invoke(source, new object[] { args });

        private static void EditorEvents(Forms.Control source, UIElement target)
        {
            NativeEditorEvents.Attach(source,(FrameworkElement)target);
        }

        internal void Text(Forms.TextBox source, TextBox editor, bool readOnly = false)
        {
            bool updating = false;
            Action pull = () =>
            {
                if (updating) return;
                updating = true;
                try
                {
                    if (editor.Text != source.Text) editor.Text = source.Text;
                    editor.IsReadOnly = readOnly || source.ReadOnly;
                    editor.MaxLength = source.MaxLength;
                }
                finally { updating = false; }
            };
            source.TextChanged += (sender, args) => pull();
            source.ReadOnlyChanged += (sender, args) => pull();
            editor.TextChanged += (sender, args) =>
            {
                if (updating) return;
                updating = true;
                try { NativeEditorEvents.SetText(source,editor.Text); }
                finally { updating = false; }
            };
            State(source, editor, readOnly);
            EditorEvents(source, editor);
            pull();
        }

        internal void Date(Forms.DateTimePicker source, DateSelector editor)
        {
            editor.MinDate = source.MinDate.Date;
            editor.MaxDate = source.MaxDate.Date;
            bool updating = false;
            source.ValueChanged += (sender, args) =>
            {
                if (updating) return;
                updating = true;
                try { editor.Value = source.Value; editor.ResetText(); }
                finally { updating = false; }
            };
            editor.ValueChanged += (sender, args) =>
            {
                if (updating) return;
                updating = true;
                try { source.Value = editor.Value; }
                finally { updating = false; }
            };
            commit.Add(() => !editor.IsEnabled || editor.TryCommit());
            State(source, editor);
            EditorEvents(source,editor);
            editor.Value = source.Value;
        }

        internal static void BindUserFilter(CheckBox editor, Action refresh)
        {
            // Click includes keyboard activation, without treating resets during loading as user requests.
            editor.Click += (sender, args) =>
            {
                if (editor.IsChecked != true && !BranchPermissions.Check("frm_Users", "ViewOthers"))
                {
                    editor.IsChecked = true;
                    return;
                }
                refresh();
            };
        }

        internal void Check(Forms.CheckBox source, CheckBox editor)
        {
            bool updating = false;
            source.CheckedChanged += (sender, args) =>
            {
                if (!updating) editor.IsChecked = source.Checked;
            };
            RoutedEventHandler push = (sender, args) =>
            {
                updating = true;
                try
                {
                    source.Checked = editor.IsChecked == true;
                    // A native validation handler can reject a change and restore the previous value.
                    if (source.Checked != editor.IsChecked) editor.IsChecked = source.Checked;
                }
                finally { updating = false; }
            };
            editor.Checked += push;
            editor.Unchecked += push;
            editor.Click+=(sender,args)=>NativeEditorEvents.RaiseBusiness(source,"Click",EventArgs.Empty);
            editor.Content = source.Text;
            editor.IsChecked = source.Checked;
            State(source, editor);
            EditorEvents(source,editor);
        }

        private static IEnumerable ChoiceItems(Forms.ComboBox source)
        {
            if (source.DataSource is IListSource list) return list.GetList();
            return source.DataSource as IEnumerable ?? source.Items.Cast<object>().ToArray();
        }

        internal void BindChoices(Action bind)
        {
            bindingChoices = true;
            try { bind(); }
            finally
            {
                bindingChoices = false;
                foreach (var pull in pullChoices) pull();
            }
        }

        internal void BindCatalogs(Action bind, bool onlyIfChanged)
        {
            var current = ReferenceData.VoucherCatalogs;
            if (onlyIfChanged && catalogs.Equals(current)) return;
            BindChoices(bind);
            catalogs = current;
        }

        private void WatchChoice(Forms.ComboBox source, Action pull)
        {
            pullChoices.Add(pull);
            EventHandler changed = (sender, args) => { if (!bindingChoices) pull(); };
            source.DataSourceChanged += changed;
            source.DisplayMemberChanged += changed;
            source.ValueMemberChanged += changed;
            source.SelectedIndexChanged += changed;
            source.SelectedValueChanged += changed;
            source.TextChanged += changed;
            pull();
        }

        internal void Choice(Forms.ComboBox source, ComboBox editor)
        {
            bool updating = false;
            object catalog = null;
            string display = null, value = null;
            Action pull = () =>
            {
                if (updating) return;
                updating = true;
                try
                {
                    if (catalog != source.DataSource || display != source.DisplayMember || value != source.ValueMember || editor.ItemsSource == null)
                    {
                        catalog = source.DataSource;
                        display = source.DisplayMember;
                        value = source.ValueMember;
                        var items = ChoiceItems(source);
                        var properties = Forms.ListBindingHelper.GetListItemProperties(items);
                        editor.DisplayMemberPath = properties.Find(display, true)?.Name ?? display;
                        editor.SelectedValuePath = properties.Find(value, true)?.Name ?? value;
                        editor.ItemsSource = items;
                    }
                    editor.SelectedIndex = source.SelectedIndex;
                    if (editor.IsEditable && editor.Text != source.Text) editor.Text = source.Text;
                }
                finally { updating = false; }
            };
            editor.SelectionChanged += (sender, args) =>
            {
                if (updating) return;
                updating = true;
                try { source.SelectedIndex = editor.SelectedIndex; }
                finally { updating = false; }
                if (!editor.IsEditable || editor.SelectedIndex >= 0) pull();
                NativeEditorEvents.Raise(source,"OnSelectionChangeCommitted",EventArgs.Empty);
            };
            if (editor.IsEditable)
                editor.AddHandler(TextBox.TextChangedEvent, new TextChangedEventHandler((sender, args) =>
                {
                    if (updating || !(args.OriginalSource is TextBox text)) return;
                    updating = true;
                    try { source.Text = text.Text; }
                    finally { updating = false; }
                }), true);
            editor.DropDownOpened+=(sender,args)=>NativeEditorEvents.Raise(source,"OnDropDown",EventArgs.Empty);
            editor.DropDownClosed+=(sender,args)=>NativeEditorEvents.Raise(source,"OnDropDownClosed",EventArgs.Empty);
            State(source, editor);
            EditorEvents(source,editor);
            _ = source.Handle;
            WatchChoice(source, pull);
        }

        internal void Account(Forms.ComboBox source, AccountEntry editor)
        {
            // Configure the binding before giving WinForms the account rows,
            // so it creates the list with the final display and value members.
            source.DisplayMember = "accountName";
            source.ValueMember = "id";
            bool updating = false;
            object catalog = null;
            string display = null, value = null;
            Action pull = () =>
            {
                if (updating) return;
                updating = true;
                try
                {
                    if (catalog != source.DataSource || display != source.DisplayMember || value != source.ValueMember)
                    {
                        using var timing = FormOpeningTiming.Measure("WPF account list binding");
                        catalog = source.DataSource;
                        display = source.DisplayMember;
                        value = source.ValueMember;
                        var accounts = new List<DailySalesPaymentAccount>();
                        foreach (var row in ChoiceItems(source).OfType<DataRowView>())
                            if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(display))
                                accounts.Add(new DailySalesPaymentAccount(Convert.ToInt64(row[value]),
                                    row.Row.Table.Columns.Contains("accountNumber") ? Convert.ToString(row["accountNumber"]) : "",
                                    Convert.ToString(row[display]), row.Row.Table.Columns.Contains("fatherNumber") ? Convert.ToString(row["fatherNumber"]) : ""));
                        editor.SetAccounts(accounts);
                    }
                    if (source.SelectedIndex >= 0) editor.SelectId(source.SelectedValue);
                    else editor.Choose(null);
                    if (editor.Editor.Text != source.Text) editor.Editor.Text = source.Text;
                }
                finally { updating = false; }
            };
            Action push = () =>
            {
                if (updating) return;
                updating = true;
                try
                {
                    if (editor.SelectedAccount == null)
                    {
                        source.SelectedIndex = -1;
                        source.Text = editor.Editor.Text;
                    }
                    else
                    {
                        string id = editor.SelectedAccount.Id.ToString(System.Globalization.CultureInfo.InvariantCulture);
                        int index = source.Items.Cast<object>().ToList().FindIndex(item => item is DataRowView row && Convert.ToString(row[source.ValueMember]) == id);
                        source.SelectedIndex = index;
                    }
                }
                finally { updating = false; }
            };
            editor.SelectionChanged += (sender, args) => {if(updating)return;push();NativeEditorEvents.Raise(source,"OnSelectionChangeCommitted",EventArgs.Empty);};
            editor.Editor.TextChanged += (sender, args) => push();
            State(source, editor);
            EditorEvents(source, editor);
            // The WPF editor presents the list. Its hidden WinForms source only needs the managed binding.
            WatchChoice(source, pull);
        }

        internal void Action(Forms.Control source, Button button, bool validate = false)
        {
            State(source, button);
            EditorEvents(source,button);
            var operation = (button as RecordButton)?.Action switch
            {
                RecordAction.Add => "Add",
                RecordAction.Edit => "Edit",
                RecordAction.Remove => "Delete",
                RecordAction.Print => "Print",
                _ => null
            };
            button.Click += (sender, args) =>
            {
                // Check before WPF validation. The WinForms handlers also protect direct invocations.
                if (!button.IsEnabled || operation != null && !BranchPermissions.Check(source.FindForm(), operation)) return;
                if (validate && commit.Any(flush => !flush()) || source.CausesValidation && !NativeEditorEvents.ValidateFocused(source.FindForm())) return;
                Raise(source, "OnClick", EventArgs.Empty);
            };
        }
    }
}
