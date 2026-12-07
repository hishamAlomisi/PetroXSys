using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

internal static partial class MenuLayoutRegression
{
    private static void PersonalInformationCases(string output)
    {
        TypeOf("PetroXDpi").GetField("<SystemDpi>k__BackingField", flags).SetValue(null, 96);
        using (var form = Construct("frm_PersonalInfo"))
        using (var host = new Form { ClientSize = new Size(1280, 720), ShowInTaskbar = false, Opacity = 0,
            StartPosition = FormStartPosition.Manual, Location = new Point(-30000, -30000) })
        {
            RemoveBusinessEvents(form);
            form.WindowState = FormWindowState.Normal;
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            host.Controls.Add(form);
            var originals = All(form).ToArray();
            Apply(form, 9);
            ShowGeometryOnly(form, host);
            var surface = Named(form, "recordFormSurface");
            var grid = Named(form, "dgv_currency");
            var exit = (Button)Named(form, "button5");
            Func<Control, Rectangle> rect = c => c.RectangleToScreen(c.ClientRectangle);
            Func<string, Rectangle> field = name => rect(Named(form, name).Parent);
            var rows = new[]
            {
                new[] { "cmb_type", "cmb_country", "cmb_styeType", "txt_identfy" },
                new[] { "txt_name", "cmb_nationality", "txt_phone" },
                new[] { "txt_Address", "txt_Tell" },
                new[] { "txt_Email", "txt_fax" },
                new[] { "txt_cardID", "cmb_cardtype", "dtp_product", "cmb_ProduceTarget" },
                new[] { "txt_notes" }
            };
            var actions = new[] { "btn_add", "btn_update", "btn_delete", "button1", "button4", "button3", "button5" };
            Check(originals.All(control => !control.IsDisposed && All(form).Contains(control)), "account information keeps its original controls");
            Check(!All(form).Any(control => control is TableLayoutPanel || control is GroupBox),
                "account information uses the shared compound fields");
            Check(form.AcceptButton == Named(form, "btn_add") && form.CancelButton == exit, "default and cancel commands are preserved");
            Check(!Named(form, "button2").Visible, "action row matches the reference");
            Check(((TextBoxBase)Named(form, "txt_notes")).Multiline, "account notes accept multiple lines");

            foreach (var size in new[] { new Size(1280, 720), new Size(1050, 700) })
            foreach (float points in new[] { 9f, 14f })
            {
                host.ClientSize = size;
                form.Bounds = host.ClientRectangle;
                Apply(form, points);
                string context = size.Width + "/" + points;
                foreach (var row in rows)
                {
                    var bounds = row.Select(field).ToArray();
                    Check(bounds.All(item => Math.Abs(item.Top - bounds[0].Top) <= 1) &&
                        bounds.Zip(bounds.Skip(1), (right, left) => left.Right <= right.Left).All(ordered => ordered),
                        context + " right-to-left row " + row[0] + " " + string.Join(" ", bounds.Select(item => item.ToString())));
                }
                var heading = rect(Named(form, "identityHeading"));
                Check(heading.Top >= field("txt_Email").Bottom && heading.Bottom <= field("txt_cardID").Top,
                    context + " identity heading separates contact and identity fields");
                Check(Math.Abs(field("txt_identfy").Right - field("txt_phone").Right) <= 3 &&
                    Math.Abs(field("txt_phone").Right - field("txt_Tell").Right) <= 3 &&
                    field("txt_notes").Width >= rows[0].Sum(name => field(name).Width),
                    context + " contact fields align and notes span the entire card");
                var commands = actions.Select(name => rect(Named(form, name))).ToArray();
                Check(commands.All(command => command.Top == commands[0].Top && command.Top >= field("txt_notes").Bottom) &&
                    commands.Zip(commands.Skip(1), (right, left) => left.Right <= right.Left).All(ordered => ordered),
                    context + " seven actions share one row");
                var gridBounds = rect(grid);
                var pageBounds = rect(surface);
                Check(gridBounds.Top > commands[0].Bottom && gridBounds.Height >= 100 &&
                    gridBounds.Left - pageBounds.Left <= 18 && pageBounds.Right - gridBounds.Right <= 18 &&
                    pageBounds.Bottom - gridBounds.Bottom <= 18,
                    context + " records fill the remaining area");
                if (size.Width == 1280 && points == 9) Capture(form, output, "account-information");
            }
            exit.PerformClick();
            Check(form.IsDisposed, "exit invokes the original handler");
        }
    }
}
