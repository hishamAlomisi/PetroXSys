using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Station_System
{
    internal sealed partial class RecordFormLayout
    {
        private static void ComposeMatchingFields(Control root)
        {
            Control Find(string name) => root.Controls.Find(name, true).Single();
            var amount = (TextBoxBase)Find("txt_Amount");
            amount.Multiline = false;
            AddEntryField(amount.Parent, amount, (Label)Find("label10"), Find("cmb_currency"));
            var mode = (ComboBox)Find("cmb_show");
            AddEntryPeriod(mode.Parent, mode, (DateTimePicker)Find("dtp2"));
        }

        private static void ComposeUserFields(Control root)
        {
            void Add(string editorName, string labelName)
            {
                var editor = root.Controls.Find(editorName, true).Single();
                AddEntryField(editor.Parent, editor, (Label)root.Controls.Find(labelName, true).Single());
            }
            Add("txt_UserName", "label5");
            Add("txt_notes", "label4");
            Add("cmb_PermGroup", "label1");
            Add("cmb_UserStatu", "label8");
        }
    }

    internal sealed partial class RecordFieldBoard
    {
        private Slot[] accountFields, accountActions;
        private Slot accountNotes, passwordReset;
        private int accountPreferredWidth;
        private bool MatchingAccounts => page.Owner is PL.frm_AccountsMatching;
        private bool AccountCeilings => page.Owner is PL.frm_AccountsCeiling;
        private bool PinAccountExit => MatchingAccounts || AccountCeilings;

        private void InitializeAccountMaintenance()
        {
            var slots = lines.SelectMany(row => row).ToDictionary(slot =>
                (slot.Item.Control as PetroXLabeledField)?.InputControl.Name ?? slot.Item.Control.Name);
            Slot[] Fields(params string[] names) => names.Select(name => slots[name]).ToArray();
            switch (page.Owner)
            {
                case PL.frm_AccountsMatching _:
                    accountFields = Fields("txt_Amount", "cmb_statue", "cmb_Accounts", "dtp_Matching", "cmb_show");
                    accountActions = Fields("btn_update", "btn_delete", "button2", "button1", "button5");
                    accountPreferredWidth = 750;
                    break;
                case PL.frm_AccountsCeiling _:
                    accountFields = Fields("cmb_Accounts", "txt_Amount", "cmbCeilingType", "txtReductionAmount", "txtReductionDays", "dtpReductionStart");
                    accountActions = Fields("btn_add", "btn_delete", "btn_update", "button1", "btnBulkAccounts", "button5");
                    accountPreferredWidth = 600;
                    break;
                case PL.frm_ProtectedAccountException _:
                    accountFields = Fields("cmb_users", "cmb_UserGroup", "cmb_UserStatu");
                    accountActions = Fields("btn_add", "btn_update", "btn_delete", "button1", "button5");
                    accountPreferredWidth = 640;
                    break;
                case PL.frm_Users _:
                    accountFields = Fields("txt_UserName", "cmb_PermGroup", "cmb_UserStatu");
                    accountActions = Fields("btn_add", "btn_update", "btn_delete", "button1", "button2", "button5");
                    passwordReset = slots["btn_DelPass"];
                    accountPreferredWidth = 660;
                    break;
                default:
                    accountFields = Fields("cmbDocuments", "cmbFounds", "cmbUsers");
                    accountActions = Fields("btn_add", "btn_update", "btn_delete", "button1", "button2", "button5");
                    accountPreferredWidth = 640;
                    break;
            }

            accountNotes = slots["txt_notes"];
            foreach (var slot in accountFields.Append(accountNotes)) slot.FillHeight = true;
            if (MatchingAccounts) accountFields[4].Item.Control.SizeChanged += (sender, args) => page.RequestMeasure();
            if (PinAccountExit)
            {
                ((PetroXLabeledField)slots["cmb_Accounts"].Item.Control).UseVoucherAppearance();
                Paint += (sender, args) =>
                {
                    int top = accountActions.Where(slot => slot.Included).Select(slot => slot.Top).DefaultIfEmpty(0).Min();
                    if (top <= 0) return;
                    using var pen = new Pen(Color.FromArgb(194, 211, 233));
                    args.Graphics.DrawLine(pen, 0, top - S(4), ClientSize.Width, top - S(4));
                };
            }
        }

        private void MeasureAccountCaptions()
        {
            foreach (var field in accountFields.Append(accountNotes).Select(slot => slot.Item.Control).OfType<PetroXLabeledField>())
                field.LabelWidth = field.PreferredLabelWidth;
            if (passwordReset != null)
            {
                AlignCaptionColumn(accountFields[0], accountNotes);
                AlignCaptionColumn(accountFields[1], accountFields[2]);
            }
            else if (AccountCeilings)
            {
                AlignCaptionColumn(accountFields[0], accountFields[2], accountFields[4], accountNotes);
                AlignCaptionColumn(accountFields[1], accountFields[3], accountFields[5]);
            }
            else if (MatchingAccounts) AlignCaptionColumn(accountFields[0], accountNotes);
            else AlignCaptionColumn(accountFields);
            if (MatchingAccounts) AlignCaptionColumn(accountFields[2], accountFields[3]);
        }

        private int AccountMaintenanceWidth()
        {
            int fields = MatchingAccounts ? MatchingColumnMinimums().Sum() + 2 * S(4) : 0;
            if (AccountCeilings) fields = CeilingColumnMinimums().Sum() + S(4);
            if (passwordReset != null) fields = UserColumnMinimums().Sum() + S(6);
            var actions = accountActions.Where(slot => slot.Included).ToArray();
            int buttons = actions.Sum(AccountButtonWidth) + Math.Max(0, actions.Length - 1) * S(4);
            return Math.Max(S(accountPreferredWidth), Math.Max(fields, buttons));
        }

        private int[] MatchingColumnMinimums()
        {
            var filter = (PetroXPeriodField)accountFields[4].Item.Control;
            return new[]
            {
                InformationFieldWidth(accountFields[0]) + S(88),
                InformationFieldWidth(accountFields[1]),
                Math.Max(InformationFieldWidth(accountFields[2]), filter.MeasurePeriod(false).Width)
            };
        }

        private int AccountNoteHeight()
        {
            var text = ((PetroXLabeledField)accountNotes.Item.Control).InputControl;
            return Math.Max(S(30), text.Font.Height * 2 + text.Padding.Vertical + S(4));
        }

        private int ArrangeAccountMaintenance(int width, bool apply)
        {
            int bottom;
            if (MatchingAccounts) bottom = ArrangeMatchingAccount(width, apply);
            else if (passwordReset != null) bottom = ArrangeUserFields(width, apply);
            else if (AccountCeilings)
            {
                int noteTop = ArrangeCeilingRows(width, apply);
                bottom = PlaceAccountNotes(0, noteTop, width, AccountNoteHeight(), apply);
            }
            else
            {
                int gap = S(6);
                int left = Math.Max(1, (width - gap) / 2);
                int right = Math.Max(1, width - left - gap);
                bottom = ArrangeAccountColumn(accountFields, left + gap, right, 0, apply);
                bottom = Math.Max(bottom, PlaceAccountNotes(0, 0, left, Math.Max(bottom, AccountNoteHeight()), apply));
            }
            return ArrangeFieldActions(accountActions, width, bottom + S(9), apply, PinAccountExit, AccountActionMinimum);
        }

        private int[] CeilingColumnMinimums() => new[]
        {
            new[] { accountFields[0], accountFields[2], accountFields[4] }.Max(InformationFieldWidth),
            new[] { accountFields[1], accountFields[3], accountFields[5] }.Max(InformationFieldWidth)
        };

        private int ArrangeCeilingRows(int width, bool apply)
        {
            int gap = S(4);
            var minimums = CeilingColumnMinimums();
            if (width < minimums.Sum() + gap)
                return ArrangeAccountColumn(accountFields, 0, width, 0, apply) + RowGap(5);

            var widths = InformationWidths(new[] { 54, 46 }, minimums, width - gap);
            int top = 0;
            for (int i = 0; i < accountFields.Length; i += 2)
            {
                Slot right = accountFields[i], left = accountFields[i + 1];
                int height = Math.Max(RowHeight(right, widths[0]), RowHeight(left, widths[1]));
                if (apply)
                {
                    right.SetBounds(widths[1] + gap, top, widths[0], height);
                    left.SetBounds(0, top, widths[1], height);
                }
                top += height + RowGap(5);
            }
            return top;
        }

        private int[] UserColumnMinimums() => new[]
        {
            Math.Max(InformationFieldWidth(accountFields[0]), InformationFieldWidth(accountNotes)),
            Math.Max(InformationFieldWidth(accountFields[1]), passwordReset.Included ? CommandWidth(passwordReset) : 0)
        };

        private int ArrangeUserFields(int width, bool apply)
        {
            int gap = S(6);
            var minimums = UserColumnMinimums();
            bool stack = width < minimums.Sum() + gap;
            int[] widths = stack ? new[] { width, width } :
                InformationWidths(new[] { 51, 49 }, minimums, width - gap);
            int right = stack ? 0 : widths[1] + gap;
            int notesTop = ArrangeAccountColumn(new[] { accountFields[0] }, right, widths[0], 0, apply) + S(3);
            int leftTop = stack ? notesTop + AccountNoteHeight() + gap : 0;
            int leftBottom = ArrangeAccountColumn(accountFields.Skip(1).ToArray(), 0, widths[1], leftTop, apply);
            if (passwordReset.Included)
            {
                leftBottom += S(3);
                int height = RowHeight(passwordReset, widths[1]);
                if (apply) passwordReset.SetBounds(0, leftBottom, widths[1], height);
                leftBottom += height;
            }
            int notesHeight = stack ? AccountNoteHeight() : Math.Max(AccountNoteHeight(), leftBottom - notesTop);
            return Math.Max(leftBottom, PlaceAccountNotes(right, notesTop, widths[0], notesHeight, apply));
        }

        private int ArrangeMatchingAccount(int width, bool apply)
        {
            int gap = S(4);
            var minimums = MatchingColumnMinimums();
            if (width - 2 * gap < minimums.Sum())
            {
                int bottom = ArrangeAccountColumn(accountFields, 0, width, 0, apply);
                return PlaceAccountNotes(0, bottom + gap, width, AccountNoteHeight(), apply);
            }
            var sizes = InformationWidths(new[] { 39, 21, 40 }, minimums, width - 2 * gap);
            var first = accountFields.Take(3).ToArray();
            int height = first.Select((slot, i) => RowHeight(slot, sizes[i])).Max();
            if (apply)
            {
                int right = width;
                for (int i = 0; i < first.Length; i++)
                {
                    right -= sizes[i];
                    first[i].SetBounds(right, 0, sizes[i], height);
                    right -= gap;
                }
            }
            int top = height + gap;
            int dateBottom = ArrangeAccountColumn(accountFields.Skip(3).ToArray(), 0, sizes[2], top, apply);
            int notesLeft = sizes[2] + gap;
            return Math.Max(dateBottom, PlaceAccountNotes(notesLeft, top, width - notesLeft,
                Math.Max(dateBottom - top, AccountNoteHeight()), apply));
        }

        private int ArrangeAccountColumn(Slot[] fields, int left, int width, int top, bool apply)
        {
            int bottom = top;
            foreach (var slot in fields.Where(slot => slot.Included))
            {
                if (bottom > top) bottom += S(3);
                int fieldWidth = width;
                int height = RowHeight(slot, width);
                if (slot.Item.Control is PetroXPeriodField filter)
                {
                    bool stack = filter.MeasurePeriod(false).Width > width;
                    var size = filter.MeasurePeriod(stack);
                    fieldWidth = Math.Min(width, size.Width);
                    height = size.Height;
                    if (apply && filter.StackInputs != stack)
                    {
                        filter.StackInputs = stack;
                        filter.RefreshPeriod();
                    }
                }
                if (apply) slot.SetBounds(left + width - fieldWidth, bottom, fieldWidth, height);
                bottom += height;
            }
            return bottom;
        }

        private int PlaceAccountNotes(int left, int top, int width, int height, bool apply)
        {
            if (!accountNotes.Included) return top;
            if (apply) accountNotes.SetBounds(left, top, width, height);
            return top + height;
        }

        private int AccountActionMinimum => MatchingAccounts ? S(98) : AccountCeilings ? S(88) : 0;
        private int AccountButtonWidth(Slot slot) => Math.Max(AccountActionMinimum, CommandWidth(slot));

        private int ArrangeFieldActions(Slot[] actions, int width, int top, bool apply, bool pinExit = false, int minimumWidth = 0)
        {
            var active = actions.Where(slot => slot.Included).ToArray();
            if (active.Length == 0) return top;
            int gap = S(4), available = width - gap * (active.Length - 1);
            var widths = active.Select(slot => Math.Max(minimumWidth, CommandWidth(slot))).ToArray();
            var weights = active.Select(_ => 1).ToArray();
            if (available < widths.Sum()) return ArrangeInformationRow((active, weights), width, top, apply) - RowGap(5);
            if (!pinExit && PetroXDisplay.Current.ButtonFillAvailableSpace)
                widths = InformationWidths(weights, widths, available);
            int height = active.Select((slot, i) => RowHeight(slot, widths[i])).Max();
            if (apply)
            {
                int right = width;
                for (int i = 0; i < active.Length; i++)
                {
                    right -= widths[i];
                    int left = pinExit && Kind(active[i].Item.Control) == "exit" ? 0 : right;
                    active[i].SetBounds(left, top, widths[i], height);
                    right -= gap;
                }
            }
            return top + height;
        }
    }
}
