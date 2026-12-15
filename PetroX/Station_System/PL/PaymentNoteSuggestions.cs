using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Station_System.PL
{
    // Keep the text box as the grid's editing control throughout a suggestion choice.
    internal sealed class PaymentNoteSuggestions : ListBox, IMessageFilter
    {
        private readonly DataGridView grid;
        private readonly TextBox editor;
        private readonly DailySalesPaymentSuggestionContext context;
        private readonly DailySalesPaymentKind kind;
        private readonly decimal amount;
        internal string SuggestedPrefix { get; private set; }

        internal PaymentNoteSuggestions(DataGridView grid, TextBox editor, DailySalesPaymentSuggestionContext context,
            DailySalesPaymentKind kind, decimal amount, string prefix)
        {
            this.grid = grid;
            this.editor = editor;
            this.context = context;
            this.kind = kind;
            this.amount = amount;
            SuggestedPrefix = prefix;
            Name = "paymentNoteSuggestions";
            AccessibleName = "اقتراحات البيان";
            Visible = TabStop = CausesValidation = IntegralHeight = false;
            SetStyle(ControlStyles.Selectable, false);
            RightToLeft = RightToLeft.Yes;
            HorizontalScrollbar = true;
            Font = editor.Font;
            grid.FindForm().Controls.Add(this);
            editor.TextChanged += Dismiss;
            editor.Leave += Dismiss;
            grid.Scroll += GridScrolled;
            grid.SizeChanged += Dismiss;
            Application.AddMessageFilter(this);
            // The grid finishes initializing the text and selection after EditingControlShowing.
            grid.BeginInvoke(new Action(() =>
            {
                if (!IsCurrentEditor()) return;
                editor.Select(editor.TextLength, 0);
                ShowChoices();
            }));
        }

        private bool IsCurrentEditor() => !IsDisposed && !grid.IsDisposed && grid.IsCurrentCellInEditMode &&
            ReferenceEquals(editor, grid.EditingControl) && editor.Focused;

        private void ShowChoices()
        {
            var choices = context.GetSuggestions(kind, amount, editor.Text, SuggestedPrefix);
            if (choices.Count == 0) { Hide(); return; }
            BeginUpdate();
            try
            {
                Items.Clear();
                Items.AddRange(choices.ToArray());
                SelectedIndex = -1;
            }
            finally { EndUpdate(); }

            if (!IsHandleCreated) CreateHandle();
            var cell = grid.GetCellDisplayRectangle(grid.CurrentCell.ColumnIndex, grid.CurrentCell.RowIndex, true);
            cell = Parent.RectangleToClient(grid.RectangleToScreen(cell));
            var area = Parent.ClientRectangle;
            int textWidth = choices.Max(choice => TextRenderer.MeasureText(choice.Text, Font, Size.Empty,
                TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width);
            int width = Math.Min(area.Width, Math.Max(cell.Width, textWidth + SystemInformation.VerticalScrollBarWidth + 8));
            HorizontalExtent = textWidth;
            int height = Items.Count * ItemHeight + 4;
            if (textWidth >= width - SystemInformation.VerticalScrollBarWidth) height += SystemInformation.HorizontalScrollBarHeight;
            int below = area.Bottom - cell.Bottom;
            bool above = height > below && cell.Top > below;
            height = Math.Min(height, above ? cell.Top : below);
            if (height < ItemHeight) { Hide(); return; }
            var location = new Point(Math.Min(area.Width - width, Math.Max(0, cell.Right - width)), above ? cell.Top - height : cell.Bottom);
            Bounds = new Rectangle(location, new Size(width, height));
            BringToFront();
            Show();
        }

        private void Dismiss(object sender, EventArgs e) => Hide();
        private void GridScrolled(object sender, ScrollEventArgs e) => Hide();

        private void Choose(int index)
        {
            if (index < 0 || index >= Items.Count || !IsCurrentEditor()) return;
            var choice = (PaymentNoteSuggestion)Items[index];
            SuggestedPrefix = choice.Prefix;
            Hide();
            editor.Text = choice.Text;
            ((IDataGridViewEditingControl)editor).EditingControlValueChanged = true;
            grid.NotifyCurrentCellDirty(true);
            editor.Focus();
            editor.Select(editor.TextLength, 0);
            editor.ScrollToCaret();
        }

        protected override void WndProc(ref Message message)
        {
            if (message.Msg == 0x201) // Select on mouse down, before a native list box takes focus from the grid.
            {
                int point = message.LParam.ToInt32();
                Choose(IndexFromPoint((short)(point & 0xffff), (short)(point >> 16)));
                return;
            }
            base.WndProc(ref message);
        }

        public bool PreFilterMessage(ref Message message)
        {
            if ((message.Msg != 0x100 && message.Msg != 0x104) || !IsCurrentEditor()) return false;
            return HandleKey((Keys)message.WParam.ToInt32() | Control.ModifierKeys);
        }

        internal bool HandleKey(Keys keyData)
        {
            if (!IsCurrentEditor()) return false;
            Keys key = keyData & Keys.KeyCode;
            Keys modifiers = keyData & Keys.Modifiers;
            if (key == Keys.Space && modifiers == Keys.Shift)
            {
                ShowChoices();
                return true;
            }
            if (key == Keys.F4 || (key == Keys.Down && modifiers == Keys.Alt))
            {
                if (Visible) Hide(); else ShowChoices();
                return true;
            }
            if (!Visible || modifiers != Keys.None) return false;
            switch (key)
            {
                case Keys.Down: SelectedIndex = Math.Min(Items.Count - 1, SelectedIndex + 1); return true;
                case Keys.Up: SelectedIndex = Math.Max(0, SelectedIndex - 1); return true;
                case Keys.Enter:
                    if (SelectedIndex >= 0) { Choose(SelectedIndex); return true; }
                    Hide();
                    return false;
                case Keys.Escape: Hide(); return true;
                case Keys.Tab: Hide(); break;
            }
            return false;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Application.RemoveMessageFilter(this);
                editor.TextChanged -= Dismiss;
                editor.Leave -= Dismiss;
                grid.Scroll -= GridScrolled;
                grid.SizeChanged -= Dismiss;
            }
            base.Dispose(disposing);
        }
    }
}
