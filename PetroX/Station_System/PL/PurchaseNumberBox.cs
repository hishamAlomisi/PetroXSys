using System;
using System.Globalization;
using System.Windows.Forms;
using dataAcess;
using dataAcess.Presentation;

namespace Station_System.PL
{
    internal sealed class PurchaseNumberBox : TextBox
    {
        private bool presenting, processingInput, userChangedValue;
        internal decimal? Amount { get; private set; }
        internal decimal Value => Amount.GetValueOrDefault();
        internal event EventHandler Edited;

        public override string Text
        {
            get => base.Text;
            set
            {
                if (decimal.TryParse(NumberBox.Normalize(value ?? ""), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal amount))
                    SetAmount(amount);
                else SetAmount(null, value ?? "");
            }
        }

        internal void SetAmount(decimal? amount, string emptyText = "")
        {
            presenting = true;
            try
            {
                Amount = amount;
                base.Text = amount.HasValue ? DisplayNumbers.Format(amount.Value, false) : emptyText;
            }
            finally { presenting = false; }
        }

        protected override void OnTextChanged(EventArgs e)
        {
            if (!presenting)
            {
                decimal? next = decimal.TryParse(NumberBox.Normalize(Text), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal value)
                    ? value : (decimal?)null;
                if (processingInput && next != Amount) userChangedValue = true;
                Amount = next;
            }
            base.OnTextChanged(e);
        }

        protected override void OnLeave(EventArgs e)
        {
            if (Amount.HasValue) SetAmount(Amount);
            base.OnLeave(e);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            DisplayNumbers.PlacesChanged += RefreshPrecision;
            RefreshPrecision(this, EventArgs.Empty);
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            DisplayNumbers.PlacesChanged -= RefreshPrecision;
            base.OnHandleDestroyed(e);
        }

        private void RefreshPrecision(object sender, EventArgs e)
        {
            if (Amount.HasValue && (!Focused || ReadOnly)) SetAmount(Amount);
        }

        protected override void WndProc(ref Message m)
        {
            // WM_SETTEXT also occurs during record loading and formatting. Only native user edits drive invoice formulas.
            bool edits = m.Msg == 0x0102 || m.Msg == 0x0100 || m.Msg == 0x0300 || m.Msg == 0x0302 ||
                m.Msg == 0x0303 || m.Msg == 0x0304 || m.Msg == 0x00C7 || m.Msg == 0x010F;
            if (!edits || processingInput || ReadOnly || !Focused) { base.WndProc(ref m); return; }
            userChangedValue = false;
            processingInput = true;
            try { base.WndProc(ref m); }
            finally { processingInput = false; }
            if (userChangedValue) Edited?.Invoke(this, EventArgs.Empty);
        }
    }
}
