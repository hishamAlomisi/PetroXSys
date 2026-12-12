using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace dataAcess.Presentation
{
    public static class WpfScreenNavigation
    {
        private sealed class Target
        {
            internal NavigationField Field;
            internal int Priority, TabIndex;
            internal double Column, Top, Right;
        }

        public static IEnumerable<RecordPage> Pages(DependencyObject node)
        {
            if (node is RecordPage page) { yield return page; yield break; }
            foreach (var child in Children(node))
                foreach (var nested in Pages(child)) yield return nested;
        }

        private static IEnumerable<DependencyObject> Children(DependencyObject node)
        {
            if (node is ContentControl content && content.Content is DependencyObject value) { yield return value; yield break; }
            if (node is Decorator decorator) { if (decorator.Child != null) yield return decorator.Child; yield break; }
            foreach (var child in LogicalTreeHelper.GetChildren(node).OfType<DependencyObject>()) yield return child;
        }

        public static IReadOnlyList<NavigationField> Collect(FrameworkElement root, string scope)
        {
            var targets = new List<Target>();
            Collect(root, root, null, scope, false, 0, targets);
            return targets.OrderBy(target => target.Priority).ThenByDescending(target => target.Column)
                .ThenBy(target => target.Top).ThenByDescending(target => target.Right).ThenBy(target => target.TabIndex)
                .Select(target => target.Field).ToArray();
        }

        private static Rect Bounds(FrameworkElement element, FrameworkElement root)
        {
            if (ReferenceEquals(element, root)) return new Rect(element.RenderSize);
            try { return element.TransformToAncestor(root).TransformBounds(new Rect(element.RenderSize)); }
            catch (InvalidOperationException) { return new Rect(); }
        }

        private static double Column(FrameworkElement editor, FrameworkElement root)
        {
            double right = Bounds(editor, root).Right;
            for (DependencyObject child = editor; child != null && child != root;)
            {
                var parent = VisualTreeHelper.GetParent(child);
                if (parent is Grid grid && grid.ColumnDefinitions.Count > 1 && child is UIElement cell && Grid.GetColumnSpan(cell) < grid.ColumnDefinitions.Count)
                {
                    var column = grid.ColumnDefinitions[Grid.GetColumn(cell)];
                    right = Bounds(grid, root).Left + column.Offset + column.ActualWidth;
                }
                child = parent;
            }
            return right;
        }

        private static void Collect(DependencyObject node, FrameworkElement root, InputField field, string path, bool displayFilter, int priority, List<Target> targets)
        {
            if (node is UIElement visible && !visible.IsVisible) return;
            if (priority == 0 && root is RecordPage owner && ReferenceEquals(node, owner.Buttons)) return;
            if (node is RecordPage page)
            {
                string pagePath = path + "/" + (string.IsNullOrEmpty(page.Name) ? "record" : page.Name);
                if (page.Fields != null) Collect(page.Fields, page, null, pagePath, displayFilter, 0, targets);
                Collect(page.Buttons, page, null, pagePath, displayFilter, 1, targets);
                if (page.SidePanel != null) Collect(page.SidePanel, page, null, pagePath, displayFilter, 2, targets);
                Collect(page.CustomLedger ?? (FrameworkElement)page.Records, page, null, pagePath, displayFilter, 3, targets);
                return;
            }
            if (node is InputField input) field = input;
            displayFilter |= node is RecordFilter;
            if (node is FrameworkElement element)
            {
                bool atomicField = element is AccountEntry || element is DateSelector || element is TextBox || element is ComboBox || element is CheckBox || element is RadioButton;
                bool action = element is ButtonBase && !atomicField;
                bool grid = element is DataGrid;
                if (atomicField || action || grid)
                {
                    if (element is TextBox box && box.IsReadOnly) return;
                    bool composedEditor = element is AccountEntry || element is DateSelector || element is ComboBox { IsEditable: true };
                    if (!grid && !composedEditor && (!element.Focusable || !KeyboardNavigation.GetIsTabStop(element))) return;
                    string name = element.Name;
                    if (string.IsNullOrEmpty(name)) name = element.GetType().Name + targets.Count;
                    string caption = field?.Caption;
                    if (string.IsNullOrWhiteSpace(caption) && AutomationProperties.GetLabeledBy(element) is FrameworkElement label)
                        caption = label is TextBlock text ? text.Text : Convert.ToString((label as Label)?.Content);
                    if (string.IsNullOrWhiteSpace(caption) && element is ContentControl control) caption = Convert.ToString(control.Content);
                    if (string.IsNullOrWhiteSpace(caption)) caption = AutomationProperties.GetName(element);
                    if (string.IsNullOrWhiteSpace(caption)) caption = element is DateSelector ? "التاريخ" : name;
                    bool auxiliary = displayFilter || ScreenNavigation.IsDisplayFilter(element.Name, caption);
                    bool orderable = atomicField && !auxiliary && ScreenNavigation.HasArabicCaption(caption);
                    var bounds = Bounds(element, root);
                    var anchor = (FrameworkElement)field ?? element;
                    targets.Add(new Target
                    {
                        Field = new NavigationField(element, "wpf:" + path + "/" + name, caption, orderable,
                            () => element.IsVisible && element.IsEnabled && (!grid || element.Focusable && KeyboardNavigation.GetIsTabStop(element)),
                            () => element.IsKeyboardFocusWithin,
                            () => Focus(element), backwards => !(element is DataGrid ledger) || ledger.IsReadOnly),
                        Priority = auxiliary ? 5 : atomicField ? priority : action ? 4 : 6,
                        Column = atomicField && !auxiliary ? Column(anchor, root) : 0, Top = Bounds(anchor, root).Top, Right = bounds.Right,
                        TabIndex = KeyboardNavigation.GetTabIndex(element)
                    });
                    return;
                }
                if (!string.IsNullOrEmpty(element.Name)) path += "/" + element.Name;
            }
            foreach (var child in Children(node)) Collect(child, root, field, path, displayFilter, priority, targets);
        }

        private static bool Focus(FrameworkElement editor)
        {
            if (editor is AccountEntry account) return account.Editor.Focus();
            if (editor is DateSelector date)
            {
                date.ApplyTemplate();
                return (date.Template?.FindName("DateText", date) as UIElement)?.Focus() == true;
            }
            if (editor is ComboBox { IsEditable: true } choice)
            {
                choice.ApplyTemplate();
                if (choice.Template?.FindName("PART_EditableTextBox", choice) is TextBox input) return input.Focus();
            }
            return editor.Focus();
        }
    }
}
