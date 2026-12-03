using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Station_System
{
    internal sealed partial class RecordFieldBoard
    {
        private Slot[][] purchaseRows;
        private Slot invoiceNumber, invoiceDate, feeAccount;
        private PetroXLabeledField feesField, currencyField;
        private int invoiceDivider;

        private void InitializePurchaseRows(List<Slot> slots)
        {
            var byName = slots.ToDictionary(s => s.Item.Control is PetroXLabeledField f ? f.InputControl.Name : s.Item.Control.Name);
            Slot[] Row(params string[] names) => names.Select(n => byName[n]).ToArray();
            purchaseRows = new[] {
                Row("cmbMored", "cmbMaterial", "txtPerviuosQuantity"),
                Row("txtQuantity", "txtMaterialAmount", "txtAllquantity"),
                Row("cmbCurrencies", "txtAjoor", "txtPerviousPrice"),
                Row("txtSalePrice", "txtAlltotal", "txtCurrenySalePrice"),
                Row("txtBuyPrice", "txtPayAmount", "txtDefferentPrice"),
                Row("cmbAjoorType", "txtPaidAmount", "txtPerviousBuyPrice"),
                Row("cmbInvoiceAccount", "txtDeffAmount", "txtPreviousNetPrice")
            };
            invoiceNumber = byName["txtInvoiceNumber"];
            invoiceDate = byName["dtp"];
            feeAccount = byName["cmbAjoorAccount"];
            feesField = (PetroXLabeledField)byName["txtAjoor"].Item.Control;
            currencyField = (PetroXLabeledField)byName["cmbCurrencies"].Item.Control;
        }

        private int PurchaseFieldsWidth()
        {
            int caption = purchaseRows.SelectMany(r => r).Select(s => s.Item.Control).OfType<PetroXLabeledField>()
                .Max(f => f.PreferredLabelWidth);
            return Math.Max(S(840), 3 * (caption + S(120)) + 2 * S(5));
        }

        private int ArrangePurchase(int width, bool apply)
        {
            var margin = feesField.Margin;
            var currencyMargin = currencyField.Margin;
            if (margin.Top != currencyMargin.Top || margin.Bottom != currencyMargin.Bottom)
                feesField.Margin = new Padding(margin.Left, currencyMargin.Top, margin.Right, currencyMargin.Bottom);
            int gap = S(5), rowGap = RowGap(5), columnWidth = Math.Max(1,(width - 2 * gap) / 3);
            var date = (PetroXLabeledField)invoiceDate.Item.Control;
            for (int col = 0; col < 3; col++)
            {
                var column = purchaseRows.Select(row => row[col]).ToList();
                if (col == 0) column.AddRange(new[] { invoiceNumber, invoiceDate, memo });
                AlignVoucherCaptions(column);
            }
            int dateWidth = Math.Min(width - columnWidth - gap, date.LabelWidth + 2 +
                PetroXDpi.MeasureInputWidth(date.InputControl, false) + date.InputControl.Padding.Horizontal + date.Margin.Horizontal);
            int topHeight = Math.Max(RowHeight(invoiceNumber,columnWidth),RowHeight(invoiceDate,dateWidth));
            if (apply)
            {
                invoiceNumber.SetBounds(width-columnWidth,0,columnWidth,topHeight);
                invoiceDate.SetBounds(0,0,Math.Max(1,dateWidth),topHeight);
                invoiceDivider = topHeight + rowGap / 2;
            }
            int y = topHeight + rowGap;
            foreach (var row in purchaseRows)
            {
                int h = row.Max(s => RowHeight(s,columnWidth));
                if (apply)
                    for (int col = 0; col < row.Length; col++)
                    {
                        int right = width - col * (columnWidth + gap);
                        int left = col == 2 ? 0 : right - columnWidth;
                        row[col].SetBounds(left,y,right-left,h);
                    }
                y += h + rowGap;
            }
            int feeWidth = columnWidth;
            int memoLeft = feeWidth + gap;
            int feeHeight = RowHeight(feeAccount,feeWidth), periodWidth = Math.Min(feeWidth,WidthOf(period) + period.Insets.Horizontal);
            int periodHeight = RowHeight(period,periodWidth), notesHeight = feeHeight + rowGap + periodHeight;
            if (apply)
            {
                feeAccount.SetBounds(0,y,feeWidth,feeHeight);
                period.SetBounds(0,y+feeHeight+rowGap,periodWidth,periodHeight);
                memo.SetBounds(memoLeft,y,width-memoLeft,notesHeight);
            }
            return ArrangeCommands(y + notesHeight + rowGap,width,apply);
        }
    }
}
