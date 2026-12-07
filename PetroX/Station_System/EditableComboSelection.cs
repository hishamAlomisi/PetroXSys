using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Station_System
{
    internal sealed class EditableComboSelection : NativeWindow
    {
        private const int EmSetSel = 0x00B1;
        private static readonly object WatchedContainer = new object();
        private static readonly ConditionalWeakTable<Control, object> watched = new ConditionalWeakTable<Control, object>();

        internal static void AttachTree(Control control)
        {
            if (control != null && !control.IsDisposed && !control.Disposing)
                watched.GetValue(control, Watch);
        }

        private static object Watch(Control control)
        {
            if (control is TextBox number)
            {
                NumericEditorDisplay.Attach(number);
                NativeAmountEditors.Attach(number);
            }
            if (control is DataGridView grid)
            {
                NativeAmountEditors.AttachGrid(grid);
                grid.EditingControlShowing += (sender, args) =>
                {
                    if (args.Control is DataGridViewTextBoxEditingControl editor) NumericEditorDisplay.AttachGrid(editor, grid);
                };
            }
            if (control is ComboBox combo) return new EditableComboSelection(combo);
            control.ControlAdded += (sender, args) => AttachTree(args.Control);
            if (control.HasChildren)
                foreach (Control child in control.Controls.Cast<Control>().ToArray()) AttachTree(child);
            return WatchedContainer;
        }

        private EditableComboSelection(ComboBox combo)
        {
            void UseSuggestions()
            {
                RecordAccountSuggestions.Attach(combo, "");
                if (RecordAccountSuggestions.HasPopup(combo) && combo.AutoCompleteMode != AutoCompleteMode.None)
                {
                    combo.AutoCompleteMode = AutoCompleteMode.None;
                    return;
                }
                if (combo.DropDownStyle != ComboBoxStyle.DropDownList &&
                    (combo.AutoCompleteMode == AutoCompleteMode.Append || combo.AutoCompleteMode == AutoCompleteMode.SuggestAppend))
                    combo.AutoCompleteMode = AutoCompleteMode.Suggest;
            }
            UseSuggestions();
            combo.Enter += (sender, args) => UseSuggestions();
            combo.DataSourceChanged += (sender, args) => UseSuggestions();
            combo.DisplayMemberChanged += (sender, args) => UseSuggestions();
            combo.HandleCreated += (sender, args) => AttachEditor(combo);
            if (combo.IsHandleCreated) AttachEditor(combo);
        }

        private void AttachEditor(ComboBox combo)
        {
            if (combo.DropDownStyle == ComboBoxStyle.DropDownList) return;
            IntPtr edit = PetroXCompactFields.GetComboEditHandle(combo);
            if (edit == IntPtr.Zero || edit == Handle) return;
            if (Handle != IntPtr.Zero) ReleaseHandle();
            AssignHandle(edit);
            // A pre-populated editor may already have received the native selection before the form loaded.
            if (!combo.ContainsFocus && combo.SelectionLength > 0 && combo.SelectionLength == combo.Text.Length)
                combo.Select(combo.Text.Length, 0);
        }

        protected override void WndProc(ref Message message)
        {
            // Windows selects [0, INT_MAX] when it focuses, lays out or commits an editable combo.
            // The edit control handles mouse and keyboard selections itself (Ctrl+A uses [0, -1]).
            if (message.Msg == EmSetSel && message.WParam == IntPtr.Zero && message.LParam == (IntPtr)int.MaxValue)
            {
                // A focus/commit select-all may follow a native text replacement. Leaving the
                // native selection untouched here leaves its caret at zero on RTL editors.
                var length = Message.Create(Handle, 0x000E, IntPtr.Zero, IntPtr.Zero);
                base.WndProc(ref length);
                message.WParam = message.LParam = length.Result;
            }
            base.WndProc(ref message);
        }
    }
}
