using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using dataAcess.Presentation;

namespace Station_System
{
    internal static class RecordTabOrder
    {
        private sealed class Target
        {
            public Control Editor;
            public bool Field;
            public int Priority, Column, Row, Right;
        }

        internal static void Start(Form form)
        {
            if (form.ContainsFocus && ScreenNavigation.Start(form)) return;
            if (form.ContainsFocus) Navigate(form, false, true);
        }

        internal static bool Move(Form form, bool backwards) => ScreenNavigation.MoveNative(form, backwards) || Navigate(form, backwards, false);

        internal static IReadOnlyList<NavigationField> Describe(Form form)
        {
            var targets = new List<Target>();
            Collect(form, targets, null, true);
            return targets.OrderBy(target => target.Priority).ThenByDescending(target => target.Column)
                .ThenBy(target => target.Row).ThenByDescending(target => target.Right)
                .Select(target => ScreenFieldNavigation.Describe(form, target.Editor, target.Field,
                    backwards => CanLeave(target.Editor, backwards))).ToArray();
        }

        private static bool CanLeave(Control editor, bool backwards)
        {
            if (!(editor is DataGridView grid) || grid.ReadOnly || grid.StandardTab || grid.CurrentCell == null) return true;
            var edge = backwards ? grid.Columns.GetFirstColumn(DataGridViewElementStates.Visible)
                : grid.Columns.GetLastColumn(DataGridViewElementStates.Visible, DataGridViewElementStates.None);
            return !grid.IsCurrentCellInEditMode && grid.CurrentCell.OwningColumn == edge &&
                grid.CurrentCell.RowIndex == (backwards ? 0 : grid.Rows.Count - 1);
        }

        private static bool Navigate(Form form, bool backwards, bool opening)
        {
            if (!RecordFormLayout.IsInstalled(form) || RecordFormLayout.IsReport(form)) return false;
            var targets = new List<Target>();
            Collect(form, targets, null);
            if (!targets.Any(t => t.Priority == 0)) return false;
            var order = targets.OrderBy(t => t.Priority).ThenByDescending(t => t.Column)
                .ThenBy(t => t.Row).ThenByDescending(t => t.Right).Select(t => t.Editor).ToList();
            int current = order.FindIndex(c => c.Focused || c.ContainsFocus);
            if (opening)
            {
                if (targets.Any(t => t.Priority == 0 && t.Editor.ContainsFocus) || !targets.Any(t => t.Priority == 1)) return false;
                order[0].Select();
                return true;
            }
            if (current >= 0 && order[current] is DataGridView grid && !grid.ReadOnly &&
                !grid.StandardTab && grid.CurrentCell != null)
            {
                // Let the grid traverse its cells until the user reaches the edge.
                var edge = backwards ? grid.Columns.GetFirstColumn(DataGridViewElementStates.Visible)
                    : grid.Columns.GetLastColumn(DataGridViewElementStates.Visible, DataGridViewElementStates.None);
                if (grid.IsCurrentCellInEditMode || grid.CurrentCell.OwningColumn != edge ||
                    grid.CurrentCell.RowIndex != (backwards ? 0 : grid.Rows.Count - 1)) return false;
            }
            int index = current < 0 ? (backwards ? order.Count - 1 : 0) :
                (current + (backwards ? -1 : 1) + order.Count) % order.Count;
            order[index].Select();
            return true;
        }

        private static Rectangle ScreenBounds(Control control)
        {
            if (!control.IsHandleCreated && control is ComboBox combo && combo.DisplayMember == "accountName" && IsVoucherSource(combo))
            {
                // Hidden WinForms siblings can be parked in the same native window before their parent has a handle.
                var peer = combo.Parent?.Controls.OfType<ComboBox>().FirstOrDefault(candidate => candidate.IsHandleCreated &&
                    candidate.GetType() == combo.GetType() && candidate.DropDownStyle == combo.DropDownStyle &&
                    candidate.DrawMode == combo.DrawMode && candidate.FlatStyle == combo.FlatStyle && candidate.RightToLeft == combo.RightToLeft);
                if (peer != null)
                {
                    var bounds = peer.ClientRectangle;
                    bounds.Offset(combo.Left - peer.Left, combo.Top - peer.Top);
                    bounds.Width += combo.Width - peer.Width;
                    bounds.Height += combo.Height - peer.Height;
                    return peer.RectangleToScreen(bounds);
                }
            }
            return control.RectangleToScreen(control.ClientRectangle);
        }

        private static bool IsVoucherSource(Control control)
        {
            for (Control ancestor = control; ancestor != null; ancestor = ancestor.Parent)
                if (ancestor.Name == "voucherDataSources") return true;
            return false;
        }

        private static void Collect(Control parent, List<Target> targets, PetroXLabeledField field, bool includeUnavailable = false)
        {
            foreach (Control c in parent.Controls)
            {
                if ((!includeUnavailable && (!c.Visible || !c.Enabled)) || c is Form || c is NativeFieldPin || c is System.Windows.Forms.Integration.ElementHost) continue;
                if (c is PetroXLabeledField labeled) { Collect(labeled, targets, labeled, includeUnavailable); continue; }
                bool action = RecordFormLayout.IsAction(c);
                bool auxiliary = c is NativeFieldPin || field is PetroXPeriodField || c is DataGridView ||
                    c is TreeView || c is ListView || c is TabControl || c is DevComponents.DotNetBar.SuperTabControl ||
                    c.Name == "chkWithMyData" || (c is CheckBox && c.Text.Contains("المستخدم"));
                bool input = c is TextBoxBase || c is ListControl || c is UpDownBase || c is DateTimePicker ||
                    c is CheckBox || c is RadioButton || c is DevComponents.DotNetBar.Controls.CheckBoxX;
                if ((input || action || auxiliary) && (includeUnavailable || c.CanSelect) && (c.TabStop || input && !auxiliary || c is DataGridView && (includeUnavailable || c.ContainsFocus)) &&
                    !(c is TextBoxBase text && text.ReadOnly) && !(c is UpDownBase spin && spin.ReadOnly))
                {
                    int priority = auxiliary ? 2 : action ? 1 : 0;
                    Control anchor = field ?? c;
                    if (RecordFieldBoard.IsSingleEditorHost(anchor.Parent)) anchor = anchor.Parent;
                    var bounds = ScreenBounds(anchor);
                    int column = bounds.Right;
                    if (anchor.Parent is RecordFieldBoard board) column = board.TabColumnRight(anchor);
                    else
                    {
                        for (var child = anchor; child.Parent != null && !(child.Parent is Form); child = child.Parent)
                            if (child.Parent is TableLayoutPanel table && table.ColumnCount > 1 &&
                                table.GetColumnSpan(child) < table.ColumnCount)
                                column = ScreenBounds(child).Right;
                    }
                    var editorBounds = ScreenBounds(c);
                    targets.Add(new Target { Editor = c, Field = input && !action, Priority = priority, Column = priority == 0 ? column : 0,
                        Row = field != null && field.StackInputs ? editorBounds.Top : bounds.Top, Right = editorBounds.Right });
                }
                if ((!input && !action && !(c is DataGridView || c is TreeView || c is ListView)) && c.HasChildren)
                    Collect(c, targets, field, includeUnavailable);
            }
        }
    }
}
