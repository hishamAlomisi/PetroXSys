using System.Windows;

namespace dataAcess.Presentation
{
    public static class VoucherLayout
    {
        public const int PreferredDetailsWidth = 368;
        // Match the currency editor in the previous voucher layout.
        public const int MoneyEditorWidth = 150;
        public const int ColumnGap = 12;
        public const int AmountRowGap = 5;
        public const int ReceiptCurrencyCaptionAndInsets = 40;
        public const int ReceiptAmountCaptionAndInsets = 88;
        public const int ReceiptCardHorizontalInsets = 18;
        public const int PreferredReceiptCardWidth = PreferredDetailsWidth + ColumnGap +
            MoneyEditorWidth + ReceiptCurrencyCaptionAndInsets + AmountRowGap +
            MoneyEditorWidth + ReceiptAmountCaptionAndInsets + ReceiptCardHorizontalInsets;

        public static GridLength FieldColumnGap => new GridLength(ColumnGap);
        public static GridLength AmountCurrencyGap => new GridLength(AmountRowGap);
    }
}
