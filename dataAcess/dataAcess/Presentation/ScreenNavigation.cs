using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Forms = System.Windows.Forms;

namespace dataAcess.Presentation
{
    public sealed class NavigationField
    {
        public object Editor { get; }
        public string Key { get; }
        public string Caption { get; }
        public bool IsField { get; }
        public Func<bool> Available { get; }
        public Func<bool> Focused { get; }
        public Func<bool> Focus { get; }
        public Func<bool, bool> CanLeave { get; }

        public NavigationField(object editor, string key, string caption, bool isField,
            Func<bool> available, Func<bool> focused, Func<bool> focus, Func<bool, bool> canLeave = null)
        {
            Editor = editor; Key = StableKey(key); Caption = caption; IsField = isField;
            Available = available; Focused = focused; Focus = focus; CanLeave = canLeave;
        }

        private static string StableKey(string key)
        {
            if (string.IsNullOrWhiteSpace(key)) throw new ArgumentException("معرّف الحقل مطلوب.", nameof(key));
            if (key.Length <= 240) return key;
            using (var hash = System.Security.Cryptography.SHA256.Create())
                return key.Substring(0, 170) + ":" + BitConverter.ToString(hash.ComputeHash(System.Text.Encoding.UTF8.GetBytes(key))).Replace("-", "");
        }
    }

    public static class ScreenNavigation
    {
        private sealed class NativeFilter : Forms.IMessageFilter
        {
            internal Forms.Form Form;
            public bool PreFilterMessage(ref Forms.Message message)
            {
                return message.Msg == 0x100 && (Forms.Keys)message.WParam == Forms.Keys.Tab && Form.ContainsFocus &&
                    (Forms.Control.ModifierKeys & (Forms.Keys.Control | Forms.Keys.Alt)) == Forms.Keys.None &&
                    Forms.Control.FromChildHandle(message.HWnd)?.FindForm() == Form &&
                    MoveNative(Form, (Forms.Control.ModifierKeys & Forms.Keys.Shift) != 0);
            }
        }

        private sealed class State
        {
            internal Forms.Form Form;
            internal Func<IReadOnlyList<NavigationField>> Collect;
            internal Func<string[]> Read;
            internal Action<string[]> Write;
            internal volatile string[] Order = Array.Empty<string>();
            internal string ReadError;
            internal Task Loading;
        }

        private static readonly ConditionalWeakTable<object, State> states = new ConditionalWeakTable<object, State>();

        public static void Install(Forms.Form form, Func<IReadOnlyList<NavigationField>> collect, IEnumerable<Forms.Control> roots)
        {
            string key = form.GetType().FullName;
            Install(form, collect, roots, () => ScreenNavigationStore.Load(key), order => ScreenNavigationStore.Save(key, order));
        }

        internal static void Install(Forms.Form form, Func<IReadOnlyList<NavigationField>> collect, IEnumerable<Forms.Control> roots,
            Func<string[]> read, Action<string[]> write)
        {
            if (form == null || form.IsDisposed || states.TryGetValue(form, out _)) return;
            var state = new State { Form = form, Collect = collect, Read = read, Write = write };
            var targets = collect();
            if (!targets.Any(target => target.IsField)) return;
            states.Add(form, state);
            if (!(form is BaseForm))
            {
                var filter = new NativeFilter { Form = form };
                Forms.Application.AddMessageFilter(filter);
                form.Disposed += (sender, args) => Forms.Application.RemoveMessageFilter(filter);
            }
            foreach (var root in roots.Distinct()) InstallNativeMenu(root, state);
            foreach (var host in NativeDescendants(form).OfType<System.Windows.Forms.Integration.ElementHost>())
            {
                if (host.Child == null) continue;
                var pages = WpfScreenNavigation.Pages(host.Child).ToArray();
                foreach (var page in pages)
                {
                    states.Remove(page); states.Add(page, state);
                    InstallWpfMenu(page.NavigationContextHost, state);
                }
                if (pages.Length == 0)
                {
                    if (host.Child is FrameworkElement root) InstallWpfMenu(root, state);
                    host.Child.KeyDown += (sender, args) =>
                    {
                        if (!args.Handled && args.Key == Key.Tab && (Keyboard.Modifiers & ~ModifierKeys.Shift) == 0 &&
                            Move(form, (Keyboard.Modifiers & ModifierKeys.Shift) != 0)) args.Handled = true;
                    };
                }
            }
            state.Loading = Load(state);
        }

        private static Task Load(State state) => Task.Run(() =>
        {
            try { state.Order = state.Read() ?? Array.Empty<string>(); state.ReadError = null; }
            catch (Exception exception) { state.ReadError = exception.Message; }
        });

        private static IEnumerable<Forms.Control> NativeDescendants(Forms.Control parent)
        {
            foreach (Forms.Control child in parent.Controls)
            {
                if (child is Forms.Form || child is Forms.DataGridView) continue;
                yield return child;
                if (!(child is System.Windows.Forms.Integration.ElementHost))
                    foreach (var nested in NativeDescendants(child)) yield return nested;
            }
        }

        private static void InstallNativeMenu(Forms.Control root, State state)
        {
            var menu = root.ContextMenuStrip;
            if (menu?.Items["screenNavigationOrder"] != null) return;
            if (menu == null)
            {
                menu = new Forms.ContextMenuStrip { RightToLeft = Forms.RightToLeft.Yes };
                root.ContextMenuStrip = menu;
                state.Form.Disposed += (sender, args) => menu.Dispose();
            }
            else if (menu.Items.Count > 0) menu.Items.Add(new Forms.ToolStripSeparator());
            var edit = new Forms.ToolStripMenuItem("ترتيب التنقل") { Name = "screenNavigationOrder" };
            var reset = new Forms.ToolStripMenuItem("استعادة الترتيب الافتراضي") { Name = "screenNavigationDefault" };
            edit.Click += async (sender, args) => await Edit(state, false);
            reset.Click += async (sender, args) => await Edit(state, true);
            menu.Items.Add(edit); menu.Items.Add(reset);
        }

        private static void InstallWpfMenu(FrameworkElement root, State state)
        {
            var menu = root.ContextMenu;
            if (menu != null && menu.Items.OfType<MenuItem>().Any(item => item.Name == "screenNavigationOrder")) return;
            if (menu == null) root.ContextMenu = menu = new ContextMenu { FlowDirection = FlowDirection.RightToLeft };
            else if (menu.Items.Count > 0) menu.Items.Add(new Separator());
            var edit = new MenuItem { Header = "ترتيب التنقل", Name = "screenNavigationOrder" };
            var reset = new MenuItem { Header = "استعادة الترتيب الافتراضي", Name = "screenNavigationDefault" };
            edit.Click += async (sender, args) => await Edit(state, false);
            reset.Click += async (sender, args) => await Edit(state, true);
            menu.Items.Add(edit); menu.Items.Add(reset);
        }

        public static IReadOnlyList<NavigationField> OrderedFields(IEnumerable<NavigationField> fields, IEnumerable<string> saved)
        {
            var available = fields.Where(field => field.IsField).ToList();
            var result = new List<NavigationField>();
            foreach (string key in saved ?? Array.Empty<string>())
            {
                var field = available.FirstOrDefault(item => string.Equals(item.Key, key, StringComparison.Ordinal));
                if (field == null) continue;
                result.Add(field); available.Remove(field);
            }
            result.AddRange(available);
            return result;
        }

        private static async Task Edit(State state, bool reset)
        {
            if (state.Form.IsDisposed) return;
            await state.Loading;
            if (state.ReadError != null) await Load(state);
            if (state.Form.IsDisposed) return;
            if (state.ReadError != null)
            {
                Forms.MessageBox.Show(state.Form, state.ReadError, "تعذر قراءة ترتيب التنقل", Forms.MessageBoxButtons.OK, Forms.MessageBoxIcon.Error);
                return;
            }
            var adoptedOrder = PresentationDefaults.NavigationOrder(state.Form.GetType().FullName);
            var defaults = OrderedFields(state.Collect(), adoptedOrder).ToArray();
            var ordered = OrderedFields(defaults, state.Order).ToArray();
            string[] saved = null;
            string title = string.IsNullOrWhiteSpace(state.Form.AccessibleName) ? state.Form.Text : state.Form.AccessibleName;
            using (var dialog = new ScreenNavigationDialog(title, defaults, ordered, order => { state.Write(order); saved = order; }, reset))
                if (dialog.ShowDialog(state.Form) == Forms.DialogResult.OK)
                    state.Order = saved != null && saved.Length > 0 ? saved : adoptedOrder;
        }

        public static bool Move(object owner, bool backwards)
            => Move(owner, backwards, false);

        public static bool MoveNative(Forms.Form owner, bool backwards)
            => Move(owner, backwards, true);

        private static bool Move(object owner, bool backwards, bool nativeOnly)
        {
            if (owner == null || !states.TryGetValue(owner, out var state) || state.Order.Length == 0) return false;
            var targets = state.Collect();
            var current = targets.FirstOrDefault(field => field.Focused());
            if (nativeOnly && current?.Editor is DependencyObject) return false;
            if (current?.CanLeave != null && !current.CanLeave(backwards)) return false;
            var order = OrderedFields(targets, state.Order).Concat(targets.Where(field => !field.IsField))
                .Where(field => field.Available()).ToArray();
            if (order.Length == 0) return false;
            int index = Array.FindIndex(order, field => ReferenceEquals(field.Editor, current?.Editor));
            int next = index < 0 ? (backwards ? order.Length - 1 : 0) : (index + (backwards ? -1 : 1) + order.Length) % order.Length;
            order[next].Focus();
            return true;
        }

        public static bool Start(object owner)
        {
            if (owner == null || !states.TryGetValue(owner, out var state) || state.Order.Length == 0) return false;
            var first = OrderedFields(state.Collect(), state.Order).FirstOrDefault(field => field.Available());
            return first != null && first.Focus();
        }
    }
}
