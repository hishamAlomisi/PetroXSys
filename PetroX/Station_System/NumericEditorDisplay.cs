using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using dataAcess;

namespace Station_System
{
    // Legacy forms post Text directly. Keep the original amount available to these readers while
    // giving the native edit buffer (caret, selection and clipboard) the configured precision.
    internal sealed class NumericEditorDisplay : NativeWindow
    {
        private const int SetText = 0x000C, GetText = 0x000D, GetLength = 0x000E;
        private static readonly ConditionalWeakTable<TextBox, NumericEditorDisplay> editors = new ConditionalWeakTable<TextBox, NumericEditorDisplay>();
        private static readonly Regex OtherNumber = new Regex(
            "salar(y|ies)|commission|agent_comm|c_bay_sell|percent|ajoor|discount|(?:previous|current|last)read|راتب|الرواتب|عمولة|العمولات|نسبة|خصم|أجور|اجور",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        private readonly TextBox box;
        private readonly DataGridView grid;
        private readonly string caption;
        private string displayed, original, source;
        private bool presenting, editing;

        internal static void Attach(TextBox box, string caption = "")
        {
            if (box is PL.PurchaseNumberBox || box is DataGridViewTextBoxEditingControl || box.UseSystemPasswordChar || box.PasswordChar != '\0' ||
                (box.Multiline && (box.AcceptsReturn || Regex.IsMatch(box.Name + " " + caption,
                    "note|description|ملاحظ|الوصف|البيان", RegexOptions.IgnoreCase)))) return;
            editors.GetValue(box, editor => new NumericEditorDisplay(editor, null, caption));
        }

        internal static void AttachGrid(TextBox box, DataGridView grid)
        {
            editors.GetValue(box, editor => new NumericEditorDisplay(editor, grid));
        }

        private NumericEditorDisplay(TextBox editor, DataGridView owner = null, string label = "")
        {
            box = editor;
            grid = owner;
            caption = box.Name + " " + label;
            box.TextChanged += (s,e) => { if (editing && !presenting) { source = original = displayed = null; } };
            box.Leave += (s,e) =>
            {
                if (grid != null) return;
                if (source == null && Handle != IntPtr.Zero)
                {
                    string typed = NativeText();
                    if (decimal.TryParse(typed, NumberStyles.Number, CultureInfo.CurrentCulture, out var value) &&
                        typed != DisplayNumbers.Format(value, false)) Present(typed);
                }
            };
            box.HandleCreated += (s,e) => Connect();
            box.HandleDestroyed += (s,e) => Disconnect();
            if (box.IsHandleCreated) Connect();
        }

        private void Connect()
        {
            IntPtr window = box.Handle;
            if (Handle == window) return;
            Disconnect();
            string initial = box.Text;
            AssignHandle(window);
            DisplayNumbers.PlacesChanged += PrecisionChanged;
            if (!string.IsNullOrEmpty(initial)) Present(initial);
        }

        private void Disconnect()
        {
            DisplayNumbers.PlacesChanged -= PrecisionChanged;
            if (Handle != IntPtr.Zero) ReleaseHandle();
        }

        private void PrecisionChanged(object sender, EventArgs args)
        {
            if (source != null && NativeText() == displayed) Present(source);
        }

        private string NativeText()
        {
            var length = Message.Create(Handle, GetLength, IntPtr.Zero, IntPtr.Zero);
            base.WndProc(ref length);
            int capacity = checked(length.Result.ToInt32() + 1);
            IntPtr buffer = Marshal.AllocHGlobal(capacity * sizeof(char));
            try
            {
                var get = Message.Create(Handle, GetText, (IntPtr)capacity, buffer);
                base.WndProc(ref get);
                return Marshal.PtrToStringUni(buffer, get.Result.ToInt32());
            }
            finally { Marshal.FreeHGlobal(buffer); }
        }

        private bool Present(string text)
        {
            source = original = displayed = null;
            if (grid != null)
            {
                var column = grid.CurrentCell?.OwningColumn;
                if (column == null) return false;
                displayed = DisplayNumbers.EditorText(text, column.HeaderText + " " + column.DataPropertyName + " " + column.Name);
                if (displayed == null) return false;
                source = original = text;
                return PresentNative();
            }
            bool projected = DisplayNumbers.IsProjectedDecimal(text);
            if (!DisplayNumbers.IsQuantity(caption) && !OtherNumber.IsMatch(caption) && DisplayNumbers.EditorText(text, caption) == null) return false;
            var culture = projected ? CultureInfo.InvariantCulture : CultureInfo.CurrentCulture;
            if (!decimal.TryParse(text, NumberStyles.Number | NumberStyles.AllowExponent, culture, out var value)) return false;
            displayed = DisplayNumbers.Format(value, false);
            // Unmodified amounts retain all significant digits. Insignificant zeroes never reach a reader.
            source = text;
            original = projected
                ? text.TrimEnd('0').TrimEnd('.').Replace(".", CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator)
                : value.ToString("0.############################", CultureInfo.CurrentCulture);
            return PresentNative();
        }

        private bool PresentNative()
        {
            IntPtr buffer = Marshal.StringToHGlobalUni(displayed);
            bool previous = presenting;
            presenting = true;
            try
            {
                var set = Message.Create(Handle, SetText, IntPtr.Zero, buffer);
                base.WndProc(ref set);
            }
            finally { presenting = previous; Marshal.FreeHGlobal(buffer); }
            return true;
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == SetText && Present(m.LParam == IntPtr.Zero ? "" : Marshal.PtrToStringUni(m.LParam)))
            { m.Result = (IntPtr)1; return; }
            if ((m.Msg == GetText || m.Msg == GetLength) && original != null && original != displayed)
            {
                if (NativeText() != displayed) { source = original = displayed = null; }
                else
                {
                    if (m.Msg == GetLength) { m.Result = (IntPtr)original.Length; return; }
                    int capacity = m.WParam.ToInt32();
                    int count = Math.Min(original.Length, Math.Max(0, capacity - 1));
                    if (capacity > 0 && m.LParam != IntPtr.Zero)
                    {
                        Marshal.Copy(original.ToCharArray(), 0, m.LParam, count);
                        Marshal.WriteInt16(m.LParam, count * 2, 0);
                    }
                    m.Result = (IntPtr)count;
                    return;
                }
            }
            bool changesText = m.Msg == 0x0102 || m.Msg == 0x0100 || m.Msg == 0x0300 || m.Msg == 0x0302 ||
                m.Msg == 0x0303 || m.Msg == 0x0304 || m.Msg == 0x00C2 || m.Msg == 0x00C7 || m.Msg == 0x010F;
            if (!changesText) { base.WndProc(ref m); return; }
            bool previous = editing;
            editing = true;
            try { base.WndProc(ref m); }
            finally { editing = previous; }
        }
    }
}
