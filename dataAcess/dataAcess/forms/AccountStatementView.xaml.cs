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
        public bool KeepSingleRow { get; set; }

        protected override Size MeasureOverride(Size constraint)
        {
            var visible = Children.Cast<UIElement>().Where(child => child.Visibility != Visibility.Collapsed).ToArray();
            foreach (UIElement child in visible) child.Measure(new Size(double.PositiveInfinity, constraint.Height));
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
    }

    public sealed class StatementActionRows : Panel
    {
        public static readonly DependencyProperty GapProperty = DependencyProperty.Register(nameof(Gap), typeof(double),
            typeof(StatementActionRows), new FrameworkPropertyMetadata(4d, FrameworkPropertyMetadataOptions.AffectsMeasure));
        public double Gap { get => (double)GetValue(GapProperty); set => SetValue(GapProperty, value); }

        protected override Size MeasureOverride(Size availableSize)
        {
            foreach (UIElement child in InternalChildren) child.Measure(new Size(double.PositiveInfinity, availableSize.Height));
            var (rows, widths) = MeasureRows(availableSize.Width);
            double width = widths.Select(row => ActionColumns.Width(row, Gap)).DefaultIfEmpty(0).Max();
            return new Size(width, rows.Length * ButtonHeight(rows) + Math.Max(0, rows.Length - 1) * Gap);
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            var (rows, widths) = MeasureRows(finalSize.Width);
            bool balance = rows.Length != 2 || rows[0].Length != rows[1].Length;
            double height = ButtonHeight(rows);
            double top = 0;
            for (int row = 0; row < rows.Length; row++)
            {
                double[] sizes = ActionColumns.Distribute(widths[row], finalSize.Width, Gap, balance);
                double left = 0;
                for (int index = 0; index < sizes.Length; index++)
                {
                    rows[row][index].Arrange(new Rect(left, top, sizes[index], height));
                    left += sizes[index] + Gap;
                }
                top += height + Gap;
            }
            return finalSize;
        }

        private static double ButtonHeight(UIElement[][] rows) => rows.SelectMany(row => row)
            .Select(button => button.DesiredSize.Height).DefaultIfEmpty(0).Max();

        private static double[][] Widths(UIElement[][] rows) => rows.Select(row => row.Select(button => button.DesiredSize.Width).ToArray()).ToArray();

        private (UIElement[][] Rows, double[][] Widths) MeasureRows(double availableWidth)
        {
            var rows = InternalChildren.Cast<UIElement>().Where(child => child.Visibility != Visibility.Collapsed)
                .GroupBy(Grid.GetRow).OrderBy(group => group.Key).Select(group => group.ToArray()).ToArray();
            double[][] widths = ActionColumns.Match(Widths(rows));
            if (widths.All(row => ActionColumns.Width(row, Gap) <= availableWidth)) return (rows, widths);

            var wrapped = rows.SelectMany(row => Wrap(row, availableWidth)).ToArray();
            return (wrapped, Widths(wrapped));
        }

        private IEnumerable<UIElement[]> Wrap(UIElement[] buttons, double width)
        {
            var row = new List<UIElement>();
            double used = 0;
            foreach (UIElement child in buttons)
            {
                if (row.Count > 0 && used + Gap + child.DesiredSize.Width > width)
                {
                    yield return row.ToArray();
                    row.Clear();
                    used = 0;
                }
                if (row.Count > 0) used += Gap;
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
            Branch = new ComboBox { Name = "cmbBranch1", IsEnabled = false, IsTabStop = false, Style = (System.Windows.Style)FindResource("StatementChoice") };
            System.Windows.Automation.AutomationProperties.SetName(Branch, "الفرع");
            branchField = new InputField { Content = Branch };
            PositionBranch(false);
            treeVew.SetBinding(FontFamilyProperty, new Binding("FontFamily") { Source = this });
            treeVew.SetBinding(FontSizeProperty, new Binding("FontSize") { Source = this });
            treeVew.SetBinding(ForegroundProperty, new Binding("Foreground") { Source = this });
            superTabControl1.ApplyTemplate();
            includeAccountTree = (CheckBox)superTabControl1.Template.FindName("IncludeAccountTree", superTabControl1);
        }

        public void MeasureActionColumns()
        {
            SingleActions.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            SingleDetailsColumn.MinWidth = Math.Ceiling(SingleActions.DesiredSize.Width);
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

        internal bool CheckLeaf(string id)
        {
            if (Id != id || IsMainAccount) return Children.Any(child => child.CheckLeaf(id));
            Checked = true;
            return true;
        }

        internal void RestoreChoices(StatementAccountNode previous)
        {
            var states = new Dictionary<string, (bool Checked, bool Expanded)>();
            void Remember(StatementAccountNode node)
            {
                states[node.Id] = (node.Checked, node.Expanded);
                foreach (var child in node.Children) Remember(child);
            }
            void Restore(StatementAccountNode node)
            {
                if (states.TryGetValue(node.Id, out var state))
                {
                    node.isChecked = state.Checked;
                    node.expanded = state.Expanded;
                }
                else if (node.parent != null) node.isChecked = node.parent.Checked;
                foreach (var child in node.Children) Restore(child);
            }
            Remember(previous);
            Restore(this);
        }
    }
}
