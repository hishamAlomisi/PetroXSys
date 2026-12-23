using System;
using System.Collections.Generic;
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
    public sealed class frm_permissions : dataAcess.BaseForm, IRecordPageHost
    {
        // Build the lightweight model once. WPF creates child controls only when expanded.
        private sealed class Grant : INotifyPropertyChanged
        {
            private readonly Grant parent;
            private readonly Action changed;
            private bool selected;
            public string Caption { get; }
            public string Key { get; }
            public Grant[] Children { get; }
            public FontWeight Weight => Children.Length == 0 ? FontWeights.Normal : FontWeights.SemiBold;
            public event PropertyChangedEventHandler PropertyChanged;

            internal Grant(PermissionNode definition, Action changed, bool adminOnly = false, Grant parent = null)
            {
                this.parent = parent;
                this.changed = changed;
                Caption = definition.Caption;
                Key = definition.Key;
                Children = definition.Children.Select(item => new Grant(item, changed, adminOnly, this))
                    .Where(item => !adminOnly || item.Children.Length > 0 || PermissionCatalog.RequiresExplicitGrant(item.Key))
                    .ToArray();
            }

            public bool Selected
            {
                get => selected;
                set
                {
                    if (value == selected) return;
                    SelectAll(value);
                    for (var p = parent; p != null; p = p.parent)
                        p.Set(p.Children.Any(child => child.selected));
                    changed();
                }
            }

            private void Set(bool value)
            {
                if (value == selected) return;
                selected = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Selected)));
            }

            private void SelectAll(bool value)
            {
                Set(value);
                foreach (var child in Children) child.SelectAll(value);
            }

            internal void Read(HashSet<string> grants)
            {
                bool granted = grants != null && grants.Contains(Key);
                foreach (var child in Children) child.Read(granted ? grants : null);
                Set(granted && (Children.Length == 0 || Children.Any(item => item.selected)));
            }

            internal IEnumerable<string> CheckedKeys()
            {
                if (!selected) yield break;
                yield return Key;
                foreach (var child in Children)
                    foreach (var key in child.CheckedKeys()) yield return key;
            }
        }

        private sealed class Subject
        {
            public long GroupID { get; set; }
            public long UserID { get; set; }
            public bool IsAdmin { get; set; }
            public string Caption { get; set; }
        }

        private sealed class BranchChoice
        {
            public long BranchID { get; set; }
            public string Caption { get; set; }
        }

        private readonly ComboBox kind, subject, source;
        private readonly TreeView tree;
        private readonly ListBox destinations, members;
        private readonly TextBlock feedback, memberHeading;
        private readonly Grant fullTree, adminTree;
        private Grant Root => Target?.IsAdmin == true ? adminTree : fullTree;
        private DataSet directory;
        private bool selecting, ready, dirty;
        private bool UserMode => kind.SelectedIndex == 1;
        private Subject Target => subject.SelectedItem as Subject;
        private long SourceID => source.SelectedValue == null ? 0 : Convert.ToInt64(source.SelectedValue);
        public RecordPage Page { get; }

        public frm_permissions() : this(true) { }

        internal frm_permissions(bool initializeData)
        {
            Name = nameof(frm_permissions);
            Text = "إدارة الصلاحيات";
            FormBorderStyle = Forms.FormBorderStyle.None;
            AutoScaleMode = Forms.AutoScaleMode.None;
            var fields = new Grid();
            Page = new RecordPage { Title = Text, Fields = fields, PreferredCardWidth = 860, MinimumFieldsWidth = 670 };
            fields.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            fields.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            fields.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(36, GridUnitType.Star) });
            fields.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(39, GridUnitType.Star) });
            fields.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(25, GridUnitType.Star) });
            kind = AddChoice(fields, 2, "نوع التعيين", "SubjectKind");
            kind.ItemsSource = new[] { "مجموعة", "مستخدم" };
            kind.SelectedIndex = 0;
            subject = AddChoice(fields, 1, "الاسم", "PermissionSubject");
            subject.DisplayMemberPath = "Caption";
            source = AddChoice(fields, 0, "الفرع", "SourceBranch");
            source.DisplayMemberPath = "Caption";
            source.SelectedValuePath = "BranchID";

            feedback = LabelText("", false);
            feedback.Margin = new Thickness(4, 6, 4, 0);
            AutomationProperties.SetLiveSetting(feedback, AutomationLiveSetting.Polite);
            Grid.SetRow(feedback, 1);
            Grid.SetColumnSpan(feedback, 3);
            fields.Children.Add(feedback);

            RecordTemplates.AddAction(Page, RecordAction.Exit, "إغلاق").Click += (s, e) => Close();
            RecordTemplates.AddAction(Page, RecordAction.Refresh, "تحديث").Click += (s, e) => { if (MayDiscard()) Reload(); };
            var inherit = RecordTemplates.AddAction(Page, RecordAction.Cancel, "استعادة صلاحيات المجموعة", 1.65);
            inherit.Name = "btnUseGroup";
            inherit.Click += (s, e) => Save(true);
            var save = RecordTemplates.AddAction(Page, RecordAction.Save, "حفظ الصلاحيات", 1.25);
            save.Name = "btnSave";
            save.Click += (s, e) => Save(false);

            void MarkChanged()
            {
                dirty = true;
                feedback.Text = "تعديلات غير محفوظة. ستُطبّق الشجرة على الفروع المؤشّرة فقط.";
            }
            fullTree = new Grant(PermissionCatalog.Root, MarkChanged);
            adminTree = new Grant(PermissionCatalog.Root, MarkChanged, adminOnly: true);
            tree = CreateTree(fullTree);
            var ledger = new Grid { Background = Brushes.White };
            ledger.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(36, GridUnitType.Star) });
            ledger.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(64, GridUnitType.Star) });
            Grid.SetColumn(tree, 1);
            ledger.Children.Add(tree);
            var side = new Grid { FlowDirection = FlowDirection.RightToLeft, Margin = new Thickness(9, 0, 9, 7) };
            foreach (int weight in new[] { 0, 1, 0, 1 })
                side.RowDefinitions.Add(new RowDefinition { Height = weight == 0 ? GridLength.Auto : new GridLength(weight, GridUnitType.Star) });
            side.Children.Add(LabelText("تطبيق الصلاحيات على الفروع", true));
            destinations = AddList(side, 1, "فروع الحفظ");
            memberHeading = LabelText("أعضاء المجموعة في الفرع", true);
            Grid.SetRow(memberHeading, 2);
            side.Children.Add(memberHeading);
            members = AddList(side, 3, "المجموعة والمستخدمون");
            ledger.Children.Add(side);
            Page.UseLedger(ledger);
            Controls.Add(RecordTemplates.Host(Page, "branchPermissionsScreen"));
            kind.SelectionChanged += (s, e) => Change(kind, e, () => SelectSubjects(null));
            subject.SelectionChanged += (s, e) => Change(subject, e, () => SelectBranches(SourceID));
            source.SelectionChanged += (s, e) => Change(source, e, ReadProfile);
            if (initializeData) Load += (s, e) => Reload();
        }

        private ComboBox AddChoice(Grid grid, int column, string caption, string name)
        {
            var choice = new ComboBox
            {
                Name = name, Style = (Style)Page.FindResource("Choice"), MaxDropDownHeight = 360,
                IsTextSearchEnabled = true, TabIndex = 2 - column
            };
            AutomationProperties.SetName(choice, caption);
            var field = new InputField { Content = choice, Caption = caption, Margin = new Thickness(4, 0, 4, 0) };
            Grid.SetColumn(field, column);
            grid.Children.Add(field);
            return choice;
        }

        private static TextBlock LabelText(string caption, bool bold)
            => new TextBlock
            {
                Text = caption, TextWrapping = TextWrapping.Wrap, FlowDirection = FlowDirection.RightToLeft,
                FontWeight = bold ? FontWeights.Bold : FontWeights.Normal, Margin = new Thickness(2, 6, 2, 6)
            };

        private static ListBox AddList(Grid side, int row, string caption)
        {
            var list = new ListBox { BorderBrush = new SolidColorBrush(Color.FromRgb(174, 197, 228)) };
            AutomationProperties.SetName(list, caption);
            Grid.SetRow(list, row);
            side.Children.Add(list);
            return list;
        }

        private static TreeView CreateTree(Grant root)
        {
            var check = new FrameworkElementFactory(typeof(CheckBox));
            check.SetBinding(CheckBox.ContentProperty, new Binding(nameof(Grant.Caption)));
            check.SetBinding(CheckBox.FontWeightProperty, new Binding(nameof(Grant.Weight)));
            check.SetBinding(CheckBox.IsCheckedProperty, new Binding(nameof(Grant.Selected))
                { Mode = BindingMode.TwoWay, UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged });
            check.SetValue(FrameworkElement.MarginProperty, new Thickness(5, 4, 5, 4));
            check.SetValue(Control.VerticalContentAlignmentProperty, VerticalAlignment.Center);
            var template = new HierarchicalDataTemplate(typeof(Grant))
            {
                ItemsSource = new Binding(nameof(Grant.Children)), VisualTree = check
            };
            var view = new TreeView
            {
                Name = "PermissionTree", FlowDirection = FlowDirection.RightToLeft, FontSize = 14,
                BorderThickness = new Thickness(1, 0, 0, 0), BorderBrush = new SolidColorBrush(Color.FromRgb(174, 197, 228)),
                Padding = new Thickness(8), Background = Brushes.White
            };
            view.Items.Add(new TreeViewItem
            {
                Header = root, HeaderTemplate = template, IsExpanded = true, ItemsSource = root.Children, ItemTemplate = template
            });
            AutomationProperties.SetName(view, "شجرة الصلاحيات");
            return view;
        }

        private void Reload()
        {
            selecting = true;
            ready = false;
            try
            {
                var previous = Target;
                directory = BranchGrantStore.Directory();
                source.IsEnabled = clsSettings.IsAdministrationBranch;
                SelectSubjects(previous);
            }
            catch (Exception error) { feedback.Text = error.Message; }
            finally { selecting = false; }
        }

        private bool MayDiscard() => !dirty || msg.questionMsg("توجد تعديلات غير محفوظة. هل تريد تجاهلها؟");

        private void Change(ComboBox choice, SelectionChangedEventArgs e, Action read)
        {
            if (selecting || directory == null || e.OriginalSource != choice) return;
            selecting = true;
            try
            {
                if (!MayDiscard())
                {
                    if (e.RemovedItems.Count != 0) choice.SelectedItem = e.RemovedItems[0];
                    return;
                }
                ready = false;
                read();
            }
            catch (Exception error) { feedback.Text = error.Message; }
            finally { selecting = false; }
        }

        private void SelectSubjects(Subject previous)
        {
            var candidates = UserMode
                ? directory.Tables["Links"].AsEnumerable().GroupBy(row => Convert.ToInt64(row["UserID"])).Select(rows => new Subject
                    { UserID = rows.Key, GroupID = Convert.ToInt64(rows.First()["GroupID"]), IsAdmin = rows.First().Field<bool>("IsAdmin"), Caption = Convert.ToString(rows.First()["UserName"]) })
                : directory.Tables["Groups"].AsEnumerable().Select(row => new Subject
                    { GroupID = Convert.ToInt64(row["GroupID"]), IsAdmin = row.Field<bool>("IsAdmin"), Caption = Convert.ToString(row["GroupName"]) });
            var choices = candidates.ToArray();
            subject.ItemsSource = choices;
            subject.SelectedItem = choices.FirstOrDefault(item => item.UserID == previous?.UserID && item.GroupID == previous.GroupID)
                ?? choices.FirstOrDefault();
            SelectBranches(SourceID);
        }

        private void SelectBranches(long previous)
        {
            var target = Target;
            var eligible = UserMode ? new HashSet<long>(directory.Tables["Links"].AsEnumerable()
                .Where(row => Convert.ToInt64(row["UserID"]) == target?.UserID)
                .Select(row => Convert.ToInt64(row["BranchID"]))) : null;
            var branches = directory.Tables["Branches"].AsEnumerable()
                .Where(row => eligible == null || eligible.Contains(Convert.ToInt64(row["BranchID"])))
                .Select(row => new BranchChoice { BranchID = Convert.ToInt64(row["BranchID"]), Caption = Convert.ToString(row["Caption"]) }).ToArray();
            source.ItemsSource = branches;
            source.SelectedItem = branches.FirstOrDefault(b => b.BranchID == previous)
                ?? branches.FirstOrDefault(b => b.BranchID == clsSettings.BranchID) ?? branches.FirstOrDefault();
            ReadProfile();
        }

        private void ReadProfile()
        {
            dirty = ready = false;
            var target = Target;
            long branchId = SourceID;
            destinations.Items.Clear();
            members.ItemsSource = null;
            var root = Root;
            var top = (TreeViewItem)tree.Items[0];
            top.Header = root;
            top.ItemsSource = root.Children;
            root.Read(null);
            if (target == null || branchId == 0)
            {
                feedback.Text = "لا توجد سجلات قابلة للتعيين. تحقّق من مجموعات الصلاحيات وربط المستخدمين بالفروع.";
                return;
            }
            foreach (BranchChoice branch in source.Items)
            {
                destinations.Items.Add(new CheckBox
                {
                    Content = branch.Caption, Tag = branch.BranchID, IsChecked = branch.BranchID == branchId,
                    IsEnabled = clsSettings.IsAdministrationBranch, Margin = new Thickness(4, 3, 4, 3)
                });
            }
            memberHeading.Text = UserMode ? "مجموعة المستخدم" : "أعضاء المجموعة في الفرع";
            members.ItemsSource = UserMode
                ? directory.Tables["Groups"].AsEnumerable().Where(row => Convert.ToInt64(row["GroupID"]) == target.GroupID)
                    .Select(row => Convert.ToString(row["GroupName"])).ToArray()
                : directory.Tables["Links"].AsEnumerable().Where(row => Convert.ToInt64(row["GroupID"]) == target.GroupID
                    && Convert.ToInt64(row["BranchID"]) == branchId).Select(row => Convert.ToString(row["UserName"])).ToArray();
            var grants = BranchGrantStore.Read(target.UserID, target.GroupID, branchId, out bool personal);
            if (grants == null) throw new InvalidOperationException("شغّل تحديث قاعدة البيانات أولاً.");
            root.Read(grants);
            feedback.Text = !UserMode ? "تظهر صلاحيات الفرع المختار. حدّد فروع الحفظ لتطبيق الصلاحيات نفسها عليها."
                : personal ? "للمستخدم صلاحيات مستقلة في هذا الفرع. يمكنك استعادة صلاحيات مجموعته."
                : "يستخدم صلاحيات مجموعته في هذا الفرع. الحفظ ينشئ له صلاحيات مستقلة في الفروع المؤشّرة.";
            if (target.IsAdmin) feedback.Text = "تظهر فقط الصلاحيات التي تتطلب منحاً صريحاً لمدراء النظام. " + feedback.Text;
            ready = true;
        }

        private void Save(bool inherit)
        {
            if (!BranchPermissions.Check(this, inherit ? "UseGroup" : "Save")) return;
            if (!ready || Target == null) { feedback.Text = "حدّد المجموعة أو المستخدم والفرع أولاً."; return; }
            if (inherit && !UserMode) { feedback.Text = "اختر نوع التعيين «مستخدم» لاستعادة صلاحيات مجموعته."; return; }
            var selected = destinations.Items.OfType<CheckBox>().Where(box => box.IsChecked == true).ToArray();
            if (selected.Length == 0) { feedback.Text = "حدّد فرعاً واحداً على الأقل للحفظ."; return; }
            string action = inherit ? "استعادة صلاحيات المجموعة للمستخدم" :
                UserMode ? "تعيين صلاحيات مستقلة للمستخدم" : "حفظ صلاحيات المجموعة";
            if (!msg.questionMsg("هل تريد " + action + " «" + Target.Caption + "» في الفروع التالية؟\n"
                + string.Join("، ", selected.Select(box => box.Content)))) return;
            bool saved = false;
            try
            {
                var ids = selected.Select(box => (long)box.Tag).ToArray();
                BranchGrantStore.Save(Target.UserID, Target.GroupID, ids, Root.CheckedKeys(), inherit);
                saved = true;
                dirty = false;
                BranchPermissions.Reload();
                ReadProfile();
                feedback.Text = "تم الحفظ في " + ids.Length + " من الفروع. " + feedback.Text;
            }
            catch (Exception error) { feedback.Text = (saved ? "تم الحفظ وتعذّر تحديث العرض. " : "") + error.Message; }
        }
    }
}
