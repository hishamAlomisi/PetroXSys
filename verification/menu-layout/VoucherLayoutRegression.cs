using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using System.Windows.Threading;
using Wpf = System.Windows;
using WpfControls = System.Windows.Controls;
using WpfMedia = System.Windows.Media;
using WpfImaging = System.Windows.Media.Imaging;

internal static partial class MenuLayoutRegression
{
    private static readonly string[] VoucherActions =
        { "btnClose", "btnSearch", "buttonX1", "btnRefersh", "btnEdit", "btnDelete", "btnAdd" };
    private static readonly string[] VoucherFields =
        { "Number", "EntryDate", "Branch", "Amount", "Currency", "Fund", "Account", "Notes", "Handler" };

    private sealed class ReceiptGeometry
    {
        internal Rectangle Card, Title, Grid;
        internal int FooterHeight;
        internal bool HorizontalOverflow;
        internal string UserFilterCaption;
        internal bool UserFilterBold;
        internal readonly Dictionary<string, Rectangle> Fields = new Dictionary<string, Rectangle>();
    }

    private static Form VoucherHost(Form form, Size viewport)
    {
        RemoveBusinessEvents(form);
        var host = new Form { ClientSize = viewport, ShowInTaskbar = false, Opacity = 0,
            StartPosition = FormStartPosition.Manual, Location = new Point(-30000, -30000), AutoScaleMode = AutoScaleMode.None };
        form.TopLevel = false;
        form.FormBorderStyle = FormBorderStyle.None;
        form.WindowState = FormWindowState.Normal;
        form.MinimumSize = Size.Empty;
        form.Dock = DockStyle.Fill;
        host.Controls.Add(form);
        ShowGeometryOnly(form, host);
        form.WindowState = FormWindowState.Normal;
        form.Bounds = new Rectangle(Point.Empty, viewport);
        return host;
    }

    private static void ArrangeVoucherFixture(Form form, Form host, Size viewport, float font, int designPercent = 100)
    {
        host.ClientSize = viewport;
        form.Bounds = new Rectangle(Point.Empty, viewport);
        Apply(form, font, designPercent);
        Dispatcher.CurrentDispatcher.Invoke(DispatcherPriority.ApplicationIdle, new Action(delegate { }));
        Application.DoEvents();
        Check(form.ClientSize == viewport, form.Name + " fills its host tab at " + viewport + "/" + font);
    }

    private static Rectangle WpfBounds(Wpf.FrameworkElement page, Wpf.FrameworkElement child, Size viewport)
    {
        Wpf.Rect box = child.TransformToAncestor(page).TransformBounds(new Wpf.Rect(child.RenderSize));
        double x = viewport.Width / page.ActualWidth, y = viewport.Height / page.ActualHeight;
        return Rectangle.FromLTRB((int)Math.Round(box.Left * x), (int)Math.Round(box.Top * y),
            (int)Math.Round(box.Right * x), (int)Math.Round(box.Bottom * y));
    }

    private static Rectangle NativeBounds(Control page, Control child)
    {
        Rectangle pageBounds = page.RectangleToScreen(page.ClientRectangle);
        Rectangle bounds = child.RectangleToScreen(child.ClientRectangle);
        bounds.Offset(-pageBounds.Left, -pageBounds.Top);
        return bounds;
    }

    private static Wpf.FrameworkElement WpfPart(object owner, string name)
    {
        return (Wpf.FrameworkElement)owner.GetType().GetProperty(name, flags).GetValue(owner, null);
    }

    private static WpfImaging.PngBitmapEncoder VoucherBitmap(Wpf.FrameworkElement element, Size size)
    {
        var bitmap = new WpfImaging.RenderTargetBitmap(size.Width, size.Height,
            96 * size.Width / element.ActualWidth, 96 * size.Height / element.ActualHeight, WpfMedia.PixelFormats.Pbgra32);
        bitmap.Render(element);
        var encoder = new WpfImaging.PngBitmapEncoder();
        encoder.Frames.Add(WpfImaging.BitmapFrame.Create(bitmap));
        return encoder;
    }

    private static void CaptureNativeVoucher(Form form, string output)
    {
        Control titleHost = Named(form, "recordTitle");
        Rectangle title = NativeBounds(form, titleHost);
        using (var image = new Bitmap(form.ClientSize.Width, form.ClientSize.Height))
        using (var stream = new MemoryStream())
        {
            form.DrawToBitmap(image, form.ClientRectangle);
            // DrawToBitmap prints the WPF child in logical pixels. Render its actual
            // physical size separately so the screenshot matches the live heading.
            VoucherBitmap(WpfPart(titleHost, "Child"), title.Size).Save(stream);
            stream.Position = 0;
            using (var titleImage = new Bitmap(stream))
            using (var graphics = Graphics.FromImage(image))
                graphics.DrawImageUnscaled(titleImage, title.Location);
            image.Save(Path.Combine(output, form.Name + ".png"));
        }
    }

    private static void SetVoucherPreviewValues(Assembly data, Form receipt, Form spending, Form journal)
    {
        var modes = new DataTable();
        modes.Columns.Add("thevalue");
        modes.Columns.Add("theText");
        modes.Rows.Add("عرض حسب تاريخ", "عرض حسب تاريخ");
        modes.Rows.Add("عرض كافة السجلات", "عرض كافة السجلات");
        DateTime day = new DateTime(2026, 12, 3);
        var view = WpfPart(Named(receipt, "receiptScreen"), "Child");
        var filter = (Wpf.FrameworkElement)view.FindName("Filter");
        var mode = (WpfControls.ComboBox)WpfPart(filter, "Mode");
        mode.DisplayMemberPath = "theText";
        mode.SelectedValuePath = "thevalue";
        mode.ItemsSource = modes.DefaultView;
        mode.SelectedIndex = 0;
        foreach (object date in new[] { view.FindName("EntryDate"), WpfPart(filter, "Date") })
            date.GetType().GetProperty("Value").SetValue(date, day, null);

        // The form designers have empty filter callbacks. Initialize only their
        // isolated mode data through the real helper, without the business constructors.
        Type dataClass = data.GetType("dataAcess.dataClass", true);
        FieldInfo modeTable = dataClass.GetField("dtShowTypes", flags);
        object previousTable = modeTable.GetValue(null);
        modeTable.SetValue(null, modes);
        try
        {
            foreach (Form form in new[] { spending, journal })
            {
                var nativeMode = (ComboBox)Named(form, "cmbShowType");
                var nativeDate = (DateTimePicker)Named(form, "dtpShow");
                nativeMode.BindingContext = new BindingContext();
                Type[] parameterTypes = { nativeMode.GetType().MakeByRefType(), typeof(DateTimePicker).MakeByRefType(), typeof(bool) };
                dataClass.GetMethod("ComboboxShowType", flags, null, parameterTypes, null)
                    .Invoke(null, new object[] { nativeMode, nativeDate, true });
                nativeMode.SelectedIndex = 1;
                Check(!nativeDate.Enabled, form.Name + " production all-records option disables the native filter date");
                nativeMode.SelectedIndex = 0;
                Check(nativeDate.Enabled, form.Name + " production by-date option enables the native filter date");
                nativeDate.Value = day;
                ((DateTimePicker)Named(form, "dtpDate")).Value = day;
            }
        }
        finally { modeTable.SetValue(null, previousTable); }
    }

    private static object[] ReceiptControls(Form receipt)
    {
        Wpf.FrameworkElement view = WpfPart(Named(receipt, "receiptScreen"), "Child");
        Wpf.FrameworkElement page = WpfPart(receipt, "Page");
        var footer = (WpfControls.Grid)WpfPart(page, "Buttons");
        return VoucherFields.Concat(new[] { "Filter", "UserOnly" }).Select(view.FindName)
            .Concat(footer.Children.Cast<object>()).Concat(new[] { page, WpfPart(page, "Records") }).ToArray();
    }

    private static void CheckCompactVoucherFields(Dictionary<string, Rectangle> fields, Rectangle amountEditor,
        Rectangle currencyEditor, int cardWidth, float displayScale, bool defaults, string context)
    {
        Rectangle left = fields["Number"], right = fields["Fund"];
        Check(left.Width > 0 && right.Width > 0 && left.Right < right.Left && fields.Where(pair =>
            pair.Key == "EntryDate" || pair.Key == "Branch" || pair.Key == "Handler").All(pair =>
            Near(pair.Value.Left, left.Left, 2) && Near(pair.Value.Right, left.Right, 2)),
            context + " details stay aligned in their own column");

        Rectangle amount = fields["Amount"], currency = fields["Currency"];
        Check(amountEditor.Width > 0 && currencyEditor.Width > 0 && currency.Right < amount.Left &&
            Near(amount.Top, currency.Top, 2) && Near(amountEditor.Width, currencyEditor.Width, 2),
            context + " amount and currency editors have equal widths, with their own captions and gap: " +
            amountEditor.Width + "/" + currencyEditor.Width);
        Check(Near(currency.Left, right.Left, 8) && Near(amount.Right, right.Right, 8) &&
            fields["Account"].Left == right.Left && fields["Account"].Right == right.Right &&
            fields["Notes"].Left == right.Left && fields["Notes"].Right == right.Right,
            context + " accounts and notes span amount, currency and the gap");
        if (defaults)
        {
            // The prior 950-DIP card left 368 DIPs for details and about 150 DIPs for
            // the currency editor after its caption and frame were accounted for.
            Check(Math.Abs(left.Width / displayScale - 368) <= 3 &&
                Math.Abs(currencyEditor.Width / displayScale - 150) <= 5,
                context + " preserves the previous details column and currency editor widths: " +
                (left.Width / displayScale) + "/" + (currencyEditor.Width / displayScale) + " DIP");
            Check(cardWidth / displayScale >= 815 && cardWidth / displayScale <= 855,
                context + " the default card fits the compact first row: " + (cardWidth / displayScale) + " DIP");
        }
    }

    private static void CheckReceiptOverflow(Wpf.FrameworkElement page, Wpf.FrameworkElement view,
        WpfControls.ScrollViewer upper, WpfControls.Grid footer, Size viewport, string context)
    {
        double maximum = upper.ScrollableWidth;
        Check(maximum > 1 && upper.ComputedHorizontalScrollBarVisibility == Wpf.Visibility.Visible,
            context + " receipt scrolls its upper area when needed");
        var fields = VoucherFields.Select(name => (Wpf.FrameworkElement)((Wpf.FrameworkElement)view.FindName(name)).Parent);
        var targets = fields.Concat(footer.Children.OfType<WpfControls.Button>())
            .Concat(new[] { "Filter", "UserOnly" }.Select(name => (Wpf.FrameworkElement)view.FindName(name))).ToArray();
        var accessible = new HashSet<Wpf.FrameworkElement>();
        double original = upper.HorizontalOffset;
        foreach (double offset in new[] { 0d, maximum })
        {
            upper.ScrollToHorizontalOffset(offset);
            page.UpdateLayout();
            Dispatcher.CurrentDispatcher.Invoke(DispatcherPriority.ApplicationIdle, new Action(delegate { }));
            Check(Math.Abs(upper.HorizontalOffset - offset) <= 1, context + " receipt upper area reaches offset " + offset);
            Rectangle visible = WpfBounds(page, upper, viewport);
            accessible.UnionWith(targets.Where(target => visible.Contains(WpfBounds(page, target, viewport))));
        }
        Check(targets.All(accessible.Contains), context + " receipt scrolling exposes every original field and action");
        upper.ScrollToHorizontalOffset(original);
        page.UpdateLayout();
    }

    private static ReceiptGeometry ReadReceipt(Form receipt, object[] originals, Size viewport, float displayScale,
        bool defaults, string context, string capture)
    {
        Wpf.FrameworkElement page = WpfPart(receipt, "Page");
        page.UpdateLayout();
        Check(page.ActualWidth > 0 && page.ActualHeight > 0, context + " receipt template is arranged");
        if (page.ActualWidth <= 0 || page.ActualHeight <= 0) throw new InvalidOperationException("Receipt reference has no layout.");
        Control host = Named(receipt, "receiptScreen");
        Wpf.FrameworkElement view = WpfPart(host, "Child");
        var userFilter = (WpfControls.CheckBox)view.FindName("UserOnly");
        var result = new ReceiptGeometry {
            Card = WpfBounds(page, (Wpf.FrameworkElement)page.FindName("InputCard"), viewport),
            Title = WpfBounds(page, WpfPart(page, "TitleStripe"), viewport),
            Grid = WpfBounds(page, WpfPart(page, "Records"), viewport),
            UserFilterCaption = Convert.ToString(userFilter.Content),
            UserFilterBold = userFilter.FontWeight.ToOpenTypeWeight() > 400
        };
        var upper = (WpfControls.ScrollViewer)page.FindName("Upper");
        result.HorizontalOverflow = upper.ScrollableWidth > 1;
        var footer = (WpfControls.Grid)WpfPart(page, "Buttons");
        var actions = footer.Children.OfType<WpfControls.Button>().Select(button => WpfBounds(page, button, viewport)).ToArray();
        Console.WriteLine("Receipt geometry: " + result.Card + " title " + result.Title + " grid " + result.Grid
            + ", minimum fields " + page.GetType().GetProperty("MinimumFieldsWidth").GetValue(page, null)
            + " DIP, action minima " + footer.ColumnDefinitions.Sum(column => column.MinWidth) + " DIP");
        Check(actions.Length == VoucherActions.Length && actions.All(bounds => bounds.Top == actions[0].Top && bounds.Height > 0),
            context + " receipt actions provide one visible reference row");
        Check(!result.Card.IsEmpty && !result.Grid.IsEmpty && result.Grid.Top >= result.Card.Bottom &&
            new Rectangle(Point.Empty, viewport).Contains(result.Grid),
            context + " receipt provides centered card and lower ledger reference bounds");
        if (result.HorizontalOverflow)
            CheckReceiptOverflow(page, view, upper, footer, viewport, context);
        result.FooterHeight = actions[0].Height;
        foreach (string name in VoucherFields)
        {
            var editor = (Wpf.FrameworkElement)view.FindName(name);
            result.Fields.Add(name, WpfBounds(page, (Wpf.FrameworkElement)editor.Parent, viewport));
        }
        Rectangle amount = WpfBounds(page, (Wpf.FrameworkElement)view.FindName("Amount"), viewport);
        Rectangle currency = WpfBounds(page, (Wpf.FrameworkElement)view.FindName("Currency"), viewport);
        CheckCompactVoucherFields(result.Fields, amount, currency, result.Card.Width, displayScale, defaults, receipt.Name + " " + context);
        Check(ReceiptControls(receipt).SequenceEqual(originals) && originals.All(control => control != null),
            context + " receipt retains its original editors, filters, actions and grid");
        Check(((WpfControls.TextBox)view.FindName("Notes")).AcceptsReturn && result.Fields["Notes"].Bottom <= actions[0].Top,
            context + " receipt notes stay multiline above the actions");
        if (capture != null)
            using (var stream = File.Create(capture))
                VoucherBitmap((Wpf.FrameworkElement)Wpf.PresentationSource.FromVisual(view).RootVisual, viewport).Save(stream);
        return result;
    }

    private static void CheckReceiptZoom(Form receipt, Form host, object[] originals, Size viewport,
        float font, float displayScale, int percentage, ReceiptGeometry source, string context, string capture)
    {
        double scale = percentage / 100d;
        var view = WpfPart(Named(receipt, "receiptScreen"), "Child");
        var page = WpfPart(receipt, "Page");
        var grid = (WpfControls.DataGrid)WpfPart(page, "Records");
        ArrangeVoucherFixture(receipt, host, viewport, font, 100);
        var root = (Wpf.FrameworkElement)Wpf.PresentationSource.FromVisual(view).RootVisual;
        double gridFont = grid.FontSize, rowHeight = grid.RowHeight, headerHeight = grid.ColumnHeaderHeight;
        double measuredRowHeight = double.IsNaN(rowHeight) ? grid.MinRowHeight : rowHeight;
        double paintedRowHeight = grid.TransformToAncestor(root).TransformBounds(new Wpf.Rect(0, 0, 1, measuredRowHeight)).Height;
        ArrangeVoucherFixture(receipt, host, viewport, font, percentage);
        double expectedTransform = Convert.ToDouble(Call("PetroXDpi", "get_PointScale")) * scale;
        Check(Math.Abs(page.LayoutTransform.Value.M11 - expectedTransform) < 0.000001 && Math.Abs(page.LayoutTransform.Value.M22 - expectedTransform) < 0.000001,
            context + " receipt uses uniform " + percentage + "% layout zoom from display preferences");
        ReceiptGeometry compact = ReadReceipt(receipt, originals, viewport, (float)(displayScale * scale),
            font == 9, context + " " + percentage + "% zoom", capture);
        Check(Near(compact.Card.Width, (int)Math.Round(source.Card.Width * scale), 2) &&
            Near(compact.Card.Height, (int)Math.Round(source.Card.Height * scale), 2) &&
            Near(compact.Title.Height, (int)Math.Round(source.Title.Height * scale), 2) &&
            Near(compact.FooterHeight, (int)Math.Round(source.FooterHeight * scale), 2),
            context + " receipt card, heading and actions use " + percentage + "% of original geometry");
        foreach (string name in VoucherFields)
        {
            Rectangle before = source.Fields[name], after = compact.Fields[name];
            Check(Near(after.Width, (int)Math.Round(before.Width * scale), 2) &&
                Near(after.Height, (int)Math.Round(before.Height * scale), 2) &&
                Near(after.Left - compact.Card.Left, (int)Math.Round((before.Left - source.Card.Left) * scale), 2) &&
                Near(after.Top - compact.Card.Top, (int)Math.Round((before.Top - source.Card.Top) * scale), 2),
                context + " receipt preserves scaled field geometry for " + name);
        }
        Check(Near(compact.Grid.Left, (int)Math.Round(source.Grid.Left * scale), 2) &&
            Near(viewport.Width - compact.Grid.Right, (int)Math.Round((viewport.Width - source.Grid.Right) * scale), 2) &&
            Near(viewport.Height - compact.Grid.Bottom, (int)Math.Round((viewport.Height - source.Grid.Bottom) * scale), 2) &&
            compact.Grid.Top <= source.Grid.Top && compact.Grid.Height >= source.Grid.Height,
            context + " receipt ledger fills all remaining width and height after zoom");
        Check(grid.FontSize == gridFont && grid.RowHeight.Equals(rowHeight) && grid.ColumnHeaderHeight.Equals(headerHeight) &&
            Math.Abs(grid.TransformToAncestor(root).TransformBounds(new Wpf.Rect(0, 0, 1, measuredRowHeight)).Height -
                paintedRowHeight * scale) < 0.001,
            context + " receipt grid text, rows and headers share the same outer zoom");
    }

    private static Control VoucherField(Form form, string name)
    {
        Control editor = Named(form, name), field = editor.Parent;
        Type labelField = TypeOf("PetroXLabeledField");
        while (field != null && !labelField.IsInstanceOfType(field)) field = field.Parent;
        if (field == null) throw new InvalidOperationException(form.Name + ": missing labelled field for " + name);
        return field;
    }

    private static bool Near(int actual, int expected, int tolerance)
    {
        return Math.Abs(actual - expected) <= tolerance;
    }

    private static int MapReceiptX(int x, Rectangle receiptCard, Rectangle nativeCard)
    {
        return nativeCard.Left + (int)Math.Round((x - receiptCard.Left) * (double)nativeCard.Width / receiptCard.Width);
    }

    private static void CheckUserFilterCaption(CheckBox user, ReceiptGeometry receipt, string context)
    {
        Check(user.Text == receipt.UserFilterCaption && user.Font.Bold == receipt.UserFilterBold &&
            user.RightToLeft == RightToLeft.Yes && !user.UseCompatibleTextRendering,
            context + " checkbox keeps the receipt caption, font weight and right-to-left native rendering");
        Rectangle originalBounds = user.Bounds;
        bool wasEnabled = user.Enabled, wasChecked = user.Checked;
        try
        {
            foreach (bool permissionRestricted in new[] { false, true })
            {
                user.Checked = permissionRestricted;
                user.Enabled = !permissionRestricted;
                user.Parent.PerformLayout();
                Application.DoEvents();

                Check(user.Checked == permissionRestricted && user.Enabled != permissionRestricted && user.Bounds == originalBounds,
                    context + " the permission state " + permissionRestricted + " preserves checkbox placement and selection");
                TextFormatFlags format = TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix |
                    TextFormatFlags.NoPadding | TextFormatFlags.RightToLeft;
                CheckBoxState glyphState = permissionRestricted ? CheckBoxState.CheckedDisabled : CheckBoxState.UncheckedNormal;
                using (Graphics graphics = user.CreateGraphics())
                {
                    Size text = TextRenderer.MeasureText(graphics, user.Text, user.Font, Size.Empty, format);
                    Size glyph = CheckBoxRenderer.GetGlyphSize(graphics, glyphState);
                    int available = user.ClientSize.Width - user.Padding.Horizontal - glyph.Width - 3;
                    Check(user.ClientSize.Width >= user.GetPreferredSize(Size.Empty).Width && available >= text.Width &&
                        user.ClientSize.Height - user.Padding.Vertical >= Math.Max(glyph.Height, text.Height),
                        context + " the complete checkbox caption fits in permission state " + permissionRestricted +
                        " (text " + text + ", glyph " + glyph + ", client " + user.ClientSize + ", font " + user.Font + ")");
                }
            }
        }
        finally
        {
            user.Checked = wasChecked;
            user.Enabled = wasEnabled;
        }
    }

    private static void CheckNativeVoucherOverflow(Form form, Panel viewport, Control[] targets, string context)
    {
        int maximum = viewport.HorizontalScroll.Maximum - viewport.HorizontalScroll.LargeChange + 1;
        Check(viewport.HorizontalScroll.Visible && maximum > 0, context + " native upper area has a horizontal extent");
        if (!viewport.HorizontalScroll.Visible || maximum <= 0) return;
        var accessible = new HashSet<Control>();
        var boundsAtOffsets = new Dictionary<int, string>();
        Point original = viewport.AutoScrollPosition;
        foreach (int offset in new[] { 0, maximum })
        {
            viewport.AutoScrollPosition = new Point(offset, -original.Y);
            Application.DoEvents();
            Check(Near(-viewport.AutoScrollPosition.X, offset, 1), context + " native upper area reaches offset " + offset);
            accessible.UnionWith(targets.Where(control => control.Visible &&
                VisibleClip(control, form).Contains(control.RectangleToScreen(control.ClientRectangle))));
            boundsAtOffsets.Add(offset, string.Join(", ", targets.Select(control => control.Name + "=" +
                control.RectangleToScreen(control.ClientRectangle) + " clip=" + VisibleClip(control, form))));
        }
        var missing = targets.Where(control => !accessible.Contains(control)).ToArray();
        Check(missing.Length == 0, context + " native upper scrolling exposes every original field and action; unreachable " +
            string.Join(", ", missing.Select(control => control.Name)));
        if (missing.Length != 0)
        {
            Console.WriteLine("Native upper viewport " + viewport.RectangleToScreen(viewport.ClientRectangle) +
                ", scrollbar max " + maximum + ", display rect " + viewport.DisplayRectangle + ", client " + viewport.ClientRectangle);
            foreach (var bounds in boundsAtOffsets) Console.WriteLine("At offset " + bounds.Key + ": " + bounds.Value);
        }
        viewport.AutoScrollPosition = new Point(-original.X, -original.Y);
        Application.DoEvents();
    }

    private static Rectangle CheckNativeVoucher(Form form, Control[] originals, ReceiptGeometry receipt,
        float displayScale, bool defaults, string context, bool spending)
    {
        var surface = Named(form, "recordFormSurface");
        var card = (Rectangle)surface.GetType().GetField("cardBounds", flags).GetValue(surface);
        var viewport = (Panel)surface.GetType().GetField("viewport", flags).GetValue(surface);
        Control titleHost = Named(form, "recordTitle");
        var title = NativeBounds(form, titleHost);
        if (context.StartsWith("frmSpending 1448x815/14",StringComparison.Ordinal)) Console.WriteLine("Diagnostic card=" + card + " title=" + title + " viewport=" + viewport.Bounds + " content=" + viewport.ClientSize);
        Wpf.FrameworkElement heading = WpfPart(titleHost, "Child");
        Wpf.FrameworkElement stripe = WpfPart(heading, "Stripe");
        heading.UpdateLayout();
        Wpf.PresentationSource source = Wpf.PresentationSource.FromVisual(heading);
        Console.WriteLine(form.Name + " heading: host " + title.Size + ", child " + heading.RenderSize + " DIP, stripe "
            + stripe.RenderSize + " DIP, source scale " + (source == null ? 0 : source.CompositionTarget.TransformToDevice.M11));
        var grid = (DataGridView)Named(form, "dgv");
        Rectangle ledger = NativeBounds(form, grid);
        Check(NativeBounds(form, surface) == form.ClientRectangle && !form.AutoScroll &&
            !form.HorizontalScroll.Visible && !form.VerticalScroll.Visible, context + " page fills the tab with no outer scrolling");
        bool nativeOverflow = viewport.HorizontalScroll.Visible;
        int contentWidth = Math.Max(card.Width, viewport.DisplayRectangle.Width + card.Width - viewport.Width);
        // The real native checkbox reserves its preferred glyph, text and safety space.
        // At a larger font, those measurements can need a slightly wider card than WPF.
        int widthAllowance = Math.Max(3, (int)Math.Ceiling(receipt.Card.Width * .08));
        Check(Near(contentWidth, receipt.Card.Width, widthAllowance),
            context + " measured native content width stays close to the receipt: " + contentWidth + " vs " + receipt.Card.Width);
        Check(!receipt.HorizontalOverflow || nativeOverflow, context + " native fields remain scroll-accessible where the receipt needs scrolling");
        int scrollbarHeight = nativeOverflow ? viewport.Height - viewport.ClientSize.Height : 0;
        Check(Near(card.Height - scrollbarHeight, receipt.Card.Height, 8),
            context + " card content height matches the receipt " + (card.Height - scrollbarHeight) + " vs " + receipt.Card.Height);
        if (nativeOverflow)
        {
            Check(form.ClientRectangle.Contains(card) && card.Contains(title) &&
                Near(card.Left, form.ClientSize.Width - card.Right, 2) && Near(title.Height, receipt.Title.Height, 3),
                context + " the native shell and title remain centered and fully visible");
        }
        else
        {
            Check(Near(card.Left, form.ClientSize.Width - card.Right, 2) && Near(card.Top, receipt.Card.Top, 3),
                context + " card stays centered at the receipt's top edge " + card + " vs " + receipt.Card);
            Check(Near(title.Left, MapReceiptX(receipt.Title.Left, receipt.Card, card), 3) &&
                Near(title.Right, MapReceiptX(receipt.Title.Right, receipt.Card, card), 3) &&
                Near(title.Top, receipt.Title.Top, 3) && Near(title.Height, receipt.Title.Height, 3),
                context + " title follows the receipt heading " + title + " vs " + receipt.Title);
        }
        Check(Near(ledger.Left, receipt.Grid.Left, 3) && Near(ledger.Right, receipt.Grid.Right, 3) &&
            Near(ledger.Bottom, receipt.Grid.Bottom, 3) && ledger.Top >= card.Bottom && ledger.Height >= 80 &&
            form.ClientRectangle.Contains(ledger),
            context + " native grid fills the same lower area " + ledger + " vs " + receipt.Grid);
        if (!receipt.HorizontalOverflow && !nativeOverflow)
            Check(Near(ledger.Top - card.Bottom, receipt.Grid.Top - receipt.Card.Bottom, 4),
                context + " the ledger starts directly below the card with the receipt spacing");

        Control footer = Named(form, "voucherActions");
        Control[] controls = VoucherActions.Select(name => Named(form, name)).ToArray();
        Rectangle[] actions = controls.Select(control => NativeBounds(form, control)).ToArray();
        Check(actions.Select(bounds => bounds.Top).Distinct().Count() == 1 &&
            actions.All(bounds => bounds.Bottom <= card.Bottom && Near(bounds.Height, receipt.FooterHeight, 3)),
            context + " actions use a single receipt-height row below the fields " + string.Join(", ", actions.Select(action => action.ToString())));
        Check(actions.Take(actions.Length - 1).Select((bounds, i) => bounds.Right <= actions[i + 1].Left).All(value => value),
            context + " exit, search, print, refresh, edit, delete and add keep function order");
        if (!nativeOverflow)
            Check(controls.All(control => control.Visible && VisibleClip(control, form).Contains(control.RectangleToScreen(control.ClientRectangle))) &&
                footer.ClientRectangle.Width > 0 && !((Panel)footer).HorizontalScroll.Visible,
                context + " all original actions remain visible without scrolling");

        var selector = (ComboBox)Named(form, "cmbShowType");
        var dateFilter = (DateTimePicker)Named(form, "dtpShow");
        var userFilter = (CheckBox)Named(form, "chkUser");
        Rectangle mode = NativeBounds(form, selector);
        Rectangle date = NativeBounds(form, dateFilter);
        Rectangle user = NativeBounds(form, userFilter);
        Check(selector.DataSource is DataTable && Equals(selector.SelectedValue, "عرض حسب تاريخ") &&
            selector.DisplayMember == "theText" && selector.ValueMember == "thevalue",
            context + " filter mode stays bound to its production-like display and value members");
        Check(selector.DropDownStyle == ComboBoxStyle.DropDownList && selector.RightToLeft == RightToLeft.Yes &&
            selector.Items.Count == 2 && selector.AutoCompleteSource == AutoCompleteSource.ListItems &&
            selector.AutoCompleteMode == AutoCompleteMode.Append && dateFilter.Value.Date == new DateTime(2026, 12, 3),
            context + " keeps the two native dropdown choices and native filter date");
        Check(user.Right <= date.Left && date.Right <= mode.Left &&
            Math.Min(mode.Bottom, Math.Min(date.Bottom, user.Bottom)) > Math.Max(mode.Top, Math.Max(date.Top, user.Top)),
            context + " filter mode, date and user checkbox share one row " + mode + " / " + date + " / " + user);
        CheckUserFilterCaption(userFilter, receipt, context);

        var matchingFields = new Dictionary<string, string> {
            { "Number", "txtNumber" }, { "EntryDate", "dtpDate" }, { "Branch", "cmbBranch" },
            { "Amount", "txtAmount" }, { "Currency", "cmbCurrencies" },
            { "Fund", spending ? "cmbFund" : "cmbFromAccount" },
            { "Account", spending ? "cmbAccount" : "cmbToAccount" }, { "Notes", "txtNote" }
        };
        if (spending) matchingFields.Add("Handler", "txtMnawlat");
        var fieldBounds = new Dictionary<string, Rectangle>();
        foreach (var pair in matchingFields)
        {
            Control field = VoucherField(form, pair.Value);
            Control editor = Named(form, pair.Value);
            Rectangle actual = NativeBounds(form, field), expected = receipt.Fields[pair.Key];
            if (context.StartsWith("frmSpending 1448x815/14",StringComparison.Ordinal)) Console.WriteLine("Diagnostic field " + pair.Key + " " + actual + " expected=" + expected + " editor=" + editor.Bounds + " preferred=" + editor.PreferredSize.Height);
            if (pair.Key == "Amount" || pair.Key == "Currency")
            {
                string label = pair.Key == "Amount" ? "label10" : "voucherCurrencyLabel";
                Rectangle subfield = Rectangle.Union(NativeBounds(form, editor), NativeBounds(form, Named(form, label)));
                actual = Rectangle.FromLTRB(subfield.Left, actual.Top, subfield.Right, actual.Bottom);
            }
            fieldBounds.Add(pair.Key, actual);
            if (!nativeOverflow && !receipt.HorizontalOverflow)
                Check(Near(actual.Top, expected.Top, 8),
                    context + " matching receipt field row for " + pair.Value + " " + actual + " vs " + expected);
            var nativeText = editor as TextBoxBase;
            if (pair.Key == "Notes")
                Check(nativeText != null && nativeText.Multiline && actions[0].Top >= actual.Bottom, context + " notes stay multiline above the actions");
            else
                Check((nativeText == null || !nativeText.Multiline) && editor.Height <= editor.Font.Height + editor.Padding.Vertical + 16,
                    context + " single-line field keeps its natural height " + pair.Value);
        }
        CheckCompactVoucherFields(fieldBounds, NativeBounds(form, Named(form, "txtAmount")),
            NativeBounds(form, Named(form, "cmbCurrencies")), contentWidth, displayScale, defaults, context);
        if (nativeOverflow)
            CheckNativeVoucherOverflow(form, viewport, controls.Concat(matchingFields.Values.Select(name => Named(form, name)))
                .Concat(new[] { "cmbShowType", "dtpShow", "chkUser" }.Select(name => Named(form, name))).ToArray(), context);
        Check(VoucherField(form, matchingFields["Fund"]).Text == (spending ? "الصندوق" : "من حساب") &&
            VoucherField(form, matchingFields["Account"]).Text == (spending ? "صرف من حساب" : "الى حساب"),
            context + " retains its own account captions");
        Check(spending || form.Controls.Find("txtMnawlat", true).Length == 0, context + " simple journal keeps its own fields");
        Check(originals.All(original => !original.IsDisposed && All(form).Contains(original)),
            context + " keeps the original controls and grid");
        return card;
    }

    private static void CheckReceiptInitialScale(Type receiptType)
    {
        object previous = TypeOf("PetroXDisplay").GetField("current", flags).GetValue(null);
        try
        {
            foreach (int percentage in new[] { 80, 70, 100, 80 })
            {
                object preferences = Call("DisplayPreferences", "CreateDefaults");
                preferences.GetType().GetProperty("ScreenDesignPercent").SetValue(preferences, percentage, null);
                TypeOf("PetroXDisplay").GetField("current", flags).SetValue(null, preferences);
                using (var receipt = (Form)Activator.CreateInstance(receiptType))
                {
                    Call("PetroXDisplay", "Apply", receipt);
                    var view = WpfPart(Named(receipt, "receiptScreen"), "Child");
                    var page = (dataAcess.Presentation.RecordPage)view.GetType().GetProperty("Page").GetValue(view, null);
                    double expectedTransform = Convert.ToDouble(Call("PetroXDpi", "get_PointScale")) * percentage / 100d;
                    Check(!receipt.IsHandleCreated && !receipt.Visible &&
                        Math.Abs(page.LayoutTransform.Value.M11 - expectedTransform) < 0.000001 &&
                        Math.Abs(page.LayoutTransform.Value.M22 - expectedTransform) < 0.000001,
                        "Receipt design starts at saved " + percentage + "% before native handle creation, loading or first paint");
                }
                var ordinaryPage = new dataAcess.Presentation.RecordPage();
                Call("RecordDisplay", "Apply", ordinaryPage, preferences);
                Check(Math.Abs(ordinaryPage.LayoutTransform.Value.M11 - Convert.ToDouble(Call("PetroXDpi", "get_PointScale")) * percentage / 100d) < 0.001,
                    "All record pages use saved " + percentage + "% before first paint");
                using (var screen = new Form())
                {
                    Check(Math.Abs(Convert.ToDouble(Call("PetroXDisplay", "DesignPercentFactor", screen)) - percentage / 100d) < 0.001,
                        "Ordinary screens receive saved " + percentage + "% design scaling");
                }
                var shell = (Form)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(TypeOf("PL.frm_container"));
                Check(Math.Abs(Convert.ToDouble(Call("PetroXDisplay", "DesignPercentFactor", shell)) - 1d) < 0.001,
                    "Main shell keeps its original design at saved " + percentage + "%");
            }
        }
        finally { TypeOf("PetroXDisplay").GetField("current", flags).SetValue(null, previous); }
    }

    private static void VoucherLayouts(Assembly data, string output, bool receiptsOnly = false)
    {
        if (!receiptsOnly)
        {
            CustomerVoucherCases(data, output);
            return;
        }
        string prefix = "dataAcess.forms.";
        System.Threading.Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("ar-EG");
        float displayScale = (float)Call("PetroXDpi", "get_ScaleFactor");
        var logicalSizes = new[] { new Size(1280, 720), new Size(1040, 640), new Size(1536, 900), new Size(720, 640) };
        var viewports = logicalSizes.Select(size => new Size((int)Math.Round(size.Width * displayScale),
            (int)Math.Round(size.Height * displayScale))).ToArray();
        if (receiptsOnly) viewports[0] = new Size(1908, 868);
        var store = TypeOf("GridLayoutStore").GetField("DirectoryPath", flags);
        string previousStore = (string)store.GetValue(null);
        string temporaryStore = Path.Combine(Path.GetTempPath(), "PetroX-VoucherLayout-" + Guid.NewGuid().ToString("N"));
        store.SetValue(null, temporaryStore);
        try
        {
            var receiptType = data.GetType(prefix + "frmRecivingFound", true);
            if (receiptsOnly) CheckReceiptInitialScale(receiptType);
            var initial = viewports[0];
            using (var receipt = (Form)Activator.CreateInstance(receiptType))
            using (var spending = Construct(prefix + "frmSpending"))
            using (var journal = Construct(prefix + "frmSimpleTies"))
            {
                spending.AccessibleName = "سند صرف عملاء";
                journal.AccessibleName = "القيود البسيطة";
                SetVoucherPreviewValues(data, receipt, spending, journal);
                var receiptView = WpfPart(Named(receipt, "receiptScreen"), "Child");
                if (receiptsOnly)
                {
                    var currency = (WpfControls.ComboBox)receiptView.FindName("Currency");
                    currency.Items.Add("يمني");
                    currency.SelectedIndex = 0;
                    var branch = (WpfControls.ComboBox)receiptView.FindName("Branch");
                    branch.Items.Add("<كافة الفروع>");
                    branch.SelectedIndex = 0;
                    ((dataAcess.Presentation.AccountEntry)receiptView.FindName("Fund")).Choose(
                        new Station_System.PL.DailySalesPaymentAccount(1, "1", "الصندوق الرئيسي", ""));
                    foreach (var date in new[] { receiptView.FindName("EntryDate"),
                        WpfPart(receiptView.FindName("Filter"), "Date") })
                        date.GetType().GetProperty("Value").SetValue(date, new DateTime(2026, 12, 4), null);
                }
                object[] originalReceipt = ReceiptControls(receipt);
                Control[] originalSpending = All(spending).ToArray(), originalJournal = All(journal).ToArray();
                using (var receiptHost = VoucherHost(receipt, initial))
                using (var spendingHost = VoucherHost(spending, initial))
                using (var journalHost = VoucherHost(journal, initial))
                {
                    bool exercisedOverflow = false;
                    foreach (Size viewport in viewports)
                    foreach (float font in viewport == viewports[3] ? new[] { 14f } : new[] { 9f, 14f, 7f, 9f })
                    {
                        string context = viewport.Width + "x" + viewport.Height + "/" + font;
                        Console.WriteLine("Checking voucher forms at " + context + " (" + displayScale.ToString("P0") + " display scale)");
                        ArrangeVoucherFixture(receipt, receiptHost, viewport, font);
                        ArrangeVoucherFixture(spending, spendingHost, viewport, font);
                        ArrangeVoucherFixture(journal, journalHost, viewport, font);
                        bool capture = viewport == initial && font == 9;
                        ReceiptGeometry reference = ReadReceipt(receipt, originalReceipt, viewport, displayScale, font == 9, context,
                            capture ? Path.Combine(output, "frmRecivingFound-before.png") : null);
                        exercisedOverflow |= reference.HorizontalOverflow;
                        if (receiptsOnly)
                        {
                            foreach (int percentage in new[] { 80, 70, 100 })
                            {
                                CheckReceiptZoom(receipt, receiptHost, originalReceipt, viewport, font, displayScale,
                                    percentage, reference, context, capture ? Path.Combine(output, "frmRecivingFound-" + percentage + ".png") : null);
                            }
                            continue;
                        }
                        Rectangle spendingCard = CheckNativeVoucher(spending, originalSpending, reference, displayScale,
                            font == 9, spending.Name + " " + context, true);
                        Rectangle journalCard = CheckNativeVoucher(journal, originalJournal, reference, displayScale,
                            font == 9, journal.Name + " " + context, false);
                        Check(spendingCard.Top == journalCard.Top && Near(spendingCard.Height, journalCard.Height, 4),
                            context + " voucher and journal cards preserve their shared top edge and height");
                        foreach (string name in new[] { "cmbShowType", "dtpShow", "chkUser" })
                        {
                            Rectangle spendingFilter = NativeBounds(spending, Named(spending, name));
                            Rectangle journalFilter = NativeBounds(journal, Named(journal, name));
                            Console.WriteLine(context + " " + name + " bounds " + spendingFilter + " / " + journalFilter);
                            Check(Near(spendingFilter.Left - spendingCard.Left, journalFilter.Left - journalCard.Left, 2) &&
                                spendingFilter.Size == journalFilter.Size &&
                                Near(spendingFilter.Top, journalFilter.Top, 1),
                                context + " voucher and journal place filter " + name + " consistently");
                        }
                        if (capture)
                        {
                            CaptureNativeVoucher(spending, output);
                            CaptureNativeVoucher(journal, output);
                        }
                        CheckReceiptZoom(receipt, receiptHost, originalReceipt, viewport, font, displayScale,
                            80, reference, context, capture ? Path.Combine(output, "frmRecivingFound.png") : null);
                    }
                    Check(exercisedOverflow, "voucher fixture exercised the narrow upper scrolling layout");
                    if (!receiptsOnly)
                    {
                        ArrangeVoucherFixture(spending, spendingHost, initial, 9f, 80);
                        ArrangeVoucherFixture(journal, journalHost, initial, 9f, 80);
                        CaptureNativeVoucher(spending, output);
                        CaptureNativeVoucher(journal, output);
                    }
                }
            }
        }
        finally
        {
            store.SetValue(null, previousStore);
            if (Directory.Exists(temporaryStore))
            {
                foreach (string file in Directory.GetFiles(temporaryStore)) File.Delete(file);
                Directory.Delete(temporaryStore);
            }
        }
    }
}
