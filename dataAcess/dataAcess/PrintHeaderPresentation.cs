using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Microsoft.Reporting.WinForms;

namespace dataAcess
{
    internal static class PrintHeaderPresentation
    {
        internal sealed class Snapshot
        {
            internal byte[] Portrait, Landscape;
            internal string Signature;
            internal bool Suppressed;
        }

        private const string ImageName = "PetroXLetterheadImage";
        private static readonly ConditionalWeakTable<ReportViewer, object> viewers = new ConditionalWeakTable<ReportViewer, object>();
        private static readonly Regex identity = new Regex(@"(?:Fields|Parameters)!\[?(?:ExchangeName[AE]|Address[AE]|Tell|arabicName|englishName|arabicAddress|englishAddress|theName_param|theAddress_param|thetell_param|image_param)\]?\.Value", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        private static readonly object imageLock = new object();
        private static string lastImageStamp;
        private static Snapshot lastImages;

        internal static Snapshot Read(string directory)
        {
            if (DisplayNumbers.PrintWithoutLetterhead)
                return new Snapshot { Suppressed = true, Signature = "without-letterhead:" + clsSettings.BranchID };

            ReportHeaderRecord header = ReportHeaderCache.GetForBranch(clsSettings.BranchID);
            if (header == null || !header.HasContent)
                return new Snapshot { Suppressed = true, Signature = "empty-header:" + clsSettings.BranchID + ":" + (header?.Signature ?? "") };

            string stamp = clsSettings.BranchID.ToString(CultureInfo.InvariantCulture) + "|" + header.Signature;
            lock (imageLock)
            {
                if (lastImages != null && stamp == lastImageStamp) return lastImages;
                var result = new Snapshot
                {
                    Portrait = ComposeHeader(header, 2480),
                    Landscape = ComposeHeader(header, 3508),
                    Signature = stamp
                };
                lastImageStamp = stamp;
                return lastImages = result;
            }
        }

        internal static byte[] ComposeHeader(ReportHeaderRecord header, int width)
        {
            float centerWidth = width * .19f;
            float centerLeft = (width - centerWidth) / 2f;
            float outerPadding = width * .035f;
            float gap = width * .018f;
            float leftStart = outerPadding;
            float leftEnd = centerLeft - gap;
            float rightStart = centerLeft + centerWidth + gap;
            float rightEnd = width - outerPadding;
            const float textTop = 24f;
            const float minimumRowHeight = 92f;
            const float rowGap = 30f;
            float englishTextWidth = Math.Max(1, leftEnd - leftStart - 79);
            float rightTextWidth = Math.Max(1, rightEnd - rightStart - 79);
            string phoneNumber = PhoneNumber(header.Phones);
            string englishPhone = phoneNumber.Length == 0 ? string.Empty : "Tel: " + phoneNumber;
            string arabicPhone = phoneNumber.Length == 0 ? string.Empty : "تلفون : " + phoneNumber;
            float nameHeight, addressHeight, phoneHeight;
            using (var measureBitmap = new Bitmap(1, 1))
            using (var measureGraphics = Graphics.FromImage(measureBitmap))
            {
                measureGraphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                nameHeight = Math.Max(minimumRowHeight, Math.Max(
                    WrappedTextHeight(measureGraphics, header.EnglishName, leftEnd - leftStart, false, true),
                    WrappedTextHeight(measureGraphics, header.ArabicName, rightEnd - rightStart, true, true)));
                addressHeight = Math.Max(minimumRowHeight, Math.Max(
                    WrappedTextHeight(measureGraphics, header.EnglishAddress, englishTextWidth, false, false),
                    WrappedTextHeight(measureGraphics, header.ArabicAddress, rightTextWidth, true, false)));
                phoneHeight = Math.Max(minimumRowHeight, Math.Max(
                    WrappedTextHeight(measureGraphics, englishPhone, englishTextWidth, false, false),
                    WrappedTextHeight(measureGraphics, arabicPhone, rightTextWidth, true, false)));
            }
            float addressTop = textTop + nameHeight + rowGap;
            float phoneTop = addressTop + addressHeight + rowGap;
            int height = (int)Math.Ceiling(phoneTop + phoneHeight + 24f);
            using (var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
            using (var graphics = Graphics.FromImage(bitmap))
            using (var stream = new MemoryStream())
            {
                graphics.Clear(Color.White);
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

                Color ink = Color.FromArgb(35, 55, 79);
                Color accent = Color.FromArgb(181, 139, 44);

                DrawHeaderText(graphics, header.EnglishName, new RectangleF(leftStart, textTop, leftEnd - leftStart, nameHeight),
                    false, true, ink);
                DrawHeaderText(graphics, header.EnglishAddress, new RectangleF(leftStart + 79, addressTop,
                    englishTextWidth, addressHeight), false, false, ink);
                DrawHeaderText(graphics, englishPhone, new RectangleF(leftStart + 79, phoneTop,
                    englishTextWidth, phoneHeight), false, false, ink);
                if (!string.IsNullOrWhiteSpace(header.EnglishAddress)) DrawLocationIcon(graphics, leftStart + 10,
                    addressTop + Math.Max(0, (addressHeight - 38f) / 2f), accent);
                if (!string.IsNullOrWhiteSpace(header.Phones)) DrawPhoneIcon(graphics, leftStart + 10,
                    phoneTop + Math.Max(0, (phoneHeight - 36f) / 2f), accent);

                DrawHeaderText(graphics, header.ArabicName, new RectangleF(rightStart, textTop, rightEnd - rightStart, nameHeight),
                    true, true, ink);
                DrawHeaderText(graphics, header.ArabicAddress, new RectangleF(rightStart, addressTop,
                    rightTextWidth, addressHeight), true, false, ink);
                DrawHeaderText(graphics, arabicPhone, new RectangleF(rightStart, phoneTop,
                    rightTextWidth, phoneHeight), true, false, ink);
                if (!string.IsNullOrWhiteSpace(header.ArabicAddress)) DrawLocationIcon(graphics, rightEnd - 61,
                    addressTop + Math.Max(0, (addressHeight - 38f) / 2f), accent);
                if (!string.IsNullOrWhiteSpace(header.Phones)) DrawPhoneIcon(graphics, rightEnd - 61,
                    phoneTop + Math.Max(0, (phoneHeight - 36f) / 2f), accent);

                DrawLogo(graphics, header.CopyLogoPng(), new RectangleF(centerLeft + centerWidth * .06f, 15,
                    centerWidth * .88f, height - 30));
                bitmap.Save(stream, ImageFormat.Png);
                return stream.ToArray();
            }
        }

        private static float WrappedTextHeight(Graphics graphics, string text, float width, bool rightToLeft, bool bold)
        {
            if (string.IsNullOrWhiteSpace(text)) return 0;
            using (var font = new Font("Tahoma", 22f, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel))
            using (var format = new StringFormat(rightToLeft ? StringFormatFlags.DirectionRightToLeft : 0))
            {
                format.Alignment = StringAlignment.Near;
                format.LineAlignment = StringAlignment.Center;
                format.Trimming = StringTrimming.None;
                return (float)Math.Ceiling(graphics.MeasureString(text, font, (int)Math.Max(1, width), format).Height + 8f);
            }
        }

        private static string PhoneNumber(string value)
        {
            string phone = (value ?? string.Empty).Trim();
            int colon = phone.IndexOf(':');
            if (colon >= 0)
            {
                string label = phone.Substring(0, colon).Trim();
                if (string.Equals(label, "Tel", StringComparison.OrdinalIgnoreCase) || label == "تلفون")
                    phone = phone.Substring(colon + 1).Trim();
            }
            return phone;
        }

        private static void DrawHeaderText(Graphics graphics, string text, RectangleF box, bool rightToLeft, bool bold, Color color)
        {
            if (string.IsNullOrWhiteSpace(text)) return;
            using (var format = new StringFormat(rightToLeft ? StringFormatFlags.DirectionRightToLeft : 0))
            {
                // Near follows the reading direction, so it is the right edge for Arabic.
                format.Alignment = StringAlignment.Near;
                format.LineAlignment = StringAlignment.Center;
                format.Trimming = StringTrimming.None;
                float size = bold ? 54f : 47f;
                Font font = null;
                try
                {
                    do
                    {
                        font?.Dispose();
                        font = new Font("Tahoma", size, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel);
                        if (graphics.MeasureString(text, font, (int)Math.Max(1, box.Width), format).Height <= box.Height || size <= 22f) break;
                        size -= 2f;
                    } while (true);
                    using (var brush = new SolidBrush(color)) graphics.DrawString(text, font, brush, box, format);
                }
                finally { font?.Dispose(); }
            }
        }

        private static void DrawLogo(Graphics graphics, byte[] logoPng, RectangleF bounds)
        {
            if (logoPng == null || logoPng.Length == 0) return;
            try
            {
                using (var stream = new MemoryStream(logoPng, false))
                using (var logo = Image.FromStream(stream, false, true))
                {
                    float scale = Math.Min(bounds.Width / logo.Width, bounds.Height / logo.Height);
                    float width = logo.Width * scale, height = logo.Height * scale;
                    graphics.DrawImage(logo, new RectangleF(bounds.Left + (bounds.Width - width) / 2,
                        bounds.Top + (bounds.Height - height) / 2, width, height));
                }
            }
            catch (Exception error) when (error is ArgumentException || error is OutOfMemoryException || error is ExternalException) { }
        }

        private static void DrawLocationIcon(Graphics graphics, float left, float top, Color color)
        {
            using (var path = new GraphicsPath())
            using (var brush = new SolidBrush(color))
            using (var hole = new SolidBrush(Color.White))
            {
                path.AddBezier(left + 5, top + 10, left + 5, top + 2, left + 27, top + 2, left + 27, top + 10);
                path.AddBezier(left + 27, top + 10, left + 27, top + 23, left + 16, top + 34, left + 16, top + 38);
                path.AddBezier(left + 16, top + 38, left + 16, top + 34, left + 5, top + 23, left + 5, top + 10);
                graphics.FillPath(brush, path);
                graphics.FillEllipse(hole, left + 11, top + 8, 10, 10);
            }
        }

        private static void DrawPhoneIcon(Graphics graphics, float left, float top, Color color)
        {
            using (var pen = new Pen(color, 8f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
            {
                graphics.DrawArc(pen, left + 6, top + 2, 28, 34, 130, 100);
                graphics.DrawLine(pen, left + 7, top + 12, left + 14, top + 21);
                graphics.DrawLine(pen, left + 26, top + 16, left + 34, top + 24);
            }
        }

        internal static void PrepareViewer(ReportViewer viewer, IEnumerable<ReportParameter> initial = null)
        {
            void PrepareReport() => PrintNumberPresentation.Apply(viewer.LocalReport, viewer.GetPageSettings);
            var form = viewer.FindForm();
            bool first = !viewers.TryGetValue(viewer, out _);
            if (first && form != null)
            {
                // Some screens reuse the same ReportDataSource object when opening a second invoice.
                var bindings = viewer.LocalReport.DataSources.Cast<ReportDataSource>().Select(source =>
                    new ReportDataSource(source.Name, source.Value)).ToArray();
                viewer.LocalReport.DataSources.Clear();
                foreach (var binding in bindings) viewer.LocalReport.DataSources.Add(binding);
            }
            PrintNumberPresentation.Apply(viewer.LocalReport, viewer.GetPageSettings, initial);
            bool opening = initial != null;
            if (!first) return;
            viewers.Add(viewer, new object());
            viewer.PageSettingsChanged += (sender, args) => PrepareReport();
            viewer.ReportRefresh += (sender, args) => PrepareReport();
            viewer.PrintingBegin += (sender, args) => PrepareReport();
            viewer.ReportExport += (sender, args) => PrepareReport();
            Presentation.OperationProgress.Scope rendering = null;
            bool isRendering = false;
            void FinishRender() { isRendering = false; rendering?.Dispose(); rendering = null; }
            var pending = new Queue<Dictionary<string, string>>();
            void RefreshAccounts()
            {
                if (isRendering || viewer.IsDisposed || !viewer.IsHandleCreated) return;
                bool changed = false;
                while (pending.Count > 0) changed |= PrintNumberPresentation.RefreshAccountNames(viewer.LocalReport, pending.Dequeue());
                if (changed) viewer.RefreshReport();
            }
            if (form != null)
            {
                Presentation.AccountDirectoryUpdates.WatchResults(form, names =>
                {
                    if (viewer.IsDisposed) return;
                    pending.Enqueue(names);
                    RefreshAccounts();
                });
                Presentation.AccountDirectoryUpdates.Attach(form);
            }
            viewer.RenderingBegin += (sender, args) =>
            {
                FinishRender();
                isRendering = !args.Cancel;
                if (isRendering) rendering = Presentation.OperationProgress.Begin(viewer, "جاري تجهيز التقرير ...");
                // The statement opens directly in PrintLayout with the parameters, page
                // and immutable projection just prepared above. Querying the local report
                // and printer again here holds up the first page before rendering starts.
                if (!opening || !viewer.LocalReport.DataSources.Cast<ReportDataSource>()
                    .Any(source => source.Value is forms.StatementPrintTable))
                    PrintNumberPresentation.Apply(viewer.LocalReport, viewer.GetPageSettings, refreshRows: !opening);
                opening = false;
            };
            viewer.RenderingComplete += (sender, args) =>
            {
                FinishRender();
                if (pending.Count > 0 && !viewer.IsDisposed && viewer.IsHandleCreated)
                    viewer.BeginInvoke(new Action(RefreshAccounts));
            };
            viewer.Disposed += (sender, args) => FinishRender();
        }

        internal static string Definition(string source, Snapshot snapshot)
        {
            var xml = XDocument.Parse(source, LoadOptions.PreserveWhitespace);
            ApplyLetterhead(xml, snapshot);
            return xml.ToString(SaveOptions.DisableFormatting);
        }

        internal static void ApplyLetterhead(XDocument xml, Snapshot snapshot)
        {
            XNamespace ns = xml.Root.Name.Namespace;
            if (snapshot.Suppressed)
            {
                foreach (var header in xml.Descendants(ns + "PageHeader").ToArray())
                {
                    CollapseLetterhead(header, ns);
                    if (header.Element(ns + "ReportItems")?.HasElements != true) header.Remove();
                }
                foreach (var body in xml.Descendants(ns + "Body")) CollapseLetterhead(body, ns);
                return;
            }

            var page = xml.Descendants(ns + "Page").FirstOrDefault(element => element.Element(ns + "PageWidth") != null);
            if (page == null) return;
            double pageWidth = Length(page.Element(ns + "PageWidth")), pageHeight = Length(page.Element(ns + "PageHeight"));
            bool landscape = pageWidth > pageHeight;
            double availableWidth = pageWidth - Length(page.Element(ns + "LeftMargin")) - Length(page.Element(ns + "RightMargin"));
            var section = page.Parent;
            double reportWidth = Length(section.Element(ns + "Width"));
            double width = reportWidth > 0 ? Math.Min(reportWidth, availableWidth) : availableWidth;
            if (width <= 0) return;
            byte[] image = landscape ? snapshot.Landscape : snapshot.Portrait;
            double ratio = ImageAspectRatio(image, landscape ? 3508 : 2480);
            int slots = 0;
            foreach (var items in xml.Descendants(ns + "ReportItems").ToArray())
            {
                var company = items.Elements().Where(item => IsCompanyItem(item, ns)).ToArray();
                if (company.Length == 0) continue;
                var container = items.Parent;
                double containerWidth = Length(container.Element(ns + "Width"));
                double slotWidth = containerWidth > 0 ? Math.Min(containerWidth, width) : width;
                double oldBottom = company.Max(item => Length(item.Element(ns + "Top")) + Length(item.Element(ns + "Height")));
                double height = Math.Max(oldBottom, slotWidth / ratio);
                double extra = height - oldBottom;
                foreach (var item in company) item.Remove();
                foreach (var item in items.Elements().Where(item => Length(item.Element(ns + "Top")) >= oldBottom - .00001))
                    SetLength(item, ns + "Top", Length(item.Element(ns + "Top")) + extra);
                if (extra > 0) SetLength(container, ns + "Height", Length(container.Element(ns + "Height")) + extra);
                items.Add(Slot(ns, ++slots, slotWidth, height, image != null));
            }
            if (slots == 0 && (pageWidth >= 18 && pageHeight >= 18 || page.Element(ns + "PageHeader") != null))
            {
                double height = width / ratio;
                var header = page.Element(ns + "PageHeader");
                if (header == null)
                {
                    header = new XElement(ns + "PageHeader", new XElement(ns + "Height", Size(height)),
                        new XElement(ns + "PrintOnFirstPage", true), new XElement(ns + "PrintOnLastPage", true),
                        new XElement(ns + "ReportItems"), new XElement(ns + "Style"));
                    page.AddFirst(header);
                }
                else
                {
                    SetLength(header, ns + "Height", Length(header.Element(ns + "Height")) + height);
                    foreach (var item in header.Element(ns + "ReportItems")?.Elements() ?? Enumerable.Empty<XElement>())
                        SetLength(item, ns + "Top", Length(item.Element(ns + "Top")) + height);
                    if (header.Element(ns + "ReportItems") == null) header.Add(new XElement(ns + "ReportItems"));
                }
                header.Element(ns + "ReportItems").Add(Slot(ns, ++slots, width, height, image != null));
            }
            if (slots > 0 && image != null)
            {
                var images = xml.Root.Element(ns + "EmbeddedImages");
                if (images == null) { images = new XElement(ns + "EmbeddedImages"); xml.Root.Add(images); }
                images.Add(new XElement(ns + "EmbeddedImage", new XAttribute("Name", ImageName),
                    new XElement(ns + "MIMEType", "image/png"), new XElement(ns + "ImageData", Convert.ToBase64String(image))));
            }
        }

        private static double ImageAspectRatio(byte[] imageBytes, int fallbackWidth)
        {
            if (imageBytes == null || imageBytes.Length == 0) return fallbackWidth / 379d;
            try
            {
                using (var stream = new MemoryStream(imageBytes, false))
                using (var image = Image.FromStream(stream, false, true))
                    return image.Height > 0 ? (double)image.Width / image.Height : fallbackWidth / 379d;
            }
            catch (Exception error) when (error is ArgumentException || error is OutOfMemoryException || error is ExternalException)
            { return fallbackWidth / 379d; }
        }

        private static bool IsCompanyItem(XElement item, XNamespace ns) =>
            (item.Name == ns + "Textbox" || item.Name == ns + "Image") &&
            item.Descendants(ns + "Value").Any(value => identity.IsMatch(value.Value));

        private static void CollapseLetterhead(XElement container, XNamespace ns)
        {
            var items = container.Element(ns + "ReportItems");
            if (items == null) return;
            double Top(XElement item) => Length(item.Element(ns + "Top"));
            double Height(XElement item) => Length(item.Element(ns + "Height"));
            double oldContents = items.Elements().Select(item => Top(item) + Height(item)).DefaultIfEmpty().Max();
            double oldHeight = Height(container);
            bool changed = false;

            var company = items.Elements().Where(item => IsCompanyItem(item, ns)).ToArray();
            if (company.Length != 0)
            {
                foreach (var item in company) item.Remove();
                double firstContent = items.Elements().Where(item => item.Name != ns + "Line").Select(Top)
                    .DefaultIfEmpty(company.Max(item => Top(item) + Height(item))).Min();
                // Lines above the first document item belong to the letterhead band.
                foreach (var line in items.Elements(ns + "Line").Where(item => Top(item) <= firstContent).ToArray())
                    line.Remove();
                foreach (var item in items.Elements())
                    SetLength(item, ns + "Top", Math.Max(0, Top(item) - firstContent));
                changed = true;
            }

            foreach (var rectangle in items.Elements(ns + "Rectangle").OrderBy(Top).ToArray())
            {
                double previousHeight = Height(rectangle);
                double bottom = Top(rectangle) + previousHeight;
                CollapseLetterhead(rectangle, ns);
                double removed = previousHeight - Height(rectangle);
                if (removed <= 0) continue;
                foreach (var sibling in items.Elements().Where(item => item != rectangle && Top(item) >= bottom - .00001))
                    SetLength(sibling, ns + "Top", Top(sibling) - removed);
                changed = true;
            }

            if (changed)
            {
                double contents = items.Elements().Select(item => Top(item) + Height(item)).DefaultIfEmpty().Max();
                SetLength(container, ns + "Height", contents + Math.Max(0, oldHeight - oldContents));
            }
        }

        private static XElement Slot(XNamespace ns, int index, double width, double height, bool image)
        {
            var slot = new XElement(ns + "Rectangle", new XAttribute("Name", "PetroXLetterheadSlot" + index));
            if (image) slot.Add(new XElement(ns + "ReportItems", new XElement(ns + "Image", new XAttribute("Name", "PetroXLetterhead" + index),
                new XElement(ns + "Source", "Embedded"), new XElement(ns + "Value", ImageName), new XElement(ns + "Sizing", "FitProportional"),
                new XElement(ns + "Top", "0cm"), new XElement(ns + "Left", "0cm"), new XElement(ns + "Height", Size(height)),
                new XElement(ns + "Width", Size(width)), new XElement(ns + "Style"))));
            slot.Add(new XElement(ns + "KeepTogether", true), new XElement(ns + "Top", "0cm"), new XElement(ns + "Left", "0cm"),
                new XElement(ns + "Height", Size(height)), new XElement(ns + "Width", Size(width)),
                new XElement(ns + "Style", new XElement(ns + "BottomBorder", new XElement(ns + "Color", PrintReportStyle.Accent),
                    new XElement(ns + "Style", "Solid"), new XElement(ns + "Width", "1pt"))));
            return slot;
        }

        internal static double Length(XElement element)
        {
            var match = Regex.Match(element?.Value ?? "", @"^\s*([0-9]+(?:\.[0-9]+)?|\.[0-9]+)\s*(cm|mm|in|pt|pc)\s*$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            if (!match.Success) return 0;
            double number = double.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
            switch (match.Groups[2].Value.ToLowerInvariant())
            {
                case "in": return number * 2.54;
                case "mm": return number / 10;
                case "pt": return number * 2.54 / 72;
                case "pc": return number * 2.54 / 6;
                default: return number;
            }
        }

        internal static string Size(double value) => value.ToString("0.######", CultureInfo.InvariantCulture) + "cm";
        private static void SetLength(XElement element, XName name, double value) => element.SetElementValue(name, Size(value));
    }

    public static class ReportHeaderPreview
    {
        public static byte[] Render(ReportHeaderRecord header, bool landscape = false) =>
            header == null || !header.HasContent ? null : PrintHeaderPresentation.ComposeHeader(header, landscape ? 3508 : 2480);
    }
}
