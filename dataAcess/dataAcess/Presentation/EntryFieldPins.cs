using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Forms = System.Windows.Forms;

namespace dataAcess.Presentation
{
    // Pins belong to the open form. Snapshot at the start of a reset so edits, including
    // clearing an editable account manually, are always reflected in the next operation.
    public static class EntryFieldPins
    {
        private sealed class Fields
        {
            internal readonly Dictionary<object, Func<Action>> Editors = new Dictionary<object, Func<Action>>();
            internal bool RestoringOrResetting;
        }

        private static readonly ConditionalWeakTable<object, Fields> pages = new ConditionalWeakTable<object, Fields>();

        public static void SetPinned(object page, object editor, bool pinned, Func<Action> capture)
        {
            if (page == null) return;
            if (pinned) pages.GetOrCreateValue(page).Editors[editor] = capture;
            else if (pages.TryGetValue(page, out var fields)) fields.Editors.Remove(editor);
        }

        public static void ReleaseForTabClose(Forms.Form form)
        {
            if (!(form is IRecordPageHost host) || host.Page == null || !pages.TryGetValue(host.Page, out var fields)) return;
            foreach (var field in fields.Editors.Keys.OfType<InputField>().ToArray()) field.IsPinned = false;
        }

        public static IDisposable Preserve(Forms.Form form)
        {
            object owner = (form as IRecordPageHost)?.Page ?? (object)form;
            if (owner == null || !pages.TryGetValue(owner, out var fields) || fields.Editors.Count == 0 || fields.RestoringOrResetting) return null;
            var snapshot = fields.Editors.Select(entry => new { entry.Key, Restore = entry.Value() }).ToArray();
            fields.RestoringOrResetting = true;
            return new ResetScope(() => {
                try
                {
                    if (!form.IsDisposed)
                        foreach (var field in snapshot)
                            if (fields.Editors.ContainsKey(field.Key)) field.Restore();
                }
                finally { fields.RestoringOrResetting = false; }
            });
        }

        private sealed class ResetScope : IDisposable
        {
            private readonly Action restore;
            public ResetScope(Action restore) { this.restore = restore; }
            public void Dispose() => restore();
        }
    }
}
