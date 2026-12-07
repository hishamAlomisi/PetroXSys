using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using dataAcess.Presentation;
using Wpf = System.Windows;
using Controls = System.Windows.Controls;
using Media = System.Windows.Media;
using Imaging = System.Windows.Media.Imaging;

internal static partial class MenuLayoutRegression
{
    private static void QuickSalesLayoutCases(string output)
    {
        TypeOf("PetroXDpi").GetField("<SystemDpi>k__BackingField", flags).SetValue(null, 96);
        using (var form = Construct("frmDailySalse3"))
        using (var host = new Form { ClientSize = new Size(1440, 770), ShowInTaskbar = false, Opacity = 0,
            StartPosition = FormStartPosition.Manual, Location = new Point(-30000, -30000) })
        {
            RemoveBusinessEvents(form);
            form.TopLevel = false;
            form.Dock = DockStyle.Fill;
            host.Controls.Add(form);
            var page = ((IRecordPageHost)form).Page;
            var view = form.GetType().GetField("view", flags).GetValue(form);
            var date = (DateSelector)view.GetType().GetField("InvoiceDate", flags).GetValue(view);
            var numberColumn = (Controls.ColumnDefinition)view.GetType().GetField("InvoiceNumberColumn", flags).GetValue(view);
            var dateColumn = (Controls.ColumnDefinition)view.GetType().GetField("InvoiceDateColumn", flags).GetValue(view);
            date.Value = new DateTime(2026, 12, 5);
            ShowGeometryOnly(form, host);

            foreach (int count in new[] { 1, 2, 3, 4, 5, 6, 7, 18 })
            {
                var materials = new DataTable();
                materials.Columns.Add("id", typeof(int));
                materials.Columns.Add("materialName", typeof(string));
                var names = new[] { "بنزين", "غاز", "سولار" };
                for (int index = 0; index < count; index++) materials.Rows.Add(index + 1, names[index % names.Length]);
                var totals = (Controls.UserControl)Activator.CreateInstance(TypeOf("PL.MaterialSalesTotals"), materials);
                page.SidePanel = totals;
                Apply(form, 9);
                var cards = (Controls.ItemsControl)totals.FindName("Materials");
                var scroll = (Controls.ScrollViewer)totals.Content;
                var bounds = Enumerable.Range(0, count).Select(index =>
                    SalesBounds(page, (Wpf.FrameworkElement)cards.ItemContainerGenerator.ContainerFromIndex(index))).ToArray();
                string context = count + " sales cards";
                for (int index = 1; index < count; index++)
                {
                    var first = bounds[index % 2];
                    Check(Math.Abs(bounds[index].Left - first.Left) <= 1 && Math.Abs(bounds[index].Width - first.Width) <= 1 &&
                        (index % 2 == 0 ? bounds[index].Top >= bounds[index - 2].Bottom - 1 :
                            Math.Abs(bounds[index].Top - bounds[index - 1].Top) <= 1 && bounds[index].Left >= bounds[index - 1].Right - 1),
                        context + " row and column for card " + index);
                }
                var sidebar = SalesBounds(page, totals);
                var ledger = SalesBounds(page, page.CustomLedger);
                var heading = SalesBounds(page, page.TitleStripe);
                Check(sidebar.Right < heading.Left && ledger.Top >= sidebar.Bottom && ledger.Height >= 80,
                    context + " totals stay left and leave the remaining space for the records");
                if (count <= 7)
                    Check(scroll.ScrollableHeight < 1 && bounds.Last().Bottom <= sidebar.Bottom + 1,
                        context + " additional rows remain visible");
                else
                {
                    Check(scroll.ScrollableHeight > 0, context + " long totals list scrolls");
                    scroll.ScrollToEnd();
                    page.UpdateLayout();
                    var last = (Wpf.FrameworkElement)cards.ItemContainerGenerator.ContainerFromIndex(count - 1);
                    Check(SalesBounds(page, last).Bottom <= sidebar.Bottom + 1, context + " last card is reachable");
                }
                if (count == 3 || count == 5)
                {
                    var bitmap = new Imaging.RenderTargetBitmap((int)Math.Ceiling(page.ActualWidth),
                        (int)Math.Ceiling(ledger.Top), 96, 96, Media.PixelFormats.Pbgra32);
                    bitmap.Render(page);
                    var encoder = new Imaging.PngBitmapEncoder();
                    encoder.Frames.Add(Imaging.BitmapFrame.Create(bitmap));
                    using (var file = File.Create(Path.Combine(output, "sales-layout-" + count + ".png"))) encoder.Save(file);
                }
            }

            foreach (var viewport in new[] { 1440, 1280, 1024 })
            foreach (var points in new[] { 9, 14, 18 })
            {
                host.ClientSize = new Size(viewport, 770);
                form.Bounds = host.ClientRectangle;
                Apply(form, points, viewport == 1024 ? 80 : 100);
                var text = (Controls.TextBox)date.Template.FindName("DateText", date);
                var face = (System.Windows.Controls.TextBlock)date.Template.FindName("DateFace", date);
                var type = new Media.Typeface(text.FontFamily, text.FontStyle, text.FontWeight, text.FontStretch);
                var required = new Media.FormattedText(text.Text, CultureInfo.InvariantCulture, Wpf.FlowDirection.LeftToRight,
                    type, text.FontSize, Media.Brushes.Black, 1).WidthIncludingTrailingWhitespace;
                Check(dateColumn.ActualWidth > numberColumn.ActualWidth && text.Text == "05/12/2026" &&
                    text.ActualWidth >= required && face.ActualWidth >= required,
                    "invoice date fits inside its widened column " + viewport + "/" + points + " " + text.ActualWidth + "/" + required);
            }
        }
    }

    private static Wpf.Rect SalesBounds(RecordPage page, Wpf.FrameworkElement element)
    {
        return element.TransformToAncestor(page).TransformBounds(new Wpf.Rect(element.RenderSize));
    }
}
