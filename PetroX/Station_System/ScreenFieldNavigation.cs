using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using System.Windows.Forms.Integration;
using dataAcess.Presentation;

namespace Station_System
{
    internal static class ScreenFieldNavigation
    {
        private static readonly ConditionalWeakTable<Form, object> watched = new ConditionalWeakTable<Form, object>();

        internal static void Watch(Form form)
        {
            if (watched.TryGetValue(form, out _)) return;
            watched.Add(form, new object());
            if (form.Visible) Install(form);
            else
            {
                EventHandler shown = null;
                shown = (sender, args) => { form.Shown -= shown; Install(form); };
                form.Shown += shown;
            }
        }

        internal static void Install(Form form)
        {
            if (form == null || form.IsDisposed || form is PL.frm_container || form is PL.frm_login || form is PL.frm_dashboard ||
                form is dataAcess.forms.frmFirstSettings || form.GetType().Name == "frmSplash" || form.GetType().Name == "ScreenNavigationDialog") return;
            if (form.GetType().Name == "frmShowReport" || form.GetType().Name == "frm_ShowReport" ||
                form.GetType().Name == "TankReportPrintPreview" || form.GetType().Name == "DailySalesPaymentReportDialog") return;
            if (form.GetType().Assembly != typeof(ScreenFieldNavigation).Assembly && form.GetType().Assembly != typeof(dataAcess.BaseForm).Assembly) return;
            var roots = RecordTabOrder.Describe(form).Any(field => field.IsField)
                ? RecordFormLayout.NavigationRoots(form) : Array.Empty<Control>();
            ScreenNavigation.Install(form, () => Collect(form), roots);
        }

        internal static IReadOnlyList<NavigationField> Collect(Form form)
        {
            var fields = RecordTabOrder.Describe(form).ToList();
            foreach (var host in Descendants(form).OfType<ElementHost>())
                if (host.Child is System.Windows.FrameworkElement root) fields.AddRange(WpfScreenNavigation.Collect(root, host.Name));
            return fields;
        }

        private static IEnumerable<Control> Descendants(Control root)
        {
            foreach (Control child in root.Controls)
            {
                if (child is Form || child is DataGridView) continue;
                yield return child;
                if (!(child is ElementHost)) foreach (var nested in Descendants(child)) yield return nested;
            }
        }

        internal static NavigationField Describe(Form form, Control editor, bool field, Func<bool, bool> canLeave)
        {
            var parents = new List<Control>();
            for (Control parent = editor.Parent; parent != null && parent != form; parent = parent.Parent) parents.Add(parent);
            string caption = parents.OfType<PetroXLabeledField>().FirstOrDefault()?.Caption;
            if (string.IsNullOrWhiteSpace(caption)) caption = editor.AccessibleName;
            if (string.IsNullOrWhiteSpace(caption) && (editor is ButtonBase || editor is DevComponents.DotNetBar.Controls.CheckBoxX)) caption = editor.Text;
            if (string.IsNullOrWhiteSpace(caption))
                caption = editor.Parent?.Controls.OfType<Label>().Where(label => Math.Abs(label.Top - editor.Top) < Math.Max(label.Height, editor.Height))
                    .OrderBy(label => Math.Abs(label.Right - editor.Left)).Select(label => label.Text).FirstOrDefault();
            if (string.IsNullOrWhiteSpace(caption)) caption = editor.Name;
            var tab = parents.FirstOrDefault(parent => parent is TabPage || parent is DevComponents.DotNetBar.SuperTabControlPanel);
            if (tab != null && !string.IsNullOrWhiteSpace(tab.Text)) caption = tab.Text + " / " + caption;
            string name = string.IsNullOrEmpty(editor.Name) ? editor.GetType().Name + "_" + editor.Parent?.Controls.GetChildIndex(editor) : editor.Name;
            if (string.IsNullOrEmpty(editor.Name) || form.Controls.Find(editor.Name, true).Length > 1)
                name = string.Join("/", parents.AsEnumerable().Reverse().Select(parent => parent.Name).Where(value => !string.IsNullOrEmpty(value))) + "/" + name;
            return new NavigationField(editor, "native:" + name, caption.Replace("&", "").Trim(), field,
                () => !editor.IsDisposed && editor.Visible && editor.Enabled && editor.CanSelect && (!(editor is DataGridView) || editor.TabStop),
                () => !editor.IsDisposed && (editor is TabControl || editor is DevComponents.DotNetBar.SuperTabControl ? editor.Focused : editor.ContainsFocus),
                () => { editor.Select(); return editor.ContainsFocus; }, canLeave);
        }
    }
}
