using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using dataAcess;
using dataAcess.Presentation;
using Forms = System.Windows.Forms;

namespace Station_System.PL
{
    internal sealed class BranchAccessChoice : INotifyPropertyChanged
    {
        public long BranchID { get; set; }
        public string BranchCaption { get; set; }
        private bool isChecked;
        public bool IsChecked
        {
            get => isChecked;
            set
            {
                if (isChecked == value) return;
                isChecked = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsChecked)));
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;
    }

    public sealed class frm_UserBranches : BaseForm, IRecordPageHost, IHostedFormPermissionOwner
    {
        private readonly ComboBox user, defaultBranch;
        private readonly TextBox notes;
        private readonly ListBox branches;
        private readonly TextBlock feedback;
        private readonly Button add, edit, delete;
        private readonly ObservableCollection<BranchAccessChoice> choices = new ObservableCollection<BranchAccessChoice>();
        private readonly HashSet<string> restricted = new HashSet<string>(StringComparer.Ordinal);
        private DataSet data;
        private UserBranchSnapshot snapshot;
        private bool reading, ready;

        public RecordPage Page { get; }

        public frm_UserBranches() : this(true) { }

        internal frm_UserBranches(bool initializeData)
        {
            Name = nameof(frm_UserBranches);
            Text = "ربط المستخدمين بالفروع";
            FormBorderStyle = Forms.FormBorderStyle.None;
            AutoScaleMode = Forms.AutoScaleMode.None;
            var fields = new Grid { Name = "UserBranchFields" };
            fields.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(35, GridUnitType.Star) });
            fields.ColumnDefinitions.Add(new ColumnDefinition { Width = VoucherLayout.FieldColumnGap });
            fields.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(65, GridUnitType.Star) });
            fields.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            fields.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            Page = new RecordPage { Title = Text, Fields = fields };

            var details = new Grid { Name = "UserBranchDetails", VerticalAlignment = VerticalAlignment.Top };
            for (int row = 0; row < 3; row++) details.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            user = new ComboBox
            {
                Name = "BranchUser", Style = (Style)Page.FindResource("Choice"),
                DisplayMemberPath = "UserName", SelectedValuePath = "UserID", MaxDropDownHeight = 320, TabIndex = 0
            };
            defaultBranch = new ComboBox
            {
                Name = "DefaultBranch", Style = (Style)Page.FindResource("Choice"),
                DisplayMemberPath = "BranchCaption", SelectedValuePath = "BranchID", MaxDropDownHeight = 320, TabIndex = 1
            };
            notes = new TextBox
            {
                Name = "BranchNotes", Style = (Style)Page.FindResource("TextEntry"),
                MaxLength = UserBranchesRepository.NotesLength, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap,
                MinLines = 2, MaxLines = 2, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, TabIndex = 2
            };
            AddField(details, "المستخدم", user, 0);
            AddField(details, "الفرع الافتراضي", defaultBranch, 1);
            AddField(details, "ملاحظات", notes, 2);
            Grid.SetColumn(details, 2);
            fields.Children.Add(details);

            var branchPanel = new Grid { FlowDirection = FlowDirection.RightToLeft, Height = 114, VerticalAlignment = VerticalAlignment.Top };
            details.SizeChanged += (sender, args) => branchPanel.Height = details.ActualHeight;
            var check = new FrameworkElementFactory(typeof(CheckBox));
            check.SetBinding(CheckBox.ContentProperty, new Binding(nameof(BranchAccessChoice.BranchCaption)));
            check.SetBinding(CheckBox.IsCheckedProperty, new Binding(nameof(BranchAccessChoice.IsChecked))
                { Mode = BindingMode.TwoWay, UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged });
            check.SetValue(FrameworkElement.MarginProperty, new Thickness(4));
            branches = new ListBox
            {
                Name = "AvailableBranches", ItemsSource = choices, ItemTemplate = new DataTemplate { VisualTree = check },
                Background = Brushes.White, BorderBrush = new SolidColorBrush(Color.FromRgb(157, 184, 219)),
                BorderThickness = new Thickness(1), TabIndex = 3, ToolTip = "الفروع المتاحة للمستخدم"
            };
            ScrollViewer.SetVerticalScrollBarVisibility(branches, ScrollBarVisibility.Auto);
            ScrollViewer.SetHorizontalScrollBarVisibility(branches, ScrollBarVisibility.Auto);
            AutomationProperties.SetName(branches, "الفروع المتاحة للمستخدم");
            branchPanel.Children.Add(branches);
            fields.Children.Add(branchPanel);

            feedback = new TextBlock { FlowDirection = FlowDirection.RightToLeft, TextWrapping = TextWrapping.Wrap, Visibility = Visibility.Collapsed };
            AutomationProperties.SetLiveSetting(feedback, AutomationLiveSetting.Polite);
            Grid.SetRow(feedback, 1);
            Grid.SetColumnSpan(feedback, 3);
            fields.Children.Add(feedback);

            RecordTemplates.AddAction(Page, RecordAction.Exit, "إغلاق").Click += (sender, args) => Close();
            RecordTemplates.AddAction(Page, RecordAction.Refresh, "تحديث").Click += (sender, args) => Reload(snapshot?.UserID);
            RecordTemplates.AddAction(Page, RecordAction.Cancel, "إلغاء").Click += (sender, args) => ReadUser();
            delete = RecordTemplates.AddAction(Page, RecordAction.Remove, "حذف");
            edit = RecordTemplates.AddAction(Page, RecordAction.Edit, "تعديل");
            add = RecordTemplates.AddAction(Page, RecordAction.Add, "إضافة");
            add.Name = "btnAdd";
            edit.Name = "btnEdit";
            delete.Name = "btnDelete";
            add.Click += (sender, args) => Save(false);
            edit.Click += (sender, args) => Save(true);
            delete.Click += (sender, args) => Delete();
            AddColumn("UserID", "رقم المستخدم", .65, 80, "CellNumber");
            AddColumn("UserName", "المستخدم", 1.2, 105);
            AddColumn("AllowedBranches", "الفروع المتاحة", 2.5, 150);
            AddColumn("DefaultBranchCaption", "الفرع الافتراضي", 1.3, 110);
            AddColumn("Notes", "ملاحظات", 2, 120);
            AutomationProperties.SetName(Page.Records, "سجلات ربط المستخدمين بالفروع");
            user.SelectionChanged += (sender, args) => { if (!reading) ReadUser(); };
            Page.Records.SelectionChanged += (sender, args) =>
            {
                if (!reading && Page.Records.SelectedItem is DataRowView row) user.SelectedValue = row["UserID"];
            };
            Controls.Add(RecordTemplates.Host(Page, "userBranchesScreen"));
            UpdateAvailability();
            if (initializeData) Load += (sender, args) => Reload(null);
        }

        private void AddField(Grid fields, string caption, Control editor, int row)
        {
            var field = new InputField { Caption = caption, CaptionGroup = "UserBranchCaptions", Content = editor };
            if (editor == notes)
                field.Height = double.NaN;
            AutomationProperties.SetName(editor, caption);
            Grid.SetRow(field, row);
            fields.Children.Add(field);
        }

        private void AddColumn(string property, string caption, double weight, double minimum, string style = "CellText")
        {
            Page.Columns.Add(new DataGridTextColumn
            {
                Header = caption, Binding = new Binding("[" + property + "]") { Mode = BindingMode.OneWay },
                Width = new DataGridLength(weight, DataGridLengthUnitType.Star), MinWidth = minimum,
                ElementStyle = (Style)Page.FindResource(style)
            });
        }

        private bool Reload(long? userID)
        {
            try
            {
                ApplyData(UserBranchesRepository.Load(), userID);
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

        internal void ApplyData(DataSet loaded, long? userID)
        {
            reading = true;
            try
            {
                data = loaded;
                choices.Clear();
                foreach (DataRow row in data.Tables["Branches"].Rows)
                {
                    var choice = new BranchAccessChoice { BranchID = row.Field<long>("BranchID"), BranchCaption = Convert.ToString(row["BranchCaption"]) };
                    choice.PropertyChanged += (sender, args) => { if (!reading) UpdateDefaultChoices(); };
                    choices.Add(choice);
                }
                DataTable users = data.Tables["Users"];
                users.Columns.Add("AllowedBranches", typeof(string));
                users.Columns.Add("Notes", typeof(string));
                users.Columns.Add("LinkCount", typeof(int));
                foreach (DataRow row in users.Rows)
                {
                    var links = data.Tables["Links"].AsEnumerable().Where(link => link.Field<long>("UserID") == row.Field<long>("UserID")).ToArray();
                    var ids = new HashSet<long>(links.Select(link => link.Field<long>("BranchID")));
                    row["AllowedBranches"] = string.Join("، ", choices.Where(choice => ids.Contains(choice.BranchID)).Select(choice => choice.BranchCaption));
                    row["Notes"] = string.Join(Environment.NewLine, links.Select(link => Convert.ToString(link["Notes"])).Distinct());
                    row["LinkCount"] = links.Length;
                }
                ready = true;
                user.ItemsSource = users.DefaultView;
                Page.Records.ItemsSource = new DataView(users) { RowFilter = "LinkCount > 0" };
                user.SelectedIndex = -1;
                if (userID.HasValue) user.SelectedValue = userID.Value;
            }
            finally { reading = false; }
            ReadUser();
        }

        private void ReadUser()
        {
            reading = true;
            try
            {
                var row = user.SelectedItem as DataRowView;
                snapshot = row == null ? null : UserBranchSnapshot.Capture(row.Row, data.Tables["Links"]);
                var ids = snapshot == null ? new HashSet<long>() : new HashSet<long>(data.Tables["Links"].AsEnumerable()
                    .Where(link => link.Field<long>("UserID") == snapshot.UserID).Select(link => link.Field<long>("BranchID")));
                foreach (var choice in choices) choice.IsChecked = ids.Contains(choice.BranchID);
                notes.Text = Convert.ToString(row?["Notes"]);
                defaultBranch.ItemsSource = choices.Where(choice => choice.IsChecked).ToArray();
                defaultBranch.SelectedIndex = -1;
                if (snapshot?.DefaultBranchID != null) defaultBranch.SelectedValue = snapshot.DefaultBranchID.Value;
                Page.Records.SelectedItem = Page.Records.Items.Cast<DataRowView>().FirstOrDefault(record => snapshot != null && record.Row.Field<long>("UserID") == snapshot.UserID);
                if (Page.Records.SelectedItem != null) Page.Records.ScrollIntoView(Page.Records.SelectedItem);
            }
            finally { reading = false; }
            ShowFeedback("");
            UpdateAvailability();
        }

        private void UpdateDefaultChoices()
        {
            object selected = defaultBranch.SelectedValue;
            defaultBranch.ItemsSource = choices.Where(choice => choice.IsChecked).ToArray();
            defaultBranch.SelectedIndex = -1;
            if (selected is long id && choices.Any(choice => choice.IsChecked && choice.BranchID == id)) defaultBranch.SelectedValue = id;
        }

        private void Save(bool editing)
        {
            if (!(editing ? edit : add).IsEnabled) return;
            if (snapshot == null) { ShowFeedback("اختر المستخدم أولاً."); return; }
            bool existing = snapshot.Versions.Count > 0;
            // Both buttons can save the selection. Enforce the permission for the actual write.
            if (restricted.Contains(existing ? edit.Name : add.Name))
            {
                ShowFeedback(existing ? "ليس لديك صلاحية تعديل ربط المستخدم بالفروع." : "ليس لديك صلاحية إضافة ربط المستخدم بالفروع.");
                return;
            }
            if (!editing && existing && Forms.MessageBox.Show("المستخدم مرتبط بالفروع مسبقاً. هل تريد تعديل ربطه بالاختيارات الحالية؟",
                Text, Forms.MessageBoxButtons.YesNo, Forms.MessageBoxIcon.Question) != Forms.DialogResult.Yes) return;
            try
            {
                long? defaultID = defaultBranch.SelectedValue is long id ? id : (long?)null;
                UserBranchesRepository.Save(snapshot, choices.Where(choice => choice.IsChecked).Select(choice => choice.BranchID).ToArray(), defaultID, notes.Text);
                if (Reload(snapshot.UserID)) ShowFeedback(existing ? "تم تعديل ربط المستخدم بالفروع." : "تمت إضافة ربط المستخدم بالفروع.");
                else ShowFeedback("تم الحفظ وتعذّر تحديث السجلات. " + feedback.Text);
            }
            catch (Exception error) { ShowFeedback(error.Message); }
        }

        private void Delete()
        {
            if (!delete.IsEnabled) return;
            if (snapshot == null || snapshot.Versions.Count == 0) { ShowFeedback("اختر مستخدماً له ربط محفوظ أولاً."); return; }
            string confirmation = clsSettings.IsAdministrationBranch
                ? "سيتم حذف كافة روابط الفروع للمستخدم المحدد ومسح فرعه الافتراضي. هل تريد المتابعة؟"
                : "سيتم حذف ربط المستخدم بالفرع الحالي فقط ومسح الفرع الافتراضي إذا كان هو الفرع الحالي. هل تريد المتابعة؟";
            if (Forms.MessageBox.Show(confirmation,
                "حذف ربط المستخدم بالفروع", Forms.MessageBoxButtons.YesNo, Forms.MessageBoxIcon.Warning) != Forms.DialogResult.Yes) return;
            try
            {
                long userID = snapshot.UserID;
                UserBranchesRepository.Delete(snapshot);
                if (Reload(userID)) ShowFeedback("تم حذف ربط المستخدم بالفروع.");
                else ShowFeedback("تم الحذف وتعذّر تحديث السجلات. " + feedback.Text);
            }
            catch (Exception error) { ShowFeedback(error.Message); }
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
            add.IsEnabled = ready && !restricted.Contains(add.Name);
            edit.IsEnabled = ready && !restricted.Contains(edit.Name);
            delete.IsEnabled = ready && !restricted.Contains(delete.Name);
            user.IsEnabled = ready;
            branches.IsEnabled = defaultBranch.IsEnabled = notes.IsEnabled = ready;
        }
    }
}
