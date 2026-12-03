using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using Wpf = System.Windows;
using WpfControls = System.Windows.Controls;

internal static partial class MenuLayoutRegression
{
    private static Rectangle JournalSlotBounds(Form form, string name)
    {
        Control control = Named(form, name);
        while (control.Parent != null && control.GetType().Name != "Slot") control = control.Parent;
        return control.RectangleToScreen(control.ClientRectangle);
    }

    private static void JournalEntryLayouts(string output)
    {
        TypeOf("PetroXDpi").GetField("<SystemDpi>k__BackingField", flags).SetValue(null, 96);
        foreach (string name in new[] { "dataAcess.forms.frmMixTies", "dataAcess.forms.frmFirstAmounts" })
        using (Form host = new Form { ClientSize = new Size(1280, 720), ShowInTaskbar = false, Opacity = 0, AutoScaleMode = AutoScaleMode.None, StartPosition = FormStartPosition.Manual, Location = new Point(-30000, -30000) })
        using (Form form = Construct(name))
        {
            RemoveBusinessEvents(form);
            Control[] original = All(form).ToArray();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.WindowState = FormWindowState.Normal;
            form.MinimumSize = Size.Empty;
            form.Dock = DockStyle.Fill;
            host.Controls.Add(form);
            ShowGeometryOnly(form, host);
            form.WindowState = FormWindowState.Normal;
            foreach (int width in new[] { 1280, 1600 })
            foreach (float points in new[] { 9f, 14f, 18f, 9f })
            {
                host.ClientSize = new Size(width, 900);
                Apply(form, points);
                Func<string, Rectangle> bounds = key => JournalSlotBounds(form, key);
                string context = name + " " + width + "/" + points;
                Rectangle amount = bounds("txtAmount"), currency = bounds("cmbCurrencies"), type = bounds("cmbType"), account = bounds("txtAccount");
                Rectangle exchange = bounds("txtExchangePrice"), value = bounds("txtValue"), notes = bounds("txtnotes");
                Check(new[] { currency, type, account }.All(rectangle => rectangle.Top == amount.Top), context + ": amount row");
                Check(new[] { value, notes }.All(rectangle => rectangle.Top == exchange.Top), context + ": notes row");
                Check(amount.Left == exchange.Left && amount.Width == exchange.Width, context + ": exchange aligned with amount");
                Check(currency.Width == type.Width, context + ": entry type matches currency width");
                Check(value.Left == type.Left && value.Right == currency.Right, context + ": value spans currency and entry type");
                Check(notes.Left == account.Left && notes.Right == account.Right, context + ": notes aligned with account");
                Check(account.Width > currency.Width && account.Right < type.Left && type.Right < currency.Left, context + ": RTL field order");
                Rectangle[] actions = new[] { "btnAdd", "btnEdit", "btnDelete", "buttonX13", "btnClose" }.Select(bounds).ToArray();
                Check(actions.All(rectangle => rectangle.Top == actions[0].Top && rectangle.Top > notes.Bottom), context + ": footer commands");
                Check(actions.Zip(actions.Skip(1), (right, left) => left.Right <= right.Left).All(ordered => ordered), context + ": command order");
                foreach (string key in new[] { "buttonX11", "buttonX4", "buttonX10", "buttonX12" })
                    Check(Named(form, key).Width >= 40, context + ": complete navigation icon " + key);
                Control mode = Named(form, "cmbShow"), date = Named(form, "dtp_show");
                Rectangle modeBounds = mode.RectangleToScreen(mode.ClientRectangle);
                Rectangle dateBounds = date.RectangleToScreen(date.ClientRectangle);
                Check(modeBounds.Bottom <= dateBounds.Top && Math.Abs(modeBounds.Left - dateBounds.Left) <= 3 && modeBounds.Top >= actions[0].Top, context + ": stacked date controls");
                Rectangle posted = bounds("chkDepit"), unposted = bounds("chkNotDepit");
                Check(posted.Bottom <= unposted.Top && posted.Left == unposted.Left && posted.Top >= actions[0].Top, context + ": stacked status controls");
                Control titleControl = Named(form, "recordTitle");
                Rectangle bill = bounds("txtBillNumber"), title = titleControl.RectangleToScreen(titleControl.ClientRectangle);
                Check(bill.Top < posted.Top && bill.Top - title.Bottom < 24, context + ": no old status row above fields");
                var slots = All(form).Where(control => control.GetType().Name == "Slot" && control.Visible).ToArray();
                foreach (Control slot in slots)
                    Check(!slots.Any(other => other != slot && other.Parent == slot.Parent && other.Bounds.IntersectsWith(slot.Bounds)), context + ": nonoverlapping " + slot.Controls[0].Name);
                Check(original.All(control => !control.IsDisposed && All(form).Contains(control)), context + ": original controls retained");
                if (points == 9) Capture(form, output, name + "-" + width);
            }
            host.Hide();
        }
        QuickSalesNoteLayout(output);
    }

    private static void QuickSalesNoteLayout(string output)
    {
        Type gridType = Assembly.LoadFrom(Path.Combine(Path.GetDirectoryName(product.Location), "DevComponents.DotNetBar2.dll"))
            .GetType("DevComponents.DotNetBar.Controls.DataGridViewX", true);
        using (Control history = (Control)Activator.CreateInstance(gridType))
        using (Control pumps = (Control)Activator.CreateInstance(gridType))
        {
            var view = (WpfControls.UserControl)Activator.CreateInstance(TypeOf("PL.QuickSalesView"), flags, null, new object[] { history, pumps }, null);
            var page = view.GetType().GetProperty("Page", flags).GetValue(view, null);
            var window = new Wpf.Window { Width = 1280, Height = 720, Left = -30000, Top = -30000, ShowInTaskbar = false, Content = view };
            try
            {
                window.Show();
                foreach (float points in new[] { 9f, 18f, 9f })
                {
                    object preferences = Call("DisplayPreferences", "CreateDefaults");
                    foreach (string category in new[] { "Label", "TextBox", "ComboBox", "DateTime", "Title", "Button" })
                    {
                        object style = preferences.GetType().GetProperty(category).GetValue(preferences, null);
                        style.GetType().GetProperty("FontSize").SetValue(style, points, null);
                    }
                    Call("RecordDisplay", "Apply", page, preferences);
                    window.UpdateLayout();
                    Application.DoEvents();
                    Func<string, Wpf.FrameworkElement> field = key => (Wpf.FrameworkElement)((Wpf.FrameworkElement)view.FindName(key)).Parent;
                    Func<Wpf.FrameworkElement, Wpf.Rect> rectangle = element => element.TransformToAncestor(view).TransformBounds(new Wpf.Rect(element.RenderSize));
                    Wpf.Rect notes = rectangle(field("Notes")), worker = rectangle(field("Worker")), material = rectangle(field("Material"));
                    Check(Math.Abs(notes.Top - worker.Top) < 1 && Math.Abs(notes.Bottom - material.Bottom) < 1, "quick sales " + points + ": notes spans worker and material");
                    var editor = (WpfControls.TextBox)view.FindName("Notes");
                    Check(editor.AcceptsReturn && editor.ActualHeight > worker.Height, "quick sales " + points + ": multiline notes fills available height");
                    editor.Text = new string('x', 5000);
                    window.UpdateLayout();
                    Check(Math.Abs(rectangle(field("Notes")).Height - notes.Height) < 1, "quick sales " + points + ": long note preserves row height");
                    editor.Clear();
                    if (points == 9)
                    {
                        var image = new System.Windows.Media.Imaging.RenderTargetBitmap((int)view.ActualWidth, (int)view.ActualHeight, 96, 96, System.Windows.Media.PixelFormats.Pbgra32);
                        image.Render(view);
                        var encoder = new System.Windows.Media.Imaging.PngBitmapEncoder();
                        encoder.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(image));
                        using (var stream = File.Create(Path.Combine(output, "quick-sales-notes.png"))) encoder.Save(stream);
                    }
                }
            }
            finally { window.Close(); }
        }
    }
}
