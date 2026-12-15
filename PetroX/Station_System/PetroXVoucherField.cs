using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using dataAcess.Presentation;
using Station_System.PL;

namespace Station_System
{
    public partial class PetroXLabeledField
    {
        private ComboBox voucherCurrency;
        private Label currencyLabel;
        private Button accountSearch;
        private bool voucherStyle, receiptVoucherStyle;

        internal string EditorCaption(Control editor)
        {
            if (ReferenceEquals(editor, InputControl)) return LabelControl.Visible ? Caption : null;
            return ReferenceEquals(voucherCurrency, editor) && currencyLabel?.Visible == true ? currencyLabel.Text : null;
        }

        internal void UseStandardAppearance()
        {
            voucherStyle = true;
            receiptVoucherStyle = true;
            LayoutField();
        }

        private int VoucherCurrencyCaptionWidth => RecordFormLayout.VoucherPixels(RecordDisplay.CaptionWidth(PetroXDisplay.Current.Label,"العملة"));

        internal int ReceiptMoneyWidth(int amountCaptionWidth)
        {
            int editorWidths = 2 * RecordFormLayout.VoucherPixels(VoucherLayout.MoneyEditorWidth);
            int currencyInsets = voucherCurrency == null ? 0 : voucherCurrency.Padding.Left;
            return editorWidths + amountCaptionWidth + VoucherCurrencyCaptionWidth + RecordFormLayout.VoucherPixels(VoucherLayout.AmountRowGap)
                + InputControl.Padding.Horizontal + currencyInsets + Margin.Horizontal + 4;
        }

        internal void UseVoucherAppearance(bool matchReceipt = false)
        {
            voucherStyle=true;
            receiptVoucherStyle=matchReceipt;
            standardVoucherMetrics=matchReceipt;
            if (matchReceipt)
                foreach (Control input in inputs)
                {
                    input.MinimumSize = new Size(input.MinimumSize.Width,0);
                    if (input is TextBoxBase text) text.AutoSize = false;
                }
            if (this is PetroXPeriodField period)
            {
                if (matchReceipt) period.UseReceiptAppearance();
                return;
            }
            if (editorHost != null) return;
            voucherCurrency = inputs.Skip(1).OfType<ComboBox>().FirstOrDefault(c =>
                c.Name.IndexOf("currenc",StringComparison.OrdinalIgnoreCase)>=0);
            if(voucherCurrency != null)
            {
                currencyLabel = new Label {Name="voucherCurrencyLabel",Text="العملة",AutoSize=false,
                    TextAlign=ContentAlignment.MiddleCenter,Font=LabelControl.Font,
                    ForeColor=LabelControl.ForeColor,BackColor=LabelControl.BackColor};
                Controls.Add(currencyLabel);
                if (matchReceipt) currencyLabel.Paint += PaintVoucherCurrencyCaption;
                voucherCurrency.VisibleChanged += (s,e) => currencyLabel.Visible=IsLocallyVisible(voucherCurrency);
            }
            if (InputControl is ComboBox account && RecordAccountSuggestions.IsAccount(account,Caption))
            {
                int iconSize = matchReceipt ? RecordFormLayout.VoucherPixels(16) : 16*DeviceDpi/96;
                var glyph=PetroXIcons.Create("search",Math.Max(14,iconSize),Color.FromArgb(17,54,98));
                accountSearch=new Button {Name="lookup_"+account.Name,AccessibleName="بحث "+Caption,
                    TabStop=false,FlatStyle=FlatStyle.Flat,Image=glyph,BackColor=Color.FromArgb(205,225,250),
                    CausesValidation=false,Enabled=account.Enabled};
                accountSearch.FlatAppearance.BorderSize=0;
                Controls.Add(accountSearch);
                accountSearch.Disposed+=(s,e)=>glyph.Dispose();
                account.EnabledChanged+=(s,e)=>accountSearch.Enabled=account.Enabled;
                account.VisibleChanged+=(s,e)=>accountSearch.Visible=IsLocallyVisible(account);
                accountSearch.Click+=(s,e)=>SelectVoucherAccount(account);
            }
            LayoutField();
        }

        private void PaintVoucherCurrencyCaption(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(RecordFormLayout.Paper);
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            PaintVoucherPart(e.Graphics, currencyLabel.ClientRectangle, Color.FromArgb(213,229,252), Color.FromArgb(200,223,253), false);
            TextRenderer.DrawText(e.Graphics, currencyLabel.Text, LabelControl.Font, currencyLabel.ClientRectangle,
                LabelControl.ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }

        internal static void PaintVoucherPart(Graphics graphics, Rectangle bounds, Color top, Color bottom, bool outline)
        {
            if(bounds.Width<3 || bounds.Height<3)return;
            using(var path=RecordFormLayout.Round(bounds,3))
            using(var fill=new System.Drawing.Drawing2D.LinearGradientBrush(bounds,top,bottom,90f))
            {
                graphics.FillPath(fill,path);
                if(outline)
                    using(var pen=new Pen(Color.FromArgb(171,193,225)))graphics.DrawPath(pen,path);
            }
        }

        private static void SelectVoucherAccount(ComboBox combo)
        {
            var items=combo.Items.Cast<object>().ToList();
            var accounts=items.Select((item,i)=>{
                var row=item as DataRowView;
                string number=row!=null && row.DataView.Table.Columns.Contains("AccountNumber")?
                    Convert.ToString(row["AccountNumber"]):"";
                if (item is BasicSystemAccount basic) number=basic.Number;
                return new DailySalesPaymentAccount {Id=i,Name=combo.GetItemText(item),Number=number};
            }).ToList();
            using(var dialog=new AccountSearchDialog(accounts,combo.SelectedIndex<0?combo.Text:""))
            {
                if(dialog.ShowDialog(combo.FindForm())==DialogResult.OK && dialog.SelectedAccount!=null)
                    combo.SelectedItem=items[(int)dialog.SelectedAccount.Id];
            }
        }
    }
}
