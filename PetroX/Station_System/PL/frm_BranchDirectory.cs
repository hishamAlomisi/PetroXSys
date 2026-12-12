using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Data;
using dataAcess;
using dataAcess.Presentation;
using Forms = System.Windows.Forms;

namespace Station_System.PL
{
    public sealed class frm_BranchDirectory : BaseForm, IRecordPageHost, IHostedFormPermissionOwner
    {
        private readonly TextBox arabicName, englishName, phone, address, activity;
        private readonly ComboBox account;
        private readonly TextBlock feedback;
        private readonly Button add, edit;
        private readonly HashSet<string> restricted = new HashSet<string>(StringComparer.Ordinal);
        private bool ready;

        public RecordPage Page { get; }
        private DataRowView SelectedBranch => Page.Records.SelectedItem as DataRowView;

        public frm_BranchDirectory()
        {
            Name = nameof(frm_BranchDirectory);
            Text = "إدارة الفروع";
            FormBorderStyle = Forms.FormBorderStyle.None;
            AutoScaleMode = Forms.AutoScaleMode.None;

            var fields = new Grid { Name = "BranchFields" };
            fields.ColumnDefinitions.Add(new ColumnDefinition());
            fields.ColumnDefinitions.Add(new ColumnDefinition { Width = VoucherLayout.FieldColumnGap });
            fields.ColumnDefinitions.Add(new ColumnDefinition());
            for (int row = 0; row < 4; row++) fields.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            Page = new RecordPage { Title = Text, Fields = fields };

            arabicName = TextEditor("ArabicName", BranchDirectoryRepository.ArabicNameLength, 0);
            englishName = TextEditor("EnglishName", BranchDirectoryRepository.EnglishNameLength, 2, FlowDirection.LeftToRight);
            address = TextEditor("Address", BranchDirectoryRepository.DetailLength, 3, multiline: true);
            activity = TextEditor("Activity", BranchDirectoryRepository.DetailLength, 4, multiline: true);
            phone = TextEditor("Phone", BranchDirectoryRepository.PhoneLength, 5, FlowDirection.LeftToRight);
            account = new ComboBox
            {
                Name = "BranchAccount", Style = (Style)Page.FindResource("Choice"), DisplayMemberPath = "AccountCaption",
                SelectedValuePath = "AccountID", MaxDropDownHeight = 320, TabIndex = 1
            };

            AddField(fields, "اسم الفرع بالعربية", arabicName, 2, 0);
            AddField(fields, "حساب الفرع", account, 0, 0);
            AddField(fields, "اسم الفرع بالإنجليزية", englishName, 2, 1);
            AddField(fields, "عنوان الفرع", address, 0, 1);
            AddField(fields, "النشاط", activity, 2, 2);
            AddField(fields, "الهاتف", phone, 0, 2);

            feedback = new TextBlock { FlowDirection = FlowDirection.RightToLeft, TextWrapping = TextWrapping.Wrap, Visibility = Visibility.Collapsed };
            AutomationProperties.SetLiveSetting(feedback, AutomationLiveSetting.Polite);
            Grid.SetRow(feedback, 3);
            Grid.SetColumnSpan(feedback, 3);
            fields.Children.Add(feedback);

            RecordTemplates.AddAction(Page, RecordAction.Exit, "خروج").Click += (sender, e) => Close();
            RecordTemplates.AddAction(Page, RecordAction.Refresh, "تحديث").Click += (sender, e) => Reload(SelectedID());
            RecordTemplates.AddAction(Page, RecordAction.Cancel, "إلغاء").Click += (sender, e) => ClearDraft();
            edit = RecordTemplates.AddAction(Page, RecordAction.Edit, "تعديل");
            add = RecordTemplates.AddAction(Page, RecordAction.Add, "إضافة");
            edit.Name = "btnEdit";
            add.Name = "btnAdd";
            add.Click += (sender, e) => Save(false);
            edit.Click += (sender, e) => Save(true);

            AddColumn("ID", "الرقم", 0.55, 55, "CellNumber");
            AddColumn("BranchNameArabic", "اسم الفرع بالعربية", 1.65, 115);
            AddColumn("BranchNameEnglish", "اسم الفرع بالإنجليزية", 1.5, 125);
            AddColumn("Phone", "الهاتف", 1, 80);
            AddColumn("Address", "العنوان", 1.65, 85);
            AddColumn("Activity", "النشاط", 1.35, 75);
            AddColumn("AccountCaption", "الحساب المحاسبي", 1.8, 125);
            AutomationProperties.SetName(Page.Records, "سجلات الفروع");
            Page.Records.SelectionChanged += (sender, e) => ReadSelection();

            Controls.Add(RecordTemplates.Host(Page, "branchDirectoryScreen"));
            UpdateAvailability();
            Load += (sender, e) => Reload(null);
            AccountDirectoryUpdates.Watch(this, () =>
            {
                if (ready) RefreshAccountChoices(BranchDirectoryRepository.Load().Accounts);
            });
        }

        private TextBox TextEditor(string name, int maxLength, int tabIndex, FlowDirection direction = FlowDirection.RightToLeft, bool multiline = false)
        {
            var editor = new TextBox
            {
                Name = name, Style = (Style)Page.FindResource("TextEntry"), FlowDirection = direction,
                MaxLength = maxLength, TabIndex = tabIndex, AcceptsReturn = multiline
            };
            if (direction == FlowDirection.LeftToRight) editor.TextAlignment = TextAlignment.Left;
            if (multiline)
            {
                editor.TextWrapping = TextWrapping.Wrap;
                editor.MinLines = editor.MaxLines = 2;
                editor.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
            }
            return editor;
        }

        private static void AddField(Grid grid, string caption, Control editor, int column, int row)
        {
            var field = new InputField { Caption = caption, CaptionGroup = column == 0 ? "BranchLeft" : "BranchRight", Content = editor,
                VerticalAlignment = VerticalAlignment.Top };
            if (editor is TextBox { AcceptsReturn: true })
                field.Height = double.NaN;
            AutomationProperties.SetName(editor, caption);
            Grid.SetRow(field, row);
            Grid.SetColumn(field, column);
            grid.Children.Add(field);
        }

        private void AddColumn(string property, string header, double weight, double minimum, string style = "CellText")
        {
            Page.Columns.Add(new DataGridTextColumn
            {
                Header = header, Binding = new Binding("[" + property + "]") { Mode = BindingMode.OneWay },
                Width = new DataGridLength(weight, DataGridLengthUnitType.Star), MinWidth = minimum,
                ElementStyle = (Style)Page.FindResource(style)
            });
        }

        private long? SelectedID() => SelectedBranch?.Row.Field<long>("ID");

        private void RefreshAccountChoices(DataTable choices)
        {
            var selection = account.SelectedItem as DataRowView;
            long? selectedID = selection?.Row.Field<long?>("AccountID");
            bool explicitlyUnlinked = selection != null && !selectedID.HasValue;
            var captions = choices.AsEnumerable().Where(row => !row.IsNull("AccountID"))
                .ToDictionary(row => row.Field<long>("AccountID"), row => row["AccountCaption"]);
            account.ItemsSource = choices.DefaultView;
            if (selectedID.HasValue && captions.ContainsKey(selectedID.Value)) account.SelectedValue = selectedID.Value;
            else account.SelectedIndex = explicitlyUnlinked ? 0 : -1;

            // Preserve the selected branch's original version and its unsaved editor fields.
            if (!(Page.Records.ItemsSource is DataView branches)) return;
            var caption = branches.Table.Columns["AccountCaption"];
            bool readOnly = caption.ReadOnly;
            try
            {
                caption.ReadOnly = false;
                foreach (DataRow row in branches.Table.Rows)
                {
                    var id = row.Field<long?>("AccountID");
                    var value = id.HasValue && captions.TryGetValue(id.Value, out var name) ? name : DBNull.Value;
                    if (!Equals(row[caption], value)) row[caption] = value;
                }
            }
            finally { caption.ReadOnly = readOnly; }
        }

        private bool Reload(long? selectedID)
        {
            try
            {
                var (branches, accounts) = BranchDirectoryRepository.Load();
                ready = true;
                account.ItemsSource = accounts.DefaultView;
                Page.Records.ItemsSource = branches.DefaultView;
                Page.Records.SelectedItem = selectedID.HasValue
                    ? branches.DefaultView.Cast<DataRowView>().FirstOrDefault(row => row.Row.Field<long>("ID") == selectedID.Value)
                    : null;
                if (SelectedBranch != null) Page.Records.ScrollIntoView(SelectedBranch);
                ReadSelection();
                return true;
            }
            catch (Exception error)
            {
                ready = false;
                UpdateAvailability();
                ShowFeedback(error.Message);
                return false;
            }
        }

        private void ReadSelection()
        {
            var row = SelectedBranch;
            arabicName.Text = Convert.ToString(row?["BranchNameArabic"]);
            englishName.Text = Convert.ToString(row?["BranchNameEnglish"]);
            phone.Text = Convert.ToString(row?["Phone"]);
            address.Text = Convert.ToString(row?["Address"]);
            activity.Text = Convert.ToString(row?["Activity"]);
            long? linkedAccount = row?.Row.Field<long?>("AccountID");
            account.SelectedIndex = linkedAccount.HasValue || !ready ? -1 : 0;
            if (linkedAccount.HasValue) account.SelectedValue = linkedAccount.Value;
            ShowFeedback(row?.Row.Field<bool>("IsProtected") == true ? BranchDirectoryRepository.ProtectedBranchMessage : "");
            UpdateAvailability();
        }

        private void ClearDraft()
        {
            if (SelectedBranch != null) Page.Records.SelectedItem = null;
            else ReadSelection();
            arabicName.Focus();
        }

        private void Save(bool editing)
        {
            if (!(editing ? edit : add).IsEnabled) return;
            var row = SelectedBranch;
            var choice = account.SelectedItem as DataRowView;
            // An existing link can be absent from the visible choices. Keep it until a choice is made.
            long? accountID = choice == null ? row?.Row.Field<long?>("AccountID") : choice.Row.Field<long?>("AccountID");
            long savedID;
            try
            {
                savedID = BranchDirectoryRepository.Save(row, arabicName.Text, englishName.Text, phone.Text, address.Text, activity.Text, accountID);
            }
            catch (Exception error)
            {
                ShowFeedback(error.Message);
                return;
            }

            if (Reload(savedID)) ShowFeedback(editing ? "تم تعديل بيانات الفرع." : "تمت إضافة الفرع.");
            else ShowFeedback("حُفظت بيانات الفرع، وتعذّر تحديث السجلات. " + feedback.Text);
        }

        private void ShowFeedback(string message)
        {
            feedback.Text = message;
            feedback.Visibility = message.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
        }

        void IHostedFormPermissions.ApplyRestrictedControls(ICollection<string> names)
        {
            restricted.Clear();
            restricted.UnionWith(names);
            UpdateAvailability();
        }

        private void UpdateAvailability()
        {
            DataRowView selected = SelectedBranch;
            add.IsEnabled = ready && selected == null && !restricted.Contains(add.Name);
            edit.IsEnabled = ready && selected != null && !selected.Row.Field<bool>("IsProtected") && !restricted.Contains(edit.Name);
            foreach (Control editor in new Control[] { arabicName, englishName, phone, address, activity, account })
                editor.IsEnabled = add.IsEnabled || edit.IsEnabled;
        }
    }
}
