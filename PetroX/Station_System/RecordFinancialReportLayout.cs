using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Station_System
{
    internal sealed partial class RecordFormLayout
    {
        private static void ComposeFinancialReportFields(Control root, Form owner)
        {
            Control Find(string name) => root.Controls.Find(name, true).Single();

            void Pair(string editorName, string captionName)
            {
                var editor = Find(editorName);
                AddEntryField(editor.Parent, editor, (Label)Find(captionName));
            }

            void Period(string selectorName, string captionName, params string[] dateNames)
            {
                var selector = Find(selectorName);
                var parent = selector.Parent;
                var caption = captionName == null
                    ? new Label { Name = "lblReportPeriod", Text = "الفترة" }
                    : (Label)Find(captionName);
                caption.RightToLeft = RightToLeft.Yes;
                var editors = new[] { selector }.Concat(dateNames.Select(Find)).ToArray();
                var bounds = editors.Append(caption).Where(control => control.Parent == parent)
                    .Select(control => control.Bounds).Aggregate(Rectangle.Union);
                var field = new PetroXPeriodField(caption, editors, false, fillWidth: true)
                {
                    Name = "period_" + selectorName, Bounds = bounds
                };
                parent.Controls.Add(field);
            }

            switch (owner)
            {
                case PL.frm_MoniesCenterMenu _:
                    Period("cmb_showType", "label11", "dtp_selected");
                    Pair("cmb_level", "label7");
                    break;
                case PL.frm_ConstLocks _:
                    Period("cmb_showType", "label11", "dtp_selected");
                    Pair("cmb_branch", "label16");
                    Pair("cmbAccounts", "label7");
                    Pair("send_dtp", "label1");
                    break;
                case PL.frm_arbahLock _:
                    Period("cmb_showType", "label11", "dtp_selected", "dtp_selected2");
                    Pair("cmb_branch", "label16");
                    Pair("cmb_level", "label7");
                    break;
                case PL.frm_ExchangeDefrent _:
                    Period("cmb_showType", null, "dtp_selected");
                    break;
                case PL.frm_CurrenciesExchDeffReport _:
                    Period("cmb_OneShowType", null, "dtp_OneSelected", "dtp_OneSelected2");
                    break;
                case PL.frm_ProfessorNoteBook _:
                    Period("cmb_showType", "label2", "dtp_selected", "dtp_selected2");
                    var account = Find("cmb_accounts");
                    var parent = account.Parent;
                    var bounds = account.Bounds;
                    var field = new PetroXTextField(new Label { Name = "lblReportAccount", Text = "الحساب", RightToLeft = RightToLeft.Yes },
                        new[] { account }) { Name = "field_" + account.Name, Bounds = bounds };
                    parent.Controls.Add(field);
                    break;
            }
        }
    }

    internal sealed partial class RecordFieldBoard
    {
        private Slot financialPeriod, financialBranch, financialLevel;
        private Slot closingAccount, closingDate, closeAccounts;
        private Slot[] financialNotes;
        private Slot[][] financialActions;

        private void InitializeFinancialReport()
        {
            var slots = lines.SelectMany(row => row).ToDictionary(
                slot => (slot.Item.Control as PetroXLabeledField)?.InputControl.Name ?? slot.Item.Control.Name);
            Slot[] Fields(params string[] names) => names.Select(name => slots[name]).ToArray();

            financialPeriod = slots["cmb_showType"];
            financialNotes = Array.Empty<Slot>();
            switch (page.Owner)
            {
                case PL.frm_ConstLocks _:
                    financialBranch = slots["cmb_branch"];
                    closingAccount = slots["cmbAccounts"];
                    closingDate = slots["send_dtp"];
                    closeAccounts = slots["btn_lock"];
                    financialActions = new[] { Fields("btn_showR", "button8", "button7"), Fields("button6", "button2", "button1") };
                    break;
                case PL.frm_arbahLock _:
                    financialBranch = slots["cmb_branch"];
                    financialLevel = slots["cmb_level"];
                    financialNotes = Fields("label1", "label2", "label3", "label4");
                    financialActions = new[] { Fields("button2", "button3", "button4"), Fields("button6", "button1") };
                    break;
                default:
                    financialLevel = slots["cmb_level"];
                    financialActions = new[] { Fields("button2", "button6"), Fields("button1") };
                    break;
            }

            foreach (var slot in slots.Values.Where(slot => slot.Item.Control is PetroXLabeledField))
                slot.FillHeight = true;
            foreach (var slot in financialNotes)
            {
                var note = (Label)slot.Item.Control;
                note.AutoSize = false;
                note.RightToLeft = RightToLeft.Yes;
                note.TextAlign = ContentAlignment.MiddleLeft;
            }

        }

        private void MeasureFinancialReportCaptions()
        {
            AlignCaptionColumn(new[] { financialPeriod, financialBranch, financialLevel, closingAccount }
                .Where(slot => slot != null).ToArray());
            if (closingDate != null) AlignCaptionColumn(closingDate);
        }

        private List<Slot>[] VisibleFinancialActions() => financialActions
            .Select(row => row.Where(slot => slot.Included).ToList()).Where(row => row.Count > 0).ToArray();

        private int FinancialActionRowsWidth(List<Slot>[] rows) => rows.Length == 2 ? MeasureActionPair(rows[0], rows[1]).Width :
            rows.Length == 1 ? rows[0].Sum(CommandWidth) + (rows[0].Count - 1) * ReportGap : 0;

        private int FinancialPeriodMinimumWidth() => ((PetroXPeriodField)financialPeriod.Item.Control).MeasurePeriod(false).Width +
            financialPeriod.Insets.Horizontal;

        internal void RefreshFinancialPeriodLayout()
        {
            if (financialPeriod?.Included == true) financialPeriod.PerformLayout();
        }

        private int CloseActionWidth() => Math.Max(S(114), CommandWidth(closeAccounts));

        private int ClosingFieldsWidth() => Math.Max(FinancialPeriodMinimumWidth(),
            Math.Max(InformationFieldWidth(financialBranch), InformationFieldWidth(closingAccount) +
                NativeFieldPin.ExtraWidth(((PetroXLabeledField)closingAccount.Item.Control).InputControl)));

        private int ClosingSideWidth() => Math.Max(InformationFieldWidth(closingDate), CloseActionWidth());

        private int FinancialReportWidth()
        {
            int minimum = closeAccounts == null ? S(414) : S(535);
            int fields = closeAccounts == null ? FinancialPeriodMinimumWidth() : ClosingFieldsWidth() + ClosingSideWidth() + ReportGap;
            return Math.Max(minimum, Math.Max(fields, FinancialActionRowsWidth(VisibleFinancialActions())));
        }

        private int ArrangeFinancialReport(int width, bool apply)
        {
            int top = 0;
            if (!page.ReportFiltersCollapsed)
                top = closeAccounts == null ? ArrangeFinancialSelectors(width, apply) : ArrangeClosingSelectors(width, apply);
            else if (closeAccounts?.Included == true)
                top = ArrangeFieldRow(0, apply, (closeAccounts, 0, Math.Min(width, CloseActionWidth())));

            if (top > 0) top += ReportGap;
            top = ArrangeFinancialActions(width, top, apply);
            foreach (var slot in financialNotes.Where(slot => slot.Included))
            {
                var label = (Label)slot.Item.Control;
                top += S(3);
                int textWidth = Math.Max(1, width - label.Padding.Horizontal - S(2));
                int height = TextRenderer.MeasureText(label.Text, label.Font, new Size(textWidth, int.MaxValue),
                    TextFormatFlags.RightToLeft | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height + label.Padding.Vertical + S(2);
                if (apply) slot.SetBounds(0, top, width, height);
                top += height;
            }
            return top;
        }

        private int ArrangeFinancialSelectors(int width, bool apply)
        {
            int top = 0;
            int periodWidth = width;
            if (financialBranch != null)
            {
                periodWidth = Math.Min(width, Math.Max(S(286), Math.Max(InformationFieldWidth(financialBranch), FinancialPeriodMinimumWidth())));
                top = ArrangeFieldRow(top, apply, (financialBranch, width - periodWidth, periodWidth)) + S(3);
            }
            top = ArrangeFieldRow(top, apply, (financialPeriod, width - periodWidth, periodWidth));
            return ArrangeFieldRow(top + S(3), apply, (financialLevel, 0, width));
        }

        private int ArrangeClosingSelectors(int width, bool apply)
        {
            int leftMinimum = ClosingSideWidth();
            int rightMinimum = ClosingFieldsWidth();
            bool beside = width >= leftMinimum + rightMinimum + ReportGap;
            int rightWidth = beside ? Math.Min(width - leftMinimum - ReportGap, Math.Max(rightMinimum, width * 59 / 100)) : width;
            int rightLeft = width - rightWidth;
            int top = ArrangeFieldRow(0, apply, (financialBranch, rightLeft, rightWidth));
            top = ArrangeFieldRow(top + S(3), apply, (financialPeriod, rightLeft, rightWidth));
            if (beside)
            {
                if (apply && closeAccounts.Included) closeAccounts.SetBounds(0, 0, CloseActionWidth(), top);
                return ArrangeFieldRow(top + S(3), apply, (closingAccount, rightLeft, rightWidth), (closingDate, 0, rightLeft - ReportGap));
            }

            top = ArrangeFieldRow(top + S(3), apply, (closingAccount, 0, width));
            return ArrangeInformationRow((new[] { closingDate, closeAccounts }, new[] { 65, 35 }), width, top + S(3), apply) - RowGap(5);
        }

        private int ArrangeFinancialActions(int width, int top, bool apply)
        {
            var rows = VisibleFinancialActions();
            if (rows.Length == 2)
            {
                var pair = MeasureActionPair(rows[0], rows[1]);
                if (pair.Width <= width)
                {
                    if (apply) ArrangeActionPair(rows, 0, pair, width, top, width);
                    return top + pair.Height;
                }
            }

            for (int index = 0; index < rows.Length; index++)
                top = ArrangeFieldActions(rows[index].ToArray(), width, top + (index == 0 ? 0 : ReportGap), apply);
            return top;
        }
    }
}
