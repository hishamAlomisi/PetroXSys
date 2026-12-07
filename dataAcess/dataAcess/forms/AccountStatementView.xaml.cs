using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using dataAcess.Presentation;

namespace dataAcess.forms
{
    public sealed class StatementActionRow : UniformGrid
    {
        public bool CompactActions { get; set; }
        public bool KeepSingleRow { get; set; }

        protected override Size MeasureOverride(Size constraint)
        {
            var visible = Children.Cast<UIElement>().Where(child => child.Visibility != Visibility.Collapsed).ToArray();
            foreach (UIElement child in visible) child.Measure(new Size(double.PositiveInfinity, constraint.Height));
            if (CompactActions)
            {
                var rows = CompactRows(constraint.Width).ToArray();
                return new Size(rows.Select(row => row.Sum(child => child.DesiredSize.Width)).DefaultIfEmpty(0).Max(),
                    rows.Sum(row => row.Max(child => child.DesiredSize.Height)));
            }
            double widest = visible.Select(child => child.DesiredSize.Width).DefaultIfEmpty(1).Max();
            if(KeepSingleRow)
            {
                Columns=Math.Max(1,visible.Length);Rows=1;
                double required=widest*visible.Length;
                if(Math.Abs(MinWidth-required)>0.5)MinWidth=required;
                return base.MeasureOverride(new Size(Math.Max(required,constraint.Width),constraint.Height));
            }
            int count = double.IsInfinity(constraint.Width) || widest <= 0
                ? visible.Length : Math.Min(visible.Length, (int)(constraint.Width / widest));
            count = Math.Max(1, count);
            if (Columns != count) Columns = count;
            return base.MeasureOverride(constraint);
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            if (!CompactActions) return base.ArrangeOverride(finalSize);
            double top = 0;
            foreach (var row in CompactRows(finalSize.Width))
            {
                double extra = Math.Max(0, finalSize.Width - row.Sum(child => child.DesiredSize.Width)) / row.Length;
                double height = row.Max(child => child.DesiredSize.Height);
                double left = 0;
                foreach (var child in row)
                {
                    double width = child.DesiredSize.Width + extra;
                    child.Arrange(new Rect(left, top, width, height));
                    left += width;
                }
                top += height;
            }
            return finalSize;
        }

        private IEnumerable<UIElement[]> CompactRows(double width)
        {
            var row = new List<UIElement>();
            double used = 0;
            foreach (UIElement child in Children)
            {
                if (child.Visibility == Visibility.Collapsed) continue;
                if (row.Count > 0 && used + child.DesiredSize.Width > width)
                {
                    yield return row.ToArray();
                    row.Clear();
                    used = 0;
                }
                row.Add(child);
                used += child.DesiredSize.Width;
            }
            if (row.Count > 0) yield return row.ToArray();
        }
    }

    public partial class AccountStatementView : UserControl
    {
        internal ComboBox Branch { get; }
        private readonly InputField branchField;
        private CheckBox includeAccountTree;
        internal event EventHandler IncludeAccountTreeChanged;
        internal bool IncludeAccountTree => includeAccountTree?.IsChecked != false;
        public CheckBox IncludeAccountTreeOption => includeAccountTree;

        public AccountStatementView()
        {
            using (FormOpeningTiming.Measure("Account statement XAML")) InitializeComponent();
            Branch = new ComboBox { Name = "cmbBranch1", Style = (System.Windows.Style)FindResource("StatementChoice") };
            System.Windows.Automation.AutomationProperties.SetName(Branch, "الفرع");
            branchField = new InputField { Content = Branch };
            PositionBranch(false);
            treeVew.SetBinding(FontFamilyProperty, new Binding("FontFamily") { Source = this });
            treeVew.SetBinding(FontSizeProperty, new Binding("FontSize") { Source = this });
            treeVew.SetBinding(ForegroundProperty, new Binding("Foreground") { Source = this });
            superTabControl1.ApplyTemplate();
            includeAccountTree = (CheckBox)superTabControl1.Template.FindName("IncludeAccountTree", superTabControl1);
        }

        private void IncludeAccountTree_Changed(object sender, RoutedEventArgs args)
        {
            if (includeAccountTree != null) IncludeAccountTreeChanged?.Invoke(this, EventArgs.Empty);
        }

        internal void SetIncludeAccountTree(bool include)
        {
            includeAccountTree.IsChecked = include;
        }

        internal void PositionTree(Grid detachedHost, bool include)
        {
            if (treeVew.Parent is Panel previous) previous.Children.Remove(treeVew);
            FiltersColumn.Width = new GridLength(include ? 65 : 1, GridUnitType.Star);
            TreeGap.Width = new GridLength(include ? 5 : 0);
            TreeColumn.Width = include ? new GridLength(35, GridUnitType.Star) : new GridLength(0);
            treeVew.VerticalAlignment = include ? VerticalAlignment.Top : VerticalAlignment.Stretch;
            if (include)
            {
                treeVew.SetBinding(HeightProperty, new Binding("ActualHeight") { Source = superTabControl1 });
                treeVew.ClearValue(LayoutTransformProperty);
                Grid.SetColumn(treeVew, 2);
                FieldsLayout.Children.Add(treeVew);
            }
            else
            {
                treeVew.ClearValue(HeightProperty);
                Grid.SetColumn(treeVew, 0);
                detachedHost.Children.Add(treeVew);
            }
        }

        internal void PositionBranch(bool single)
        {
            Branch.FlowDirection = single ? FlowDirection.LeftToRight : FlowDirection.RightToLeft;
            if (single)
            {
                AllBranch.Content = null;
                SingleBranch.Content = branchField;
            }
            else
            {
                SingleBranch.Content = null;
                AllBranch.Content = branchField;
            }
        }
    }

    internal sealed class StatementAccountNode : INotifyPropertyChanged
    {
        private bool isChecked = true;
        private bool expanded;
        private StatementAccountNode parent;

        public string Text { get; }
        public bool IsMainAccount { get; }
        public bool IsRoot => parent == null;
        public bool IsLastSibling { get; private set; }
        internal string Id { get; }
        public List<StatementAccountNode> Children { get; } = new List<StatementAccountNode>();
        public event PropertyChangedEventHandler PropertyChanged;

        public bool Expanded
        {
            get => expanded;
            set
            {
                if (expanded == value) return;
                expanded = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Expanded)));
            }
        }

        public bool Checked
        {
            get => isChecked;
            set
            {
                SetChecked(value);
                foreach (var child in Children) child.Checked = value;
                for (var ancestor = parent; value && ancestor != null; ancestor = ancestor.parent)
                    ancestor.SetChecked(true);
            }
        }

        private void SetChecked(bool value)
        {
            if (isChecked == value) return;
            isChecked = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Checked)));
        }

        private StatementAccountNode(string text, string id, bool isMainAccount)
        {
            Text = text;
            Id = id;
            IsMainAccount = isMainAccount;
        }

        internal static StatementAccountNode Build(DataTable accounts)
        {
            var root = new StatementAccountNode("شجرة الحسابات", "0", true) { Expanded = true, IsLastSibling = true };
            if (!accounts.Columns.Contains("fatherID")) return root;
            var children = accounts.AsEnumerable().ToLookup(row => Convert.ToString(row["fatherID"]));
            var visited = new HashSet<string>(StringComparer.Ordinal);
            foreach (var row in accounts.Select("fatherNumber='0' and accountNumber<>'0'"))
                root.Add(row, children, visited);
            root.MarkLastChild();
            return root;
        }

        private void Add(DataRow row, ILookup<string, DataRow> children, HashSet<string> ancestors)
        {
            string id = Convert.ToString(row["id"]);
            if (!ancestors.Add(id)) return;
            bool isMainAccount = Convert.ToString(row["accounttype"]).Trim() == "رئيسي";
            var node = new StatementAccountNode(row["accountNumber"] + " - " + row["accountName"], id, isMainAccount) { parent = this };
            Children.Add(node);
            if (isMainAccount)
            {
                foreach (var next in children[id]) node.Add(next, children, ancestors);
                node.MarkLastChild();
            }
            ancestors.Remove(id);
        }

        private void MarkLastChild()
        {
            if (Children.Count > 0) Children[Children.Count - 1].IsLastSibling = true;
        }

        internal IEnumerable<string> CheckedLeaves()
        {
            foreach (var child in Children)
            {
                if (child.Children.Count == 0 && child.Checked) yield return child.Id;
                foreach (string id in child.CheckedLeaves()) yield return id;
            }
        }
    }
}
