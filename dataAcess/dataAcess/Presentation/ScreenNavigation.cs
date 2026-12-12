using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Forms.Integration;
using System.Windows.Media;
using System.Windows.Media.Media3D;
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
        internal object PrimaryEditor { get; }

        public NavigationField(object editor, string key, string caption, bool isField,
            Func<bool> available, Func<bool> focused, Func<bool> focus, Func<bool, bool> canLeave = null)
            : this(editor, key, caption, isField, available, focused, focus, canLeave, null)
        {
        }

        public NavigationField(object editor, string key, string caption, bool isField,
            Func<bool> available, Func<bool> focused, Func<bool> focus, Func<bool, bool> canLeave, object primaryEditor)
        {
            Editor = editor; Key = StableKey(key); Caption = caption; IsField = isField;
            Available = available; Focused = focused; Focus = focus; CanLeave = canLeave; PrimaryEditor = primaryEditor;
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
        public static bool HasArabicCaption(string caption) => caption?.Any(c => c >= '\u0621' && c <= '\u064a' && c != '\u0640') == true;

        public static bool IsDisplayFilter(string name, string caption)
        {
            switch ((name ?? "").Replace("_", "").ToLowerInvariant())
            {
                case "dtp2":
                case "dtp1":
                case "dtpto1":
                case "dtpshow":
                case "dtpsale":
                case "dtpsale2":
                case "dtpselected":
                case "dtpselected2":
                case "dtponeselected":
                case "dtponeselected2":
                case "showdate":
                case "filterdate":
                case "modecontrol":
                case "datecontrol":
                case "historyenddate":
                case "historymode":
                case "historydate":
                case "chkuser":
                case "chkwithmydata":
                case "useronly":
                    return true;
            }
            string label = (caption ?? "").Replace("ـ", "").Trim();
            return label.Contains("تاريخ العرض") || label.Contains("نوع العرض") || label.Contains("بيانات المستخدم");
        }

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
            states.Add(form, state);
            if (!(form is BaseForm))
            {
                var filter = new NativeFilter { Form = form };
                Forms.Application.AddMessageFilter(filter);
                form.Disposed += (sender, args) => Forms.Application.RemoveMessageFilter(filter);
            }
            var nativeControls = NativeDescendants(form).ToArray();
            var menu = new Forms.ContextMenuStrip { RightToLeft = Forms.RightToLeft.Yes };
            form.Disposed += (sender, args) => menu.Dispose();
            AddNativeCommands(menu, state);
            menu.Opening += (sender, args) =>
            {
                if (IsNativeGrid(menu.SourceControl) || IsNativeGrid(MouseTarget(form))) args.Cancel = true;
            };
            foreach (var control in new[] { form }.Concat(roots).Concat(nativeControls).Distinct())
            {
                if (IsNativeGrid(control)) continue;
                if (control.ContextMenuStrip == null) control.ContextMenuStrip = menu;
                else AddNativeCommands(control.ContextMenuStrip, state);
            }
            foreach (var host in nativeControls.OfType<ElementHost>())
            {
                if (!(host.Child is FrameworkElement root)) continue;
                var wpfMenu = root.ContextMenu ?? new ContextMenu
                    { FlowDirection = FlowDirection.RightToLeft, Placement = PlacementMode.MousePoint };
                AddWpfCommands(wpfMenu, state);
                root.AddHandler(UIElement.PreviewMouseRightButtonUpEvent, new MouseButtonEventHandler((sender, args) =>
                    OpenWpfMenu(root, wpfMenu, state, args)), true);
                var pages = WpfScreenNavigation.Pages(root).ToArray();
                foreach (var page in pages)
                {
                    states.Remove(page); states.Add(page, state);
                    var card = page.NavigationContextHost;
                    if (card.ContextMenu == null) card.ContextMenu = wpfMenu;
                    else AddWpfCommands(card.ContextMenu, state);
                }
                if (pages.Length == 0)
                {
                    root.KeyDown += (sender, args) =>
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

        private static Forms.Control MouseTarget(Forms.Form form)
        {
            var location = Forms.Control.MousePosition;
            if (!form.RectangleToScreen(form.ClientRectangle).Contains(location)) return null;
            Forms.Control current = form;
            while (true)
            {
                var child = current.GetChildAtPoint(current.PointToClient(location), Forms.GetChildAtPointSkip.Invisible);
                if (child == null) return current;
                current = child;
            }
        }

        private static bool IsNativeGrid(Forms.Control control)
        {
            for (; control != null; control = control.Parent)
                if (control is Forms.DataGridView) return true;
            return false;
        }

        private static void AddNativeCommands(Forms.ContextMenuStrip menu, State state)
        {
            if (menu.Items["screenNavigationOrder"] != null) return;
            if (menu.Items.Count > 0) menu.Items.Add(new Forms.ToolStripSeparator());
            var edit = new Forms.ToolStripMenuItem("ترتيب التنقل") { Name = "screenNavigationOrder" };
            var reset = new Forms.ToolStripMenuItem("استعادة الترتيب الافتراضي") { Name = "screenNavigationDefault" };
            edit.Click += async (sender, args) => await Edit(state, false);
            reset.Click += async (sender, args) => await Edit(state, true);
            menu.Items.Add(edit); menu.Items.Add(reset);
        }

        private static void OpenWpfMenu(FrameworkElement root, ContextMenu fallback, State state, MouseButtonEventArgs args)
        {
            ContextMenu nearest = null;
            FrameworkElement target = root;
            for (var node = args.OriginalSource as DependencyObject; node != null;)
            {
                if (node is DataGrid || node is WindowsFormsHost) return;
                if (nearest == null && node is FrameworkElement element && element.ContextMenu != null)
                {
                    nearest = element.ContextMenu;
                    target = element;
                }
                if (ReferenceEquals(node, root)) break;
                node = node is Visual || node is Visual3D ? VisualTreeHelper.GetParent(node) : LogicalTreeHelper.GetParent(node);
            }
            var menu = nearest ?? fallback;
            AddWpfCommands(menu, state);
            menu.PlacementTarget = target;
            menu.IsOpen = true;
            args.Handled = true;
        }

        private static void AddWpfCommands(ContextMenu menu, State state)
        {
            if (menu.Items.OfType<MenuItem>().Any(item => item.Name == "screenNavigationOrder")) return;
            if (menu.Items.Count > 0) menu.Items.Add(new Separator());
            var edit = new MenuItem { Header = "ترتيب التنقل", Name = "screenNavigationOrder" };
            var reset = new MenuItem { Header = "استعادة الترتيب الافتراضي", Name = "screenNavigationDefault" };
            edit.Click += async (sender, args) => await Edit(state, false);
            reset.Click += async (sender, args) => await Edit(state, true);
            menu.Items.Add(edit); menu.Items.Add(reset);
        }

        public static IReadOnlyList<NavigationField> OrderedFields(IEnumerable<NavigationField> fields, IEnumerable<string> saved)
        {
            var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var editors = new HashSet<object>();
            var available = fields.Where(field => field.IsField && keys.Add(field.Key) && editors.Add(field.Editor)).ToList();
            var result = new List<NavigationField>();
            foreach (string key in saved ?? Array.Empty<string>())
            {
                var field = available.FirstOrDefault(item => string.Equals(item.Key, key, StringComparison.OrdinalIgnoreCase));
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
                    state.Order = saved ?? adoptedOrder;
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
            var fields = OrderedFields(targets, state.Order);
            var primaries = new HashSet<object>(fields.Select(field => field.Editor));
            var companions = targets.Where(field => field.PrimaryEditor != null).ToLookup(field => field.PrimaryEditor);
            var order = fields.SelectMany(field => new[] { field }.Concat(companions[field.Editor]))
                .Concat(targets.Where(field => !field.IsField && (field.PrimaryEditor == null || !primaries.Contains(field.PrimaryEditor))))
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
