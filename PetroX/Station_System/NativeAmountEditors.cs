using System;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using dataAcess;
using dataAcess.Presentation;

namespace Station_System
{
    internal static class NativeAmountEditors
    {
        private const RegexOptions IgnoreCase = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;
        private static readonly Regex AmountName = new Regex(
            "amount|amout|money|salary|salaries|ajoor|balance|commission|(?:debit|credit)$|^txt(?:value|total|ajoor|pay|paid)$", IgnoreCase);
        private static readonly Regex AmountCaption = new Regex(
            "مبلغ|قيم[ةه]|تكلف[ةه]|رصيد|الباقي|المتبقي|المدفوع|مدين|دائن|[اأ]ج[رو]|عمول[ةه]|راتب|رواتب", IgnoreCase);
        private static readonly Regex NonAmount = new Regex(
            "qty|quantity|liters|reading|percent|rate|price|note|description|سعر|نسب[ةه]|%|قراءة|قراءه|لتر|رقم|ملاحظ|البيان|اسم الحساب", IgnoreCase);

        internal static bool IsAmount(string name, string caption)
        {
            name = name ?? string.Empty;
            caption = caption ?? string.Empty;
            if (NonAmount.IsMatch(name) || NonAmount.IsMatch(caption)) return false;
            if (AmountCaption.IsMatch(caption)) return true;
            if (caption.Contains("كمية") || caption.Contains("كميه")) return false;
            return AmountName.IsMatch(name);
        }

        internal static void Attach(TextBox editor, string caption = null)
        {
            if (editor is DataGridViewTextBoxEditingControl || editor.Multiline || editor.UseSystemPasswordChar ||
                editor.PasswordChar != '\0' || !IsAmount(editor.Name, caption) || UsesExistingHint(editor)) return;

            NativeAmountHint.Attach(editor, () => Currency(editor));
        }

        internal static void AttachGrid(DataGridView grid)
        {
            TextBox activeEditor = null;
            grid.EditingControlShowing += (sender, args) =>
            {
                if (activeEditor != null) NativeAmountHint.Hide(activeEditor);
                activeEditor = args.Control as TextBox;
                if (activeEditor == null || !IsAmountColumn(grid.CurrentCell?.OwningColumn)) return;
                var editor = activeEditor;
                NativeAmountHint.Attach(editor, () => Currency(grid),
                    () => grid.IsCurrentCellInEditMode && IsAmountColumn(grid.CurrentCell?.OwningColumn));
            };
            grid.CellEndEdit += (sender, args) =>
            {
                if (activeEditor != null) NativeAmountHint.Hide(activeEditor);
                activeEditor = null;
            };
        }

        private static bool IsAmountColumn(DataGridViewColumn column) => column != null &&
            (IsAmount(column.DataPropertyName, column.HeaderText) || IsAmount(column.Name, column.HeaderText));

        private static bool UsesExistingHint(TextBox editor)
        {
            var form = editor.FindForm();
            switch (form?.GetType().Name)
            {
                // These amount fields already choose their specific currency in their change handlers.
                case "frmSpending":
                case "frmSimpleTies":
                    return editor.Name == "txtAmount";
                case "frmBuyCurrencies":
                case "frmSellCurrencies":
                    return editor.Name == "txtAmount" || editor.Name == "txtValueAmount";
                case "frm_DeliveringTransfers":
                    return editor.Name == "txt_amount" || editor.Name == "txt_agent_comm";
                case "frm_RecivingFound":
                case "frm_SpeandingFound":
                case "frm_SimpleTies":
                case "frm_MixesTies":
                case "frm_StartsAmount":
                case "frm_buy_currencies":
                case "frm_buy_currenciesCash":
                case "frm_sell_currencies":
                case "frm_Sell_currenciesCash":
                    return editor.Name == "txt_amount";
                default:
                    return false;
            }
        }

        private static string Currency(Control source)
        {
            var form = source.FindForm();
            if (form is PL.frmDailySalesPayment payment && !string.IsNullOrWhiteSpace(payment.AmountHintCurrency))
                return payment.AmountHintCurrency;

            for (Form current = form; current != null; current = current.Owner)
            {
                var choices = RecordFormLayout.Descendants(current).OfType<ComboBox>().ToArray();
                if (source.Name == "txt_totalAmount" || source.Name == "txtValueAmount")
                {
                    var equivalent = choices.FirstOrDefault(choice =>
                        choice.Name == "cmb_currency2" || choice.Name == "cmbValueCurrency");
                    if (!string.IsNullOrWhiteSpace(equivalent?.Text)) return equivalent.Text;
                }

                var currency = choices.FirstOrDefault(choice => string.Equals(choice.Name, "cmbCurrencies", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(choice.Name, "cmb_currency", StringComparison.OrdinalIgnoreCase));
                if (string.IsNullOrWhiteSpace(currency?.Text))
                    currency = choices.FirstOrDefault(choice => !string.IsNullOrWhiteSpace(choice.Text) &&
                        (string.Equals(choice.DisplayMember, "currencyName", StringComparison.OrdinalIgnoreCase) ||
                        choice.Parent is PetroXLabeledField field && field.Caption.Contains("العملة")));
                if (!string.IsNullOrWhiteSpace(currency?.Text)) return currency.Text;
            }

            var currencies = dataClass.dtCurrencies;
            if (currencies != null && currencies.Columns.Contains("id") && currencies.Columns.Contains("currencyName"))
                foreach (DataRow row in currencies.Rows)
                    if (row.RowState != DataRowState.Deleted && Convert.ToString(row["id"]) == clsSettings.generalCurrencyID)
                        return Convert.ToString(row["currencyName"]);
            return "يمني";
        }
    }
}
