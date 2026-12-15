using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Forms.Integration;
using Forms = System.Windows.Forms;

namespace dataAcess.Presentation
{
    internal static class DefaultFormAction
    {
        internal static void Attach(Forms.Form form)
        {
            foreach (var host in Controls(form).OfType<ElementHost>())
            {
                if (host.Child == null) continue;
                host.Child.PreviewKeyDown += (sender, args) =>
                {
                    if (args.Key != Key.Enter || Keyboard.Modifiers != ModifierKeys.None) return;
                    if (TryInvoke(form, args.IsRepeat)) args.Handled = true;
                };
            }
            Configure(form);
        }

        private static IEnumerable<Forms.Control> Controls(Forms.Control parent)
        {
            foreach (Forms.Control child in parent.Controls)
            {
                if (child is Forms.Form) continue;
                yield return child;
                foreach (var nested in Controls(child)) yield return nested;
            }
        }

        private static IEnumerable<DependencyObject> Elements(DependencyObject root)
        {
            yield return root;
            if (!(root is Visual) && !(root is System.Windows.Media.Media3D.Visual3D)) yield break;
            for (int index = 0; index < VisualTreeHelper.GetChildrenCount(root); index++)
                foreach (var child in Elements(VisualTreeHelper.GetChild(root, index))) yield return child;
        }

        private static List<DependencyObject> WpfElements(Forms.Form form) => Controls(form).OfType<ElementHost>()
            .Where(host => host.Visible && host.Child != null).SelectMany(host => Elements(host.Child)).ToList();

        private static bool Presented(Forms.Control control)
        {
            if (control.Visible) return true;
            for (var parent = control.Parent; parent != null; parent = parent.Parent)
                if (parent is Forms.TabPage page)
                    return page.Parent is Forms.TabControl tabs && tabs.Visible && tabs.TabPages.Contains(page);
            return false;
        }

        private static IEnumerable<Forms.Control> NativeControls(Forms.Form form, List<DependencyObject> elements) =>
            Controls(form).Concat(elements.OfType<WindowsFormsHost>().Where(host => host.IsVisible && host.Child != null)
                .SelectMany(host => new[] { host.Child }.Concat(Controls(host.Child)))).Distinct();

        private static bool EditableGrid(Forms.Form form, List<DependencyObject> elements) =>
            NativeControls(form, elements).OfType<Forms.DataGridView>().Any(grid => Presented(grid) && !grid.ReadOnly &&
                grid.EditMode != Forms.DataGridViewEditMode.EditProgrammatically &&
                grid.Columns.Cast<Forms.DataGridViewColumn>().Any(column => column.Visible && !column.ReadOnly)) ||
            elements.OfType<DataGrid>().Any(grid => grid.IsVisible && !grid.IsReadOnly &&
                grid.Columns.Any(column => column.Visibility == Visibility.Visible && !column.IsReadOnly));

        internal static void Configure(Forms.Form form)
        {
            var elements = WpfElements(form);
            if (EditableGrid(form, elements))
            {
                form.AcceptButton = null;
                foreach (var button in elements.OfType<Button>()) button.IsDefault = false;
                return;
            }
            var selected = Select(form, elements);
            if (selected is Forms.IButtonControl native) form.AcceptButton = native;
        }

        private static string Caption(object button)
        {
            string text = button is Forms.Control native ? native.Text : Convert.ToString(((Button)button).Content);
            return text.Replace("&", "").Replace("ـ", "").Replace("أ", "ا").Replace("إ", "ا").Trim();
        }

        private static int Priority(object button)
        {
            if (button is RecordButton record && record.Action.HasValue)
            {
                if (record.Action == RecordAction.Save) return 3;
                if (record.Action == RecordAction.Add) return 2;
                return record.Action == RecordAction.Refresh ? 1 : 0;
            }
            string text = Caption(button);
            if (text.StartsWith("حفظ", StringComparison.Ordinal)) return 3;
            if (text.StartsWith("اضافة", StringComparison.Ordinal)) return 2;
            if (text.StartsWith("تحديث", StringComparison.Ordinal) || text.StartsWith("عرض", StringComparison.Ordinal) ||
                text.StartsWith("اظهار", StringComparison.Ordinal) || text.StartsWith("جلب", StringComparison.Ordinal)) return 1;
            return 0;
        }

        private static object Select(Forms.Form form, List<DependencyObject> elements)
        {
            var candidates = Controls(form).Where(control => control.Visible && control is Forms.IButtonControl).Cast<object>()
                .Concat(elements.OfType<Button>().Where(button => button.IsVisible)).ToList();
            int priority = candidates.Select(Priority).DefaultIfEmpty(0).Max();
            if (priority == 0) return null;
            if (form.AcceptButton != null && candidates.Contains(form.AcceptButton) && Priority(form.AcceptButton) == priority)
                return form.AcceptButton;
            return candidates.FirstOrDefault(candidate => Priority(candidate) == priority && candidate is Button button && button.IsDefault)
                ?? candidates.First(candidate => Priority(candidate) == priority);
        }

        internal static bool TryInvoke(Forms.Form form, bool repeat)
        {
            var elements = WpfElements(form);
            if (EditableGrid(form, elements))
            {
                form.AcceptButton = null;
                foreach (var button in elements.OfType<Button>()) button.IsDefault = false;
                return NativeControls(form, elements).Any(control => control is Forms.IButtonControl && control.ContainsFocus && Priority(control) > 0) ||
                    elements.OfType<Button>().Any(button => button.IsKeyboardFocusWithin && Priority(button) > 0);
            }
            var action = Select(form, elements);
            if (action == null) return false;
            if (repeat) return true;
            if (action is Button wpf)
            {
                if (!wpf.IsEnabled) return true;
                var focused = Keyboard.FocusedElement as DependencyObject;
                while (focused != null)
                {
                    if (focused is DateSelector date && !date.TryCommit()) return true;
                    focused = focused is Visual ? VisualTreeHelper.GetParent(focused) : LogicalTreeHelper.GetParent(focused);
                }
                wpf.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            }
            else if (action is Forms.Control native && native.Enabled)
            {
                form.AcceptButton = (Forms.IButtonControl)action;
                ((Forms.IButtonControl)action).PerformClick();
            }
            return true;
        }
    }
}
