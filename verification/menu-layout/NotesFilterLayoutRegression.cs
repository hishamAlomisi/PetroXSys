using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

internal static partial class MenuLayoutRegression
{
    private static void NotesFilterLayoutCases(string output)
    {
        TypeOf("PetroXDpi").GetField("<SystemDpi>k__BackingField", flags).SetValue(null, 96);
        NotesFilterCase("frmSettlement", "cmbPaidAccount", output);
        NotesFilterCase("frmSpendMaterial", null, output);
    }

    private static void NotesFilterCase(string name, string upperField, string output)
    {
        using (var form = Construct(name))
        using (var host = new Form { ClientSize = new Size(1280, 720), ShowInTaskbar = false, Opacity = 0,
            StartPosition = FormStartPosition.Manual, Location = new Point(-30000, -30000) })
        {
            RemoveBusinessEvents(form);
            form.TopLevel = false;
            form.WindowState = FormWindowState.Normal;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            host.Controls.Add(form);
            var note = (TextBoxBase)Named(form, "txtNote");
            var mode = (ComboBox)Named(form, "cmbShow");
            var date = (DateTimePicker)Named(form, "dtp_show");
            // Fill a UI-only lookup in place of the production filter bindings.
            mode.Items.Clear();
            mode.Items.AddRange(new object[] { "عرض حسب تاريخ", "عرض كافة السجلات" });
            mode.SelectedIndex = 0;
            date.Value = new DateTime(2026, 12, 5);
            Apply(form, 9);
            ShowGeometryOnly(form, host);
            Func<Control, Rectangle> rect = control => control.RectangleToScreen(control.ClientRectangle);
            foreach (var size in new[] { new Size(1280, 720), new Size(900, 650) })
            foreach (float points in new[] { 9f, 14f })
            {
                host.ClientSize = size;
                form.Bounds = host.ClientRectangle;
                Apply(form, points);
                string context = name + " " + size.Width + "/" + points;
                Rectangle notes = rect(note.Parent), filter = rect(mode.Parent);
                Rectangle modeBox = rect(mode), dateBox = rect(date);
                var caption = note.Parent.Controls.Cast<Control>().First(c => c is Label && c.Text.Contains("ملاحظ"));
                Rectangle label = rect(caption);
                var grid = All(form).OfType<DataGridView>().Single();
                Check(note.Multiline && notes.Height >= 2 * Math.Min(modeBox.Height, dateBox.Height) - 2 &&
                    Math.Abs(rect(note).Height - label.Height) <= 4, context + " notes occupy both rows " + notes + " editor=" + rect(note));
                Check(filter.Right <= notes.Left && Math.Abs(filter.Bottom - notes.Bottom) <= 4 &&
                    filter.Top > notes.Top + note.Font.Height, context + " filter aligns to the bottom of the notes " + filter + " / " + notes);
                Check(mode.Parent == date.Parent && dateBox.Right <= modeBox.Left &&
                    Math.Abs(modeBox.Top - dateBox.Top) <= 4 &&
                    VisibleClip(mode, form).Contains(modeBox) && VisibleClip(date, form).Contains(dateBox),
                    context + " filter mode and date share a reachable single line");
                if (upperField != null)
                {
                    Control aboveField = Named(form, upperField).Parent;
                    Rectangle above = rect(aboveField);
                    Control aboveCaption = aboveField.Controls.OfType<Label>().First();
                    Check(Math.Abs(notes.Left - above.Left) <= 3 && Math.Abs(notes.Right - above.Right) <= 3 &&
                        Math.Abs(label.Left - rect(aboveCaption).Left) <= 3, context + " notes and caption align with the account above");
                    mode.SelectedIndex = 1;
                    Application.DoEvents();
                    Check(rect(mode.Parent) == filter && rect(note.Parent) == notes, context + " changing filter mode retains the layout");
                    mode.SelectedIndex = 0;
                }
                Check(rect(grid).Top > notes.Bottom && rect(grid).Width >= size.Width - 40 && rect(grid).Bottom >= rect(form).Bottom - 21 &&
                    rect(grid).Height >= 160, context + " ledger occupies the remaining tab space");
                if (size.Width == 1280 && points == 9) Capture(form, output, form.Name + "-notes");
            }
        }
    }
}
