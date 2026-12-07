using System;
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
        }

        private const string ImageName = "PetroXLetterheadImage";
        private static readonly ConditionalWeakTable<ReportViewer, object> viewers = new ConditionalWeakTable<ReportViewer, object>();
        private static readonly Regex identity = new Regex(@"(?:Fields|Parameters)!\[?(?:ExchangeName[AE]|Address[AE]|Tell|arabicName|englishName|arabicAddress|englishAddress|theName_param|theAddress_param|thetell_param|image_param)\]?\.Value", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        internal static Snapshot Read(string directory)
        {
            var result = new Snapshot { Portrait = ReadImage(Path.Combine(directory, "Header.png")), Landscape = ReadImage(Path.Combine(directory, "WideHeader.png")) };
            using (var hash = SHA256.Create())
                result.Signature = Convert.ToBase64String(hash.ComputeHash(result.Portrait ?? Array.Empty<byte>())) + ":" +
                    Convert.ToBase64String(hash.ComputeHash(result.Landscape ?? Array.Empty<byte>()));
            return result;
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

        internal static void PrepareViewer(ReportViewer viewer)
        {
            PrintNumberPresentation.Apply(viewer.LocalReport);
            if (viewers.TryGetValue(viewer, out _)) return;
            viewers.Add(viewer, new object());
            viewer.ReportRefresh += (sender, args) => PrintNumberPresentation.Apply(viewer.LocalReport);
            viewer.PrintingBegin += (sender, args) => PrintNumberPresentation.Apply(viewer.LocalReport);
            viewer.ReportExport += (sender, args) => PrintNumberPresentation.Apply(viewer.LocalReport);
            viewer.RenderingBegin += (sender, args) => PrintNumberPresentation.Apply(viewer.LocalReport);
        }

        internal static string Definition(string source, Snapshot snapshot)
        {
            var xml = XDocument.Parse(source, LoadOptions.PreserveWhitespace);
            XNamespace ns = xml.Root.Name.Namespace;
            var page = xml.Descendants(ns + "Page").FirstOrDefault(element => element.Element(ns + "PageWidth") != null);
            if (page == null) return source;
            double pageWidth = Length(page.Element(ns + "PageWidth")), pageHeight = Length(page.Element(ns + "PageHeight"));
            bool landscape = pageWidth > pageHeight;
            double availableWidth = pageWidth - Length(page.Element(ns + "LeftMargin")) - Length(page.Element(ns + "RightMargin"));
            var section = page.Parent;
            double reportWidth = Length(section.Element(ns + "Width"));
            double width = reportWidth > 0 ? Math.Min(reportWidth, availableWidth) : availableWidth;
            if (width <= 0) return source;
            byte[] image = landscape ? snapshot.Landscape : snapshot.Portrait;
            double ratio = landscape ? 3508d / 379 : 2480d / 379;
            int slots = 0;
            foreach (var items in xml.Descendants(ns + "ReportItems").ToArray())
            {
                var company = items.Elements().Where(item => (item.Name == ns + "Textbox" || item.Name == ns + "Image") &&
                    item.Descendants(ns + "Value").Any(value => identity.IsMatch(value.Value))).ToArray();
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
            if (slots == 0 && pageWidth >= 18 && pageHeight >= 18)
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
            return xml.ToString(SaveOptions.DisableFormatting);
        }

        private static XElement Slot(XNamespace ns, int index, double width, double height, bool image)
        {
            var slot = new XElement(ns + "Rectangle", new XAttribute("Name", "PetroXLetterheadSlot" + index));
            if (image) slot.Add(new XElement(ns + "ReportItems", new XElement(ns + "Image", new XAttribute("Name", "PetroXLetterhead" + index),
                new XElement(ns + "Source", "Embedded"), new XElement(ns + "Value", ImageName), new XElement(ns + "Sizing", "FitProportional"),
                new XElement(ns + "Top", "0cm"), new XElement(ns + "Left", "0cm"), new XElement(ns + "Height", Size(height)),
                new XElement(ns + "Width", Size(width)), new XElement(ns + "Style"))));
            slot.Add(new XElement(ns + "KeepTogether", true), new XElement(ns + "Top", "0cm"), new XElement(ns + "Left", "0cm"),
                new XElement(ns + "Height", Size(height)), new XElement(ns + "Width", Size(width)), new XElement(ns + "Style"));
            return slot;
        }

        private static double Length(XElement element)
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

        private static string Size(double value) => value.ToString("0.######", CultureInfo.InvariantCulture) + "cm";
        private static void SetLength(XElement element, XName name, double value) => element.SetElementValue(name, Size(value));
    }
}
