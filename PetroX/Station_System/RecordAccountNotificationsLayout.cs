using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Station_System
{
    internal sealed partial class RecordFormLayout
    {
        private static void ComposeNotificationFields(Control root)
        {
            void Pair(string inputName, string captionName)
            {
                var input = root.Controls.Find(inputName, true).Single();
                AddEntryField(input.Parent, input, (Label)root.Controls.Find(captionName, true).Single());
            }

            Pair("cmbAccount", "lbl_cmbAccount");
            Pair("txtGroup", "lbl_txtGroup");
            Pair("txtPhone", "lbl_phoneEntry");
        }
    }

    internal sealed partial class RecordFieldBoard
    {
        private Slot[] notificationFields, notificationOptions, notificationActions;
        private Slot notificationIcon, notificationPrompt, documentsCaption, documentsList;
        private Slot phoneList, phoneListCaption, addPhone, removePhone, notificationsCaption, notificationsStatus;

        private void InitializeAccountNotifications()
        {
            var slots = lines.SelectMany(row => row).ToDictionary(
                slot => (slot.Item.Control as PetroXLabeledField)?.InputControl.Name ?? slot.Item.Control.Name);
            Slot[] Fields(params string[] names) => names.Select(name => slots[name]).ToArray();

            notificationFields = Fields("cmbAccount", "txtGroup", "txtPhone");
            notificationFields[0].FillHeight = notificationFields[1].FillHeight = true;
            notificationOptions = Fields("chkSms", "chkWhatsApp", "chkImage", "chkGroupOnly", "chkBalance");
            notificationActions = Fields("btnClose", "btnRefresh", "btnDelete", "btnEdit", "btnSave");
            notificationIcon = slots["notificationIcon"];
            notificationPrompt = slots["notificationPrompt"];
            documentsCaption = slots["notificationDocumentsCaption"];
            documentsList = slots["lstDocuments"];
            phoneList = slots["lstPhones"];
            phoneListCaption = slots["lbl_phoneList"];
            addPhone = slots["btnAddPhone"];
            removePhone = slots["btnRemovePhone"];
            notificationsCaption = slots["notificationRecordsCaption"];
            notificationsStatus = slots["lblStatus"];

            foreach (var slot in new[] { notificationPrompt, documentsCaption, phoneListCaption, notificationsCaption, notificationsStatus })
            {
                var label = (Label)slot.Item.Control;
                label.AutoSize = false;
                label.RightToLeft = RightToLeft.Yes;
                label.TextAlign = ContentAlignment.MiddleLeft;
            }
        }

        private int AccountNotificationsWidth()
        {
            int actions = notificationActions.Where(slot => slot.Included).Sum(CommandWidth) + 4 * S(4);
            return Math.Max(S(670), actions);
        }

        private int ArrangeAccountNotifications(int width, bool apply)
        {
            int gap = S(5);
            int fieldsMinimum = notificationFields.Take(2).Max(InformationFieldWidth) + S(30);
            bool beside = width >= fieldsMinimum + S(220) + gap;
            int documentWidth = beside ? Math.Min(width - fieldsMinimum - gap, width / 2) : width;
            int fieldLeft = beside ? documentWidth + gap : 0;
            int fieldWidth = width - fieldLeft;
            int top = 0;
            if (notificationIcon.Included)
            {
                int iconHeight = S(45), iconWidth = Math.Min(fieldWidth, S(50));
                if (apply) notificationIcon.SetBounds(width - iconWidth, 0, iconWidth, iconHeight);
                top += iconHeight;
            }
            top = ArrangeNotificationLabel(notificationPrompt, fieldLeft, fieldWidth, top, apply);
            top = ArrangeFieldRow(top + S(3), apply, (notificationFields[0], fieldLeft, fieldWidth));
            top = ArrangeFieldRow(top + S(3), apply, (notificationFields[1], fieldLeft, fieldWidth));

            int documentsTop = beside ? 0 : top + gap;
            int listTop = ArrangeNotificationLabel(documentsCaption, 0, documentWidth, documentsTop, apply);
            var checklist = (CheckedListBox)documentsList.Item.Control;
            int documentHeight = Math.Max(checklist.ItemHeight * Math.Min(5, checklist.Items.Count) + S(6), top - listTop);
            if (apply) documentsList.SetBounds(0, listTop, documentWidth, documentHeight);
            top = Math.Max(top, listTop + documentHeight) + gap;

            int buttonsWidth = Math.Min(Math.Max(1, width / 3), Math.Max(S(61), Math.Max(CommandWidth(addPhone), CommandWidth(removePhone))));
            int phoneLeft = buttonsWidth + gap;
            int phoneWidth = Math.Max(1, width - phoneLeft);
            top = ArrangeFieldRow(top, apply, (notificationFields[2], phoneLeft, phoneWidth), (addPhone, 0, buttonsWidth)) + S(2);

            var phoneField = (PetroXLabeledField)notificationFields[2].Item.Control;
            int captionLeft = width - notificationFields[2].Insets.Right - phoneField.LabelWidth;
            captionLeft = Math.Max(phoneLeft + 1, captionLeft);
            int listHeight = Math.Max(S(86), ((ListBox)phoneList.Item.Control).ItemHeight * 4 + S(6));
            if (apply)
            {
                phoneList.SetBounds(phoneLeft, top, Math.Max(1, captionLeft - phoneLeft - S(3)), listHeight);
                removePhone.SetBounds(0, top, buttonsWidth, RowHeight(removePhone, buttonsWidth));
            }
            int labelBottom = ArrangeNotificationLabel(phoneListCaption, captionLeft, Math.Max(1, phoneField.LabelWidth - 1), top, apply);
            top = Math.Max(top + listHeight, labelBottom);

            var options = (notificationOptions, notificationOptions.Select(InformationFieldWidth).ToArray());
            top = ArrangeInformationRow(options, width, top + S(3), apply);
            top = ArrangeFieldActions(notificationActions, width, top + S(2), apply);
            top = ArrangeNotificationLabel(notificationsCaption, 0, width, top + S(4), apply);
            return ArrangeNotificationLabel(notificationsStatus, 0, width, top, apply);
        }

        private int ArrangeNotificationLabel(Slot slot, int left, int width, int top, bool apply)
        {
            var label = (Label)slot.Item.Control;
            if (!slot.Included || string.IsNullOrWhiteSpace(label.Text))
            {
                if (apply) slot.Bounds = Rectangle.Empty;
                return top;
            }

            int textWidth = Math.Max(1, width - label.Padding.Horizontal - S(2));
            int height = TextRenderer.MeasureText(label.Text, label.Font, new Size(textWidth, int.MaxValue),
                TextFormatFlags.RightToLeft | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height + label.Padding.Vertical + S(2);
            if (apply) slot.SetBounds(left, top, width, height);
            return top + height;
        }
    }
}
