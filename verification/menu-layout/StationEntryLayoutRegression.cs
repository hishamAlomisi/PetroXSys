using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

internal static partial class MenuLayoutRegression
{
    private static void StationEntryCases(string output)
    {
        TypeOf("PetroXDpi").GetField("<SystemDpi>k__BackingField", flags).SetValue(null, 96);
        StationEntryCase("frmChangePrices",
            new[] { "cmbMored", "txtQuantity", "txtNewPrice", "txtDeffAmount", "txtDeptAmount", "txtPaidAmount", "txtNote" },
            new[] { "cmbMaterial", "txtCurrentPrice", "txtDeffPrice", "cmbCurrencies", "cmbAccount", "cmbPaidAccount", "dtp" },
            new[] { "btnAddPump", "btnPumpDelete", "btnPumpEdit", "btnPumpRef", "buttonX4" }, output);
        StationEntryCase("frm_TanksSetup",
            new[] { "txtTankName", "numCapacity" }, new[] { "cmbMaterial", "numAvailable" },
            new[] { "btnSave", "btnEdit", "btnDelete", "btnRefresh", "btnClose" }, output);
        StationEntryCase("frmFirstAmountMaterials",
            new[] { "cmbMaterial", "dtp", "cmbFirstAccountId", "txtNote" },
            new[] { "txtQuantity", "txtBuyPrice", "txtAmount", "cmbShow" },
            new[] { "btnAddPump", "btnPumpEdit", "btnPumpDelete", "btnPumpRef", "buttonX4" }, output);
    }

    private static void StationEntryCase(string name, string[] right, string[] left, string[] actions, string output)
    {
        bool tanks = name == "frm_TanksSetup";
        using (var form = Construct(name))
        using (var host = new Form { ClientSize = new Size(1280, 720), ShowInTaskbar = false, Opacity = 0,
            StartPosition = FormStartPosition.Manual, Location = new Point(-30000, -30000) })
        {
            RemoveBusinessEvents(form);
            form.WindowState = FormWindowState.Normal;
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.MinimumSize = Size.Empty;
            form.Dock = DockStyle.Fill;
            host.Controls.Add(form);
            var originals = All(form).ToArray();
            var grid = (DataGridView)Named(form, tanks ? "gridTanks" : "dgvPumps");
            if (!tanks)
            {
                var period = (ComboBox)Named(form, "cmbShow");
                period.Items.AddRange(new[] { "عرض حسب تاريخ", "عرض الكل" });
                period.SelectedIndex = 0;
            }
            Apply(form, 9);
            ShowGeometryOnly(form, host);
            Func<Control, Rectangle> rect = control => control.RectangleToScreen(control.ClientRectangle);
            Func<string, Rectangle> field = editor => rect(Named(form, editor).Parent);
            Check(!All(form).Any(c => c is TableLayoutPanel || c is FlowLayoutPanel), name + " uses shared fields without legacy layouts");
            Check(originals.All(c => All(form).Contains(c)), name + " retains the original controls");
            Check(form.AcceptButton == Named(form, actions[0]), name + " keeps its default action");

            foreach (var size in new[] { new Size(1280, 720), new Size(900, 650) })
            foreach (float points in new[] { 9f, 14f })
            {
                host.ClientSize = size;
                form.Bounds = host.ClientRectangle;
                Apply(form, points);
                string context = name + " " + size.Width + "/" + points;
                var card = rect(Named(form, "recordTitle"));
                Check(form.ClientSize == size && !form.HorizontalScroll.Visible && !form.VerticalScroll.Visible,
                    context + " fills its tab without page scroll");
                Check(Math.Abs(card.Left + card.Right - rect(form).Left - rect(form).Right) <= 2, context + " heading is centered");
                for (int i = 0; i < right.Length; i++)
                {
                    Rectangle first = field(right[i]), second = field(left[i]);
                    Check(first.Left > second.Right && Math.Abs(first.Top - second.Top) <= 2 &&
                        first.Right == field(right[0]).Right && second.Right == field(left[0]).Right,
                        context + " paired row " + right[i] + " " + first + " " + second);
                }
                foreach (string editorName in right.Concat(left).Where(n => n != "txtNote" && n != "cmbShow"))
                {
                    Control editor = Named(form, editorName);
                    Check(editor.Parent.Name == "field_" + editorName && VisibleClip(editor, form).Contains(rect(editor)) &&
                        editor.Height <= editor.Font.Height + editor.Padding.Vertical + 16,
                        context + " original single-line editor is fully visible " + editorName + " bounds=" + rect(editor) +
                        " clip=" + VisibleClip(editor, form) + " field=" + rect(editor.Parent) + " font height=" + editor.Font.Height);
                }
                var commandBounds = actions.Select(n => rect(Named(form, n))).ToArray();
                Check(commandBounds.All(bounds => bounds.Top == commandBounds[0].Top) &&
                    commandBounds.Zip(commandBounds.Skip(1), (one, two) => two.Right <= one.Left).All(ordered => ordered) &&
                    actions.All(n => VisibleClip(Named(form, n), form).Contains(rect(Named(form, n)))),
                    context + " actions retain reference order and fit in one row");
                Rectangle page = rect(form), records = rect(grid);
                Check(records.Top >= commandBounds[0].Bottom && records.Height >= 100 && page.Contains(records) &&
                    records.Left - page.Left <= 20 && page.Right - records.Right <= 20 && page.Bottom - records.Bottom <= 20,
                    context + " grid fills the remaining area " + records);
                if (tanks)
                {
                    Control fetch = Named(form, "btnFetchStock"), available = Named(form, "numAvailable");
                    Rectangle status = rect(Named(form, "lblStatus"));
                    Check(fetch.Parent == available.Parent && rect(fetch).Right <= rect(available).Left &&
                        VisibleClip(fetch, form).Contains(rect(fetch)), context + " original stock lookup is inside the quantity field");
                    Check(status.Top >= commandBounds[0].Bottom && status.Bottom <= records.Top,
                        context + " status stays below actions and above the grid");
                }
                else
                {
                    var filter = (ComboBox)Named(form, "cmbShow");
                    var filterDate = (DateTimePicker)Named(form, "dtp_show");
                    Rectangle filterBounds = field("cmbShow"), notes = field("txtNote");
                    Check(filter.Parent == filterDate.Parent && rect(filterDate).Right <= rect(filter).Left &&
                        VisibleClip(filter, form).Contains(rect(filter)) && VisibleClip(filterDate, form).Contains(rect(filterDate)),
                        context + " period selection and its full date appear together");
                    Check(((TextBoxBase)Named(form, "txtNote")).Multiline && notes.Top <= filterBounds.Top &&
                        notes.Bottom >= filterBounds.Bottom && notes.Height >= 2 * field(right[0]).Height - 4,
                        context + " notes span two rows alongside the filter " + notes);
                    filter.SelectedIndex = 1;
                    Application.DoEvents();
                    Check(field("cmbShow") == filterBounds, context + " period stays in place when mode changes");
                    filter.SelectedIndex = 0;
                }
                if (size.Width == 1280 && points == 9) Capture(form, output, name);
            }
            if (name == "frmFirstAmountMaterials")
            {
                Control quantity = Named(form, "txtQuantity");
                dataAcess.Presentation.NativeInputState.Register(quantity, () => true);
                quantity.Text = "10";
                Named(form, "txtBuyPrice").Text = "4";
                dataAcess.Presentation.NativeInputState.Register(quantity, () => false);
                Check(Named(form, "txtAmount").Text == "40", name + " quantity and price still calculate the value");
                var distribution = Named(form, "btnTankDistribution");
                Check(!distribution.Visible, name + " distribution starts hidden without a saved balance");
                form.GetType().GetField("EntryID", flags).SetValue(form, "1");
                form.GetType().GetMethod("UpdateTankDistributionButton", flags).Invoke(form, null);
                Application.DoEvents();
                Check(distribution.Visible && distribution.Enabled && VisibleClip(distribution, form).Contains(rect(distribution)) &&
                    rect(distribution).Right <= field("txtNote").Left && rect(distribution).Bottom <= rect(Named(form, actions[0])).Top,
                    name + " saved balance can open its tank distribution");
            }
            if (name == "frmChangePrices")
            {
                Named(form, "txtQuantity").Text = "10";
                Named(form, "txtCurrentPrice").Text = "3";
                Named(form, "txtNewPrice").Text = "5";
                Named(form, "txtDeptAmount").Text = "7";
                Check(Named(form, "txtDeffPrice").Text == "2" && Named(form, "txtDeffAmount").Text == "20" &&
                    Named(form, "txtPaidAmount").Text == "13", name + " price, amount and remaining value still calculate");
            }
            ((IButtonControl)Named(form, actions.Last())).PerformClick();
            Check(form.IsDisposed, name + " close invokes the original action");
        }
    }
}
