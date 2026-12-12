using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace dataAcess.Presentation
{
    public partial class RecordPage
    {
        private sealed class TabTarget
        {
            internal FrameworkElement Editor;
            internal int Priority;
            internal double Column, Row, Right;
        }

        private Rect BoundsOf(FrameworkElement element) =>
            element.TransformToAncestor(this).TransformBounds(new Rect(element.RenderSize));

        private void StartEntryFocus()
        {
            if (Fields == null || !Actions.IsKeyboardFocusWithin) return;
            if (ScreenNavigation.Start(this)) return;
            var targets = new List<TabTarget>();
            CollectTargets(Fields, null, 0, targets);
            var first = Ordered(targets).FirstOrDefault(t => t.Priority == 0);
            first?.Editor.Focus();
        }

        private static IOrderedEnumerable<TabTarget> Ordered(IEnumerable<TabTarget> targets) =>
            targets.OrderBy(t => t.Priority).ThenByDescending(t => t.Column).ThenBy(t => t.Row).ThenByDescending(t => t.Right);

        private void EntryTab(object sender, KeyEventArgs e)
        {
            if (e.Handled || e.Key != Key.Tab || (Keyboard.Modifiers & ~ModifierKeys.Shift) != 0 || Fields == null) return;
            if (ScreenNavigation.Move(this, (Keyboard.Modifiers & ModifierKeys.Shift) != 0)) { e.Handled = true; return; }
            var targets = new List<TabTarget>();
            CollectTargets(Fields, null, 0, targets);
            if (!targets.Any(t => t.Priority == 0)) return;
            CollectTargets(Actions, null, 1, targets);
            if (SidePanel != null) CollectTargets(SidePanel, null, 2, targets);
            CollectTargets(CustomLedger ?? (FrameworkElement)Records, null, 2, targets);
            var order = Ordered(targets).Select(t => t.Editor).ToList();
            int index = order.FindIndex(c => c.IsKeyboardFocusWithin);
            if (index >= 0 && order[index] is DataGrid grid && !grid.IsReadOnly) return;
            bool back = (Keyboard.Modifiers & ModifierKeys.Shift) != 0;
            int next = index < 0 ? (back ? order.Count - 1 : 0) :
                (index + (back ? -1 : 1) + order.Count) % order.Count;
            if (order[next].Focus()) e.Handled = true;
        }

        private void CollectTargets(DependencyObject node, InputField field, int priority, List<TabTarget> targets)
        {
            if (priority == 0 && ReferenceEquals(node, Actions)) return;
            if (node is UIElement element && (!element.IsVisible || !element.IsEnabled)) return;
            if (node is RecordFilter) priority = 2;
            if (node is InputField inputField) field = inputField;
            if (node is FrameworkElement editor)
            {
                bool input = editor is TextBox || editor is ComboBox || editor is CheckBox || editor is RadioButton;
                bool atomic = input || editor is ButtonBase || editor is DataGrid || editor is TabItem ||
                    editor is System.Windows.Forms.Integration.WindowsFormsHost;
                if (atomic)
                {
                    if (!editor.Focusable || !KeyboardNavigation.GetIsTabStop(editor) && !(editor is DataGrid && editor.IsKeyboardFocusWithin) || editor is TextBox box && box.IsReadOnly) return;
                    bool entry = input && priority == 0 && editor.Name != "UserOnly";
                    var bounds = BoundsOf(editor);
                    Rect row = field != null ? BoundsOf(field) : bounds;
                    targets.Add(new TabTarget { Editor = editor, Priority = entry ? 0 : priority == 1 ? 1 : 2,
                        Column = entry ? FieldColumn((FrameworkElement)field ?? editor) : 0, Row = row.Top, Right = bounds.Right });
                    return;
                }
            }
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(node); i++)
                CollectTargets(VisualTreeHelper.GetChild(node,i), field, priority, targets);
        }

        // The outer fields grid owns the column. Its first row can contain another grid
        // for two short editors (amount and currency, for example).
        private double FieldColumn(FrameworkElement field)
        {
            double right = BoundsOf(field).Right;
            for (DependencyObject child = field; child != Fields; )
            {
                var parent = VisualTreeHelper.GetParent(child);
                if (parent == null) break;
                if (parent is Grid grid && grid.ColumnDefinitions.Count > 1 && child is UIElement cell &&
                    Grid.GetColumnSpan(cell) < grid.ColumnDefinitions.Count)
                {
                    var column = grid.ColumnDefinitions[Grid.GetColumn(cell)];
                    right = grid.TransformToAncestor(this).TransformBounds(
                        new Rect(column.Offset, 0, column.ActualWidth, 1)).Right;
                }
                child = parent;
            }
            return right;
        }
    }
}
