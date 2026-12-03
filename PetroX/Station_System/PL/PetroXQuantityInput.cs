using System;
using System.Globalization;
using System.Windows.Forms;

namespace Station_System.PL
{
    internal sealed class PetroXQuantityInput : NumericUpDown
    {
        protected override void UpdateEditText()
        {
            if (UserEdit) ParseEditText();
            Present(ContainsFocus);
        }
        private void Present(bool editing)
        {
            ChangingText = true;
            Text = editing ? Value.ToString("0.############################", CultureInfo.CurrentCulture)
                : dataAcess.DisplayNumbers.Format(Value, ThousandsSeparator);
        }
        protected override void OnEnter(EventArgs e) { base.OnEnter(e); UpdateEditText(); }
        protected override void OnLeave(EventArgs e) { base.OnLeave(e); if (UserEdit) ParseEditText(); Present(false); }
    }
}
