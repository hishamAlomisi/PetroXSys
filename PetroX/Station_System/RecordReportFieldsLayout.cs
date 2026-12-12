using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevComponents.DotNetBar.Controls;

namespace Station_System
{
    internal sealed partial class RecordFormLayout
    {
        private static void ComposeHistoryDates(Control root)
        {
            Control Find(string name) => root.Controls.Find(name, true).Single();
            var mode = (ComboBox)Find("cmb_showType");
            var endDate = (DateTimePicker)Find("dtp_selected2");
            AddEntryPeriod(mode.Parent, mode, (DateTimePicker)Find("dtp_selected"));
            AddEntryField(endDate.Parent, endDate, (Label)Find("lblTo"));
        }
    }

    internal sealed partial class RecordFieldBoard
    {
        private Slot[] reportFields, reportOptions, reportActions;
        private bool CashReport => page.Owner is PL.frm_FoundAmounts;
        private bool SalesReport => page.Owner is PL.frm_SellsAndBuyReports;
        private int ReportGap => S(4);

        private void InitializeReportFields()
        {
            var slots = lines.SelectMany(row => row).ToDictionary(slot =>
                (slot.Item.Control as PetroXLabeledField)?.InputControl.Name ?? slot.Item.Control.Name);
            Slot[] Fields(params string[] names) => names.Select(name => slots[name]).ToArray();
            switch (page.Owner)
            {
                case PL.frm_FoundAmounts _:
                    reportFields = Fields("cmbFounds", "cmb_Currency", "cmbDocuments", "cmb_showType");
                    reportOptions = Fields("chk_byfound", "chk_byCurrency", "chk_byDoc", "chk_byDate");
                    reportActions = Fields("button1", "button3", "button4", "button5");
                    break;
                case PL.frm_History _:
                    reportFields = Fields("cmb_processType", "cmb_Documents", "cmb_users", "cmb_showType", "dtp_selected2");
                    reportOptions = Fields("chk_process", "chk_Doc", "chk_user", "chk_date");
                    reportActions = Fields("button2", "button6", "button7", "button1");
                    break;
                default:
                    reportFields = Fields("cmb_accountsGroup", "cmb_Accounts", "txt_accountID", "cmb_currency",
                        "cmb_ProcessType", "cmb_showType", "dtp_selected", "dtp_selected2");
                    reportOptions = Fields("btn_allAccounts", "btn_OneAccount", "btn_totales", "btn_details");
                    reportActions = Fields("button2", "button6", "button7", "button1");
                    foreach (var option in reportOptions) option.HiddenWithFilters = true;
                    break;
            }

            foreach (var option in reportOptions.Select(slot => slot.Item.Control).OfType<CheckBoxX>())
            {
                option.AutoSize = false;
                option.RightToLeft = RightToLeft.Yes;
            }
            foreach (var slot in reportFields) slot.FillHeight = true;
            var period = reportFields[SalesReport ? 5 : 3].Item.Control;
            if (period is PetroXPeriodField) period.SizeChanged += (sender, args) => page.RequestMeasure();
            else if (period is ComboBox choice) choice.SelectedIndexChanged += (sender, args) => page.RequestMeasure();
        }

        private void MeasureReportCaptions()
        {
            foreach (var field in reportFields.Select(slot => slot.Item.Control).OfType<PetroXLabeledField>())
                field.LabelWidth = field.PreferredLabelWidth;
            if (CashReport) AlignCaptionColumn(reportFields.Take(3).ToArray());
        }

        private int CashCaptionWidth => CashReport ? ((PetroXLabeledField)reportFields[0].Item.Control).LabelWidth + reportFields[0].Insets.Right : 0;

        private int ReportCheckWidth() => reportOptions.Select(slot => slot.Item.Control).Max(check =>
            PetroXDpi.TextWidth(check) + SystemInformation.MenuCheckSize.Width + check.Padding.Horizontal + S(6));

        private int ReportChoiceWidth(Control choice, string example) =>
            Math.Max(PetroXDpi.TextWidth(choice), PetroXDpi.TextWidth(choice, example)) +
            SystemInformation.VerticalScrollBarWidth + choice.Padding.Horizontal + S(8);

        private int ReportDateWidth(Control date) => PetroXDpi.MinimumInputWidth(date) + date.Padding.Horizontal;

        private int ReportPeriodWidth(PetroXPeriodField period) => ReportChoiceWidth(period.InputControl, "حتى يوم") +
            ReportGap + ReportDateWidth(period.Inputs[1]) + period.Margin.Horizontal;

        private int[] SalesModeWidths() => new[]
        {
            Math.Max(CommandWidth(reportOptions[0]), CommandWidth(reportOptions[2])),
            Math.Max(CommandWidth(reportOptions[1]), CommandWidth(reportOptions[3]))
        };

        private int[] SalesPeriodWidths() => new[]
        {
            ReportChoiceWidth(reportFields[4].Item.Control, "شراء") + reportFields[4].Insets.Horizontal,
            ReportChoiceWidth(reportFields[5].Item.Control, "حتى يوم") + reportFields[5].Insets.Horizontal,
            ReportDateWidth(reportFields[6].Item.Control) + reportFields[6].Insets.Horizontal
        };

        private int ReportFieldsWidth()
        {
            var actions = reportActions.Where(slot => slot.Included).ToArray();
            int footer = actions.Sum(CommandWidth) + Math.Max(0, actions.Length - 1) * ReportGap;
            int preferred = S(SalesReport ? 735 : CashReport ? 535 : 390);
            int fields = SalesReport ? SalesModeWidths().Sum() + SalesPeriodWidths().Sum() + 4 * ReportGap :
                ReportCheckWidth() + ReportPeriodWidth((PetroXPeriodField)reportFields[3].Item.Control) + CashCaptionWidth + ReportGap;
            return Math.Max(preferred, Math.Max(footer, fields));
        }

        private int ArrangeReportFields(int width, bool apply)
        {
            int bottom = page.ReportFiltersCollapsed ? 0 : SalesReport ? ArrangeSalesReport(width, apply) : ArrangeReportChecks(width, apply);
            return ArrangeFieldActions(reportActions, width, bottom == 0 ? 0 : bottom + S(5), apply);
        }

        private int ArrangeReportChecks(int width, bool apply)
        {
            int gap = ReportGap;
            int optionsWidth = Math.Min(ReportCheckWidth(), Math.Max(1, width - gap - S(100)));
            var period = (PetroXPeriodField)reportFields[3].Item.Control;
            int editorWidth = Math.Max(1, width - optionsWidth - gap);
            if (CashReport) editorWidth = Math.Min(editorWidth, Math.Max(S(335), CashCaptionWidth + ReportPeriodWidth(period)));
            int editorLeft = CashReport ? width - editorWidth : 0;
            int checkLeft = CashReport ? 0 : width - optionsWidth;
            int top = 0;
            for (int row = 0; row < 4; row++)
            {
                var option = reportOptions[row];
                var field = reportFields[row];
                if (!option.Included && !field.Included) continue;
                int checkHeight = Math.Max(S(22), option.Item.Control.Font.Height + S(4));
                int fieldWidth = editorWidth, height = RowHeight(field, editorWidth);
                int right = editorLeft + editorWidth;
                if (row == 3)
                {
                    right -= CashCaptionWidth;
                    int available = Math.Max(1, editorWidth - CashCaptionWidth);
                    var insets = field.Insets;
                    bool stack = period.MeasurePeriod(false).Width + insets.Horizontal > available;
                    Size size = period.MeasurePeriod(stack);
                    fieldWidth = Math.Min(available, size.Width + insets.Horizontal);
                    height = size.Height + insets.Vertical;
                    if (apply && period.StackInputs != stack)
                    {
                        period.StackInputs = stack;
                        period.RefreshPeriod();
                    }
                }
                int rowHeight = Math.Max(field.Included ? height : 0, option.Included ? checkHeight : 0);
                if (apply)
                {
                    if (option.Included) option.SetBounds(checkLeft, top + (rowHeight - checkHeight) / 2, optionsWidth, checkHeight);
                    if (field.Included) field.SetBounds(right - fieldWidth, top + (rowHeight - height) / 2, fieldWidth, height);
                }
                top += rowHeight + RowGap(4);
            }
            return CashReport ? top : PlaceReportEndDate(reportFields[4], editorWidth, top, apply);
        }

        private int ArrangeSalesReport(int width, bool apply)
        {
            int gap = ReportGap;
            int[] modes = SalesModeWidths();
            int[] dates = SalesPeriodWidths();
            bool beside = width >= modes.Sum() + dates.Sum() + 4 * gap;
            int modeHeight = reportOptions.Max(slot => Math.Max(S(25), slot.Item.Control.Font.Height + slot.Item.Control.Padding.Vertical + S(6)) + slot.Insets.Vertical);
            if (!beside) modes = InformationWidths(modes, modes, Math.Max(2, Math.Min(width - gap, modes.Sum())));
            int editorWidth = beside ? width - modes.Sum() - 2 * gap : width;
            int currencyWidth = Math.Min(Math.Max(S(155), ReportChoiceWidth(reportFields[3].Item.Control, "<<كافة العملات>>")), Math.Max(1, editorWidth / 2));
            int accountWidth = Math.Max(1, editorWidth - currencyWidth - gap);
            bool oneAccount = reportFields[1].Included;
            int numberWidth = oneAccount && reportFields[2].Included ? Math.Min(S(82), accountWidth / 3) : 0;
            int accountPickerWidth = Math.Max(1, accountWidth - (numberWidth > 0 ? numberWidth + gap : 0));
            var first = new[] { oneAccount ? reportFields[1] : reportFields[0], reportFields[3] };
            int firstHeight = Math.Max(beside ? modeHeight : 0, first.Max(slot => RowHeight(slot, editorWidth)));
            int secondHeight = Math.Max(beside ? modeHeight : 0, reportFields.Skip(4).Take(3).Max(slot => RowHeight(slot, editorWidth)));
            int top = beside ? 0 : 2 * (modeHeight + RowGap(4));

            if (apply)
            {
                int modesLeft = width - modes[0] - gap - modes[1];
                for (int row = 0; row < 2; row++)
                {
                    int y = row == 0 ? 0 : (beside ? firstHeight : modeHeight) + RowGap(4);
                    int height = beside ? row == 0 ? firstHeight : secondHeight : modeHeight;
                    reportOptions[2 * row].SetBounds(width - modes[0], y, modes[0], height);
                    reportOptions[2 * row + 1].SetBounds(modesLeft, y, modes[1], height);
                }
                if (numberWidth > 0) reportFields[2].SetBounds(editorWidth - numberWidth, top, numberWidth, firstHeight);
                first[0].SetBounds(currencyWidth + gap, top, accountPickerWidth, firstHeight);
                first[1].SetBounds(0, top, currencyWidth, firstHeight);
            }
            top += firstHeight + RowGap(4);

            if (dates.Sum() + 2 * gap > editorWidth)
                top = ArrangeAccountColumn(reportFields.Skip(4).Take(3).ToArray(), 0, editorWidth, top, apply);
            else
            {
                int periodWidth = Math.Max(accountWidth, dates.Sum() + 2 * gap);
                dates = InformationWidths(new[] { 90, 100, 120 }, dates, periodWidth - 2 * gap);
                int right = editorWidth;
                for (int index = 0; index < dates.Length; index++)
                {
                    right -= dates[index];
                    if (apply) reportFields[index + 4].SetBounds(right, top, dates[index], secondHeight);
                    right -= gap;
                }
                top += secondHeight;
            }
            return PlaceReportEndDate(reportFields[7], editorWidth, top + RowGap(4), apply);
        }

        private int PlaceReportEndDate(Slot slot, int right, int top, bool apply)
        {
            if (!(slot.Item.Control is PetroXDateField field) || !slot.Included) return top;
            int captionWidth = field.PreferredLabelWidth;
            int width = Math.Min(right, ReportDateWidth(field.InputControl) + captionWidth + slot.Insets.Horizontal + 2);
            int height = RowHeight(slot, width);
            if (apply)
            {
                field.LabelWidth = captionWidth;
                slot.SetBounds(right - width, top, width, height);
            }
            return top + height;
        }
    }
}
