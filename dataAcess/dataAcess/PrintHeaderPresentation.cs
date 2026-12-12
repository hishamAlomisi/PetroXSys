using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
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

        private static string ImageStamp(string path)
        {
            var file = new FileInfo(path);
            return file.Exists ? file.Length + "/" + file.LastWriteTimeUtc.Ticks : "-";
        }

        internal static Snapshot Read(string directory)
        {
            if (DisplayNumbers.PrintWithoutLetterhead)
                return new Snapshot { Suppressed = true, Signature = "without-letterhead" };

            string portrait = Path.Combine(directory, "Header.png"), landscape = Path.Combine(directory, "WideHeader.png");
            lock (imageLock)
            {
                string stamp = directory + "|" + ImageStamp(portrait) + "|" + ImageStamp(landscape);
                if (lastImages != null && stamp == lastImageStamp) return lastImages;
                var result = new Snapshot { Portrait = ReadImage(portrait), Landscape = ReadImage(landscape) };
                using (var hash = SHA256.Create())
                    result.Signature = Convert.ToBase64String(hash.ComputeHash(result.Portrait ?? Array.Empty<byte>())) + ":" +
                        Convert.ToBase64String(hash.ComputeHash(result.Landscape ?? Array.Empty<byte>()));
                // Retry a temporarily unreadable file even if its timestamp did not change.
                lastImageStamp = (result.Portrait == null && File.Exists(portrait)) ||
                    (result.Landscape == null && File.Exists(landscape)) ? null : stamp;
                return lastImages = result;
            }
        }

        private static byte[] ReadImage(string path)
        {
            try
            {
                byte[] bytes;
                using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                using (var copy = new MemoryStream()) { stream.CopyTo(copy); bytes = copy.ToArray(); }
                using (var stream = new MemoryStream(bytes))
                using (var image = Image.FromStream(stream, false, true))
                    return image.RawFormat.Guid == System.Drawing.Imaging.ImageFormat.Png.Guid ? bytes : null;
            }
            catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException || exception is ArgumentException || exception is OutOfMemoryException)
            { return null; }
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
            double ratio = landscape ? 3508d / 379 : 2480d / 379;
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
}
