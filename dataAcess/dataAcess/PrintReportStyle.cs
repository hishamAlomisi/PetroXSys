using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace dataAcess
{
    internal static class PrintReportStyle
    {
        internal static readonly string Accent = ReadMenuColor();
        private const string Ink = "#171C25";
        private const string Rule = "#B8BDC5";
        private const string StatementHeading = "Name=\"ReportHeading\"";

        private static readonly string[] legacyStatements = {
            ".AccountReport.rdlc", ".AccountReportByTotal.rdlc", ".AccountReportNotDetails.rdlc",
            ".AccountReportNotDetails2.rdlc", ".AllAccountReport.rdlc", ".AllAccountByAllCurrencyReport.rdlc", ".AllAccountsRpt.rdlc"
        };

        internal static bool IsStatement(string source, string name) =>
            source.IndexOf(StatementHeading, StringComparison.Ordinal) >= 0 ||
            name != null && legacyStatements.Any(suffix => name.EndsWith(suffix, StringComparison.OrdinalIgnoreCase));

        internal static (Size Paper, Margins Margins) FitStatementPage(XDocument xml, Size paper, Margins margins)
        {
            XNamespace ns = xml.Root.Name.Namespace;
            var page = xml.Descendants(ns + "Page").Single();
            var section = page.Parent;
            // WinForms PrintLayout renders with paper and margins rounded to hundredths of an inch.
            const double printerUnit = 2.54 / 100;
            const double borderClearance = .10; // cm, inside the printable area
            int PrinterUnits(double cm) => (int)Math.Round(cm / printerUnit);
            double Length(string name) => PrintHeaderPresentation.Length(page.Element(ns + name));
            double SetLength(string name, double nominal, int? units)
            {
                double cm = units.HasValue && units.Value != PrinterUnits(nominal) ? units.Value * printerUnit : nominal;
                page.SetElementValue(ns + name, PrintHeaderPresentation.Size(cm));
                return cm;
            }

            double width = Length("PageWidth"), height = Length("PageHeight");
            double designWidth = Math.Max(width - Length("LeftMargin") - Length("RightMargin"),
                PrintHeaderPresentation.Length(section.Element(ns + "Width")));
            if (!paper.IsEmpty && (paper.Width > paper.Height) != (width > height)) (width, height) = (height, width);
            width = SetLength("PageWidth", width, paper.IsEmpty ? (int?)null : paper.Width);
            height = SetLength("PageHeight", height, paper.IsEmpty ? (int?)null : paper.Height);
            double left = SetLength("LeftMargin", Length("LeftMargin"), margins?.Left);
            double right = SetLength("RightMargin", Length("RightMargin"), margins?.Right);
            double top = SetLength("TopMargin", Length("TopMargin"), margins?.Top);
            double bottom = SetLength("BottomMargin", Length("BottomMargin"), margins?.Bottom);
            var fitted = (new Size(PrinterUnits(width), PrinterUnits(height)),
                new Margins(PrinterUnits(left), PrinterUnits(right), PrinterUnits(top), PrinterUnits(bottom)));
            double printable = (PrinterUnits(width) - PrinterUnits(left) - PrinterUnits(right)) * printerUnit;
            double available = Math.Min(width - left - right, printable) - borderClearance;
            if (available <= 0 || designWidth <= 0) return fitted;

            double scale = available / designWidth;
            var dimensions = section.Descendants(ns + "ReportItems").Elements()
                .SelectMany(item => item.Elements().Where(e => e.Name == ns + "Left" || e.Name == ns + "Width"))
                .Concat(section.Descendants(ns + "TablixColumn").Elements(ns + "Width"))
                .Concat(section.Elements(ns + "Width"));
            foreach (var dimension in dimensions)
                dimension.Value = PrintHeaderPresentation.Size(PrintHeaderPresentation.Length(dimension) * scale);
            // Each detail group instance is a row, including all lines of a growing description.
            foreach (var member in section.Descendants(ns + "TablixRowHierarchy").Descendants(ns + "TablixMember")
                .Where(m => m.Element(ns + "Group") is XElement group && group.Element(ns + "GroupExpressions") == null &&
                    m.Element(ns + "TablixMembers") == null))
                member.SetElementValue(ns + "KeepTogether", true);
            return fitted;
        }

        internal static void FitStatementHeader(XDocument xml, IDictionary<string, string> values)
        {
            // RDLC page headers have fixed physical heights even when their textboxes can grow.
            XNamespace ns = xml.Root.Name.Namespace;
            var header = xml.Descendants(ns + "PageHeader").FirstOrDefault();
            if (header == null || !header.Descendants(ns + "Textbox").Any(b => (string)b.Attribute("Name") == "ReportHeading")) return;
            var bands = header.Element(ns + "ReportItems").Elements(ns + "Textbox")
                .GroupBy(box => PrintHeaderPresentation.Length(box.Element(ns + "Top"))).OrderBy(group => group.Key).ToArray();
            double growth = 0;
            using (var bitmap = new Bitmap(1, 1))
            {
                bitmap.SetResolution(96, 96);
                using var graphics = Graphics.FromImage(bitmap);
                using var format = new StringFormat(StringFormat.GenericTypographic) { FormatFlags = StringFormatFlags.DirectionRightToLeft };
                double pixelsPerCm = graphics.DpiY / 2.54;
                foreach (var band in bands)
                {
                    double nominal = band.Max(box => PrintHeaderPresentation.Length(box.Element(ns + "Height")));
                    double height = band.Any(box => (string)box.Attribute("Name") == "ReportHeading") ? .70 : nominal;
                    foreach (var box in band)
                    {
                        var run = box.Descendants(ns + "TextRun").First();
                        var reference = Regex.Match((string)run.Element(ns + "Value") ?? "", @"^=Parameters!(\w+)\.Value$");
                        if (!reference.Success || !values.TryGetValue(reference.Groups[1].Value, out string text) || string.IsNullOrEmpty(text)) continue;
                        var style = run.Element(ns + "Style");
                        float points = (float)(PrintHeaderPresentation.Length(style.Element(ns + "FontSize")) * 72 / 2.54);
                        using var font = new Font((string)style.Element(ns + "FontFamily") ?? "Arial", points, FontStyle.Bold, GraphicsUnit.Point);
                        var boxStyle = box.Element(ns + "Style");
                        double width = PrintHeaderPresentation.Length(box.Element(ns + "Width")) -
                            PrintHeaderPresentation.Length(boxStyle.Element(ns + "PaddingLeft")) -
                            PrintHeaderPresentation.Length(boxStyle.Element(ns + "PaddingRight"));
                        graphics.MeasureString(text, font, new SizeF((float)Math.Max(1, (width - .10) * pixelsPerCm), 100000),
                            format, out _, out int lines);
                        height = Math.Max(height, lines * font.GetHeight(graphics) * 1.12 / pixelsPerCm + .08);
                    }
                    foreach (var box in band)
                    {
                        box.SetElementValue(ns + "Top", PrintHeaderPresentation.Size(band.Key + growth));
                        box.SetElementValue(ns + "Height", PrintHeaderPresentation.Size(height));
                    }
                    growth += height - nominal;
                }
            }
            if (Math.Abs(growth) < .0001) return;
            header.SetElementValue(ns + "Height", PrintHeaderPresentation.Size(PrintHeaderPresentation.Length(header.Element(ns + "Height")) + growth));
        }

        private static string ReadMenuColor()
        {
            byte[] json = Encoding.UTF8.GetBytes(Presentation.PresentationDefaults.DisplaySettingsJson);
            using (var reader = JsonReaderWriterFactory.CreateJsonReader(json, XmlDictionaryReaderQuotas.Max))
            {
                int argb = (int)XDocument.Load(reader).Root.Element("MainMenu").Element("BackArgb");
                return "#" + (argb & 0xffffff).ToString("X6", CultureInfo.InvariantCulture);
            }
        }

        internal static void Apply(XDocument report, bool statementRows = false)
        {
            XNamespace ns = report.Root.Name.Namespace;
            bool list = report.Descendants(ns + "Body").Elements(ns + "ReportItems").Elements(ns + "Tablix")
                .Any(table => table.Element(ns + "TablixRowHierarchy")?.Element(ns + "TablixMembers")?.Elements()
                    .Skip(1).Any(member => member.Element(ns + "Group") != null) == true);
            if (list)
            {
                foreach (var page in report.Descendants(ns + "Page"))
                {
                    RepeatDocumentHeading(page, ns);
                    if (page.Element(ns + "PageFooter") == null) AddTableFooter(page, ns);
                }
                ApplyListStyle(report, ns, statementRows);
                return;
            }
            foreach (var table in report.Descendants(ns + "Tablix").ToArray()) StyleTable(table, ns);
            foreach (var box in report.Descendants(ns + "ReportItems").Elements(ns + "Textbox"))
            {
                var values = box.Descendants(ns + "TextRun").Elements(ns + "Value").Select(v => v.Value).ToArray();
                string value = values.FirstOrDefault() ?? "";
                var style = Style(box, ns);
                string background = (string)style.Element(ns + "BackgroundColor");
                bool title = IsTitle(value) || value.Trim().StartsWith("فاتورة ", StringComparison.Ordinal) && values.Length == 1;
                bool colored = background != null && !background.StartsWith("=") &&
                    !new[] { "White", "#FFFFFF", "#FFFEFE", "Transparent", "No Color" }.Contains(background, StringComparer.OrdinalIgnoreCase);
                bool band = title || colored && (background == Accent || values.All(v => !v.StartsWith("=")));
                if (band) style.SetElementValue(ns + "BackgroundColor", Accent);
                else if (colored) style.SetElementValue(ns + "BackgroundColor", "White");
                foreach (var run in box.Descendants(ns + "TextRun"))
                {
                    var text = Style(run, ns);
                    text.SetElementValue(ns + "FontFamily", "Segoe UI");
                    if (band)
                    {
                        text.SetElementValue(ns + "Color", "White");
                        text.SetElementValue(ns + "FontWeight", "Bold");
                    }
                    else if (colored) text.SetElementValue(ns + "Color", Ink);
                }
            }
            foreach (var page in report.Descendants(ns + "Page").ToArray())
            {
                RepeatDocumentHeading(page, ns);
                var footer = page.Element(ns + "PageFooter") ?? AddTableFooter(page, ns);
                if (footer == null) continue;
                var separator = footer.Element(ns + "ReportItems")?.Elements(ns + "Line")
                    .FirstOrDefault(line => (string)line.Attribute("Name") == "AuditSeparator");
                SetRule(Style(separator ?? footer, ns), ns + (separator == null ? "TopBorder" : "Border"), Accent, "0.8pt");
            }
        }

        // Physical measurements from the printed reference: Arial Bold, white paper,
        // pale blue column headings, 0.375 pt black rules and maroon summary text.
        private const string ColumnBlue = "#C0E0FF";
        internal const string TotalRed = "#800000";

        private static void ListFont(XElement run, XNamespace ns, string size, string color)
        {
            var style = Style(run, ns);
            style.SetElementValue(ns + "FontFamily", "Arial");
            style.SetElementValue(ns + "FontWeight", "Bold");
            style.SetElementValue(ns + "FontSize", size);
            style.SetElementValue(ns + "Color", color);
        }

        private static void ListBorder(XElement style, XNamespace ns, string width)
        {
            foreach (var side in style.Elements().Where(e => e.Name.LocalName.EndsWith("Border", StringComparison.Ordinal)).ToArray()) side.Remove();
            SetRule(style, ns + "Border", "Black", width);
        }

        private static void ApplyListStyle(XDocument report, XNamespace ns, bool statementRows)
        {
            if (statementRows)
                report.Descendants(ns + "DataSet").Single().Element(ns + "Fields").Add(new XElement(ns + "Field",
                    new XAttribute("Name", "printRowColor"), new XElement(ns + "DataField", "printRowColor")));
            foreach (var table in report.Descendants(ns + "Tablix"))
            {
                var body = table.Element(ns + "TablixBody");
                var rows = body?.Element(ns + "TablixRows")?.Elements(ns + "TablixRow").ToArray();
                var members = table.Element(ns + "TablixRowHierarchy")?.Element(ns + "TablixMembers")?.Elements().ToArray();
                if (rows == null || members == null || members.Length != rows.Length) continue;
                int detail = Array.FindIndex(members, m => m.Element(ns + "Group") != null);
                if (detail < 1) continue;
                double oldHeight = PrintHeaderPresentation.Length(table.Element(ns + "Height"));
                var captions = rows[detail - 1].Descendants(ns + "TablixCell")
                    .Select(cell => (string)cell.Descendants(ns + "Value").FirstOrDefault() ?? "").ToArray();
                bool statementNotes = rows[detail].Descendants(ns + "Value").Any(v => v.Value == "=Fields!details.Value");
                for (int i = 0; i < rows.Length; i++)
                {
                    bool heading = i < detail;
                    if (heading)
                    {
                        members[i].SetElementValue(ns + "KeepWithGroup", "After");
                        members[i].SetElementValue(ns + "RepeatOnNewPage", true);
                    }
                    rows[i].SetElementValue(ns + "Height", heading ? "18pt" : "13.5pt");
                    var cells = rows[i].Element(ns + "TablixCells").Elements(ns + "TablixCell").ToArray();
                    for (int j = 0; j < cells.Length; j++)
                    {
                        var box = cells[j].Element(ns + "CellContents")?.Element(ns + "Textbox");
                        if (box == null) continue;
                        var runs = box.Descendants(ns + "TextRun").ToArray();
                        bool title = heading && runs.Any(run => IsTitle((string)run.Element(ns + "Value") ?? ""));
                        var style = Style(box, ns);
                        string old = (string)style.Element(ns + "BackgroundColor") ?? "";
                        string color = i > detail ? TotalRed : "Black";
                        if (!heading && statementRows && old == "=IIf(Fields!isSummary.Value, \"#011446\", \"White\")")
                            color = "=Fields!printRowColor.Value";
                        else if (!heading && old.StartsWith("=") && old.IndexOf("RowNumber", StringComparison.OrdinalIgnoreCase) < 0)
                        {
                            // Keep the template's summary/discrepancy conditions; express the emphasis in ink.
                            color = Regex.Replace(old, @"""(#[0-9a-f]{6}|White|Black|NavajoWhite|Lavender|Silver|Gainsboro|LightGray|Transparent)""",
                                m => new[] { "White", "#FFFFFF", "#F2FFD4", "#EAF1F8", "Transparent" }.Contains(m.Groups[1].Value,
                                    StringComparer.OrdinalIgnoreCase) ? "\"Black\"" : "\"" + TotalRed + "\"", RegexOptions.IgnoreCase);
                            if (statementNotes)
                                color = color.Replace("Fields!isSummary.Value", "(Fields!isSummary.Value OrElse CStr(Fields!details.Value) = \"رصيد سابق\")");
                        }
                        string caption = j < captions.Length ? captions[j] : "";
                        string size = title ? "11pt" : heading ? "10pt" : caption.Contains("تاريخ") ? "8pt" :
                            caption.Contains("بيان") || caption.Contains("تفاصيل") ? "10pt" : caption.Contains("مدين")|| caption.Contains("دائن")|| caption.Contains("الرصيد") ? "8.2pt": "9pt";
                        style.SetElementValue(ns + "BackgroundColor", heading && !title ? ColumnBlue : "White");
                        ListBorder(style, ns, "0.375pt");
                        style.SetElementValue(ns + "VerticalAlign", "Middle");
                        style.SetElementValue(ns + "PaddingLeft", "1.5pt");
                        style.SetElementValue(ns + "PaddingRight", "1.5pt");
                        style.SetElementValue(ns + "PaddingTop", "0pt");
                        style.SetElementValue(ns + "PaddingBottom", "0pt");
                        box.SetElementValue(ns + "CanGrow", true);
                        if (heading || DisplayNumbers.IsQuantity(caption))
                            foreach (var paragraph in box.Descendants(ns + "Paragraph"))
                                Style(paragraph, ns).SetElementValue(ns + "TextAlign", heading ? "Center" : "Right");
                        foreach (var run in runs) ListFont(run, ns, size, color);
                    }
                }
                double height = rows.Sum(row => PrintHeaderPresentation.Length(row.Element(ns + "Height")));
                table.SetElementValue(ns + "Height", PrintHeaderPresentation.Size(height));
                var items = table.Parent;
                if (items.Parent.Name != ns + "Body") continue;
                double bottom = PrintHeaderPresentation.Length(table.Element(ns + "Top")) + oldHeight;
                foreach (var sibling in items.Elements().Where(item => item != table))
                {
                    double top = PrintHeaderPresentation.Length(sibling.Element(ns + "Top"));
                    if (top >= bottom - .0001)
                        sibling.SetElementValue(ns + "Top", PrintHeaderPresentation.Size(top + height - oldHeight));
                }
                // RDLC reserves trailing design space after the table on the last physical page.
                items.Parent.SetElementValue(ns + "Height", PrintHeaderPresentation.Size(items.Elements().Max(item =>
                    PrintHeaderPresentation.Length(item.Element(ns + "Top")) + PrintHeaderPresentation.Length(item.Element(ns + "Height")))));
            }

            foreach (var box in report.Descendants(ns + "ReportItems").Elements(ns + "Textbox"))
            {
                var style = Style(box, ns);
                style.SetElementValue(ns + "BackgroundColor", "White");
                bool footer = box.Ancestors(ns + "PageFooter").Any();
                string name = (string)box.Attribute("Name");
                foreach (var border in style.Elements().Where(e => e.Name.LocalName.EndsWith("Border", StringComparison.Ordinal)))
                    border.SetElementValue(ns + "Color", "Black");
                foreach (var run in box.Descendants(ns + "TextRun"))
                {
                    string value = (string)run.Element(ns + "Value") ?? "";
                    ListFont(run, ns, footer ? "8pt" : IsTitle(value) ? "11pt" : "10pt",
                        name == "AccountNumberValue" || name == "CurrencyValue" ? TotalRed : "Black");
                }
            }
            foreach (var slot in report.Descendants(ns + "Rectangle").Where(e => ((string)e.Attribute("Name") ?? "")
                .StartsWith("PetroXLetterheadSlot", StringComparison.Ordinal)))
                ListBorder(Style(slot, ns), ns, "1pt");
            foreach (var footer in report.Descendants(ns + "PageFooter"))
            {
                var items = footer.Element(ns + "ReportItems");
                var boxes = items?.Elements(ns + "Textbox").ToArray() ?? Array.Empty<XElement>();
                var time = boxes.FirstOrDefault(b => b.Descendants(ns + "Value").Any(v => v.Value.Contains("Globals!ExecutionTime")));
                var user = boxes.FirstOrDefault(b => b.Descendants(ns + "Value").Any(v => v.Value.Contains("مستخدم") || v.Value.Contains("المستخدم")));
                if (time != null && user != null && PrintHeaderPresentation.Length(time.Element(ns + "Left")) <
                    PrintHeaderPresentation.Length(user.Element(ns + "Left")))
                {
                    string userLeft = (string)user.Element(ns + "Left") ?? "0cm";
                    string userWidth = (string)user.Element(ns + "Width");
                    user.SetElementValue(ns + "Left", (string)time.Element(ns + "Left") ?? "0cm");
                    user.SetElementValue(ns + "Width", (string)time.Element(ns + "Width"));
                    time.SetElementValue(ns + "Left", userLeft);
                    time.SetElementValue(ns + "Width", userWidth);
                }
                var line = items?.Elements(ns + "Line")
                    .FirstOrDefault(item => (string)item.Attribute("Name") == "AuditSeparator");
                SetRule(Style(line ?? footer, ns), ns + (line == null ? "TopBorder" : "Border"), "Black", "1pt");
            }
        }

        private static bool IsTitle(string value) =>
            new[] { "=Parameters!reportTitle.Value", "=Parameters!Title.Value", "=Parameters!Description.Value", "=Fields!type.Value" }
                .Contains(value.Trim(), StringComparer.OrdinalIgnoreCase);

        private static XElement Style(XElement item, XNamespace ns)
        {
            var result = item.Element(ns + "Style");
            if (result == null) item.Add(result = new XElement(ns + "Style"));
            return result;
        }

        private static void SetRule(XElement style, XName side, string color, string width)
        {
            XNamespace ns = side.Namespace;
            var border = style.Element(side);
            if (border == null) style.Add(border = new XElement(side));
            border.SetElementValue(ns + "Style", "Solid");
            border.SetElementValue(ns + "Color", color);
            border.SetElementValue(ns + "Width", width);
        }

        private static void StyleTable(XElement table, XNamespace ns)
        {
            var rows = table.Element(ns + "TablixBody")?.Element(ns + "TablixRows")?.Elements().ToArray();
            var members = table.Element(ns + "TablixRowHierarchy")?.Element(ns + "TablixMembers")?.Elements().ToArray();
            if (rows == null || members == null) return;
            // A tabular report has static headings followed by a dynamic detail group.
            // Form-style vouchers can instead have several static rows inside one group.
            int detail = Array.FindIndex(members, member => member.Element(ns + "Group") != null);
            bool flat = members.Length == rows.Length && members.All(m => m.Element(ns + "TablixMembers") == null);
            for (int i = 0; i < rows.Length; i++)
            {
                bool heading = flat && detail > i;
                if (heading)
                {
                    members[i].SetElementValue(ns + "KeepWithGroup", "After");
                    members[i].SetElementValue(ns + "RepeatOnNewPage", true);
                }
                foreach (var box in rows[i].Elements(ns + "TablixCells").Elements(ns + "TablixCell")
                    .Elements(ns + "CellContents").Elements(ns + "Textbox"))
                {
                    var style = Style(box, ns);
                    var runs = box.Descendants(ns + "TextRun").ToArray();
                    string old = (string)style.Element(ns + "BackgroundColor") ?? "";
                    bool literal = runs.Length > 0 && runs.All(run => !((string)run.Element(ns + "Value") ?? "").StartsWith("="));
                    bool band = heading || !flat && (literal || runs.Any(run => IsTitle((string)run.Element(ns + "Value") ?? "")));
                    string background = band ? Accent : "White";
                    string foreground = band ? "White" : Ink;
                    if (!band && old.StartsWith("="))
                    {
                        // Preserve the condition identifying a total, a discrepancy or an alternating row.
                        background = Regex.Replace(old, @"""(#[0-9a-f]{6}|White|Black|NavajoWhite|Lavender|Silver|Gainsboro|LightGray|Transparent)""", m =>
                        {
                            string color = m.Groups[1].Value.ToUpperInvariant();
                            if (color == "WHITE" || color == "#FFFFFF" || color == "TRANSPARENT") return "\"White\"";
                            if (color == "#FCE8E6") return "\"#FCE8E6\"";
                            if (color == "#F2FFD4") return "\"White\"";
                            if (color == "#EAF1F8" || old.IndexOf("RowNumber", StringComparison.OrdinalIgnoreCase) >= 0) return "\"#F3F3F3\"";
                            return "\"" + Accent + "\"";
                        }, RegexOptions.IgnoreCase);
                        foreground = "=IIf((" + background.Substring(1) + ") = \"" + Accent + "\", \"White\", \"" + Ink + "\")";
                    }
                    style.SetElementValue(ns + "BackgroundColor", background);
                    SetRule(style, ns + "Border", band ? "White" : Rule, "0.5pt");
                    foreach (var run in runs)
                    {
                        var text = Style(run, ns);
                        text.SetElementValue(ns + "FontFamily", "Segoe UI");
                        text.SetElementValue(ns + "Color", foreground);
                        if (band) text.SetElementValue(ns + "FontWeight", "Bold");
                        if (heading && IsTitle((string)run.Element(ns + "Value") ?? "")) text.SetElementValue(ns + "FontSize", "10pt");
                    }
                }
            }
        }

        private static void RepeatDocumentHeading(XElement page, XNamespace ns)
        {
            var body = page.Parent.Element(ns + "Body");
            var items = body?.Element(ns + "ReportItems");
            var table = items?.Elements(ns + "Tablix").OrderBy(item => PrintHeaderPresentation.Length(item.Element(ns + "Top"))).FirstOrDefault();
            if (table == null)
            {
                // Invoices have their number, date and title alongside a rectangle containing the line items.
                var title = items?.Elements(ns + "Textbox").FirstOrDefault(box => box.Descendants(ns + "Value")
                    .Any(value => value.Value.Trim().StartsWith("فاتورة ", StringComparison.Ordinal)));
                var lines = items?.Elements(ns + "Rectangle").FirstOrDefault(rect => rect.Descendants(ns + "Tablix").Any());
                if (title == null || lines == null) return;
                double titleTop = PrintHeaderPresentation.Length(title.Element(ns + "Top"));
                var captions = items.Elements(ns + "Textbox").Where(box =>
                    Math.Abs(PrintHeaderPresentation.Length(box.Element(ns + "Top")) - titleTop) < .05).ToArray();
                var invoiceHeader = Header(page, ns);
                double imageHeight = PrintHeaderPresentation.Length(invoiceHeader.Element(ns + "Height"));
                foreach (var caption in captions)
                {
                    caption.Remove();
                    caption.SetElementValue(ns + "Top", PrintHeaderPresentation.Size(imageHeight + .12));
                    invoiceHeader.Element(ns + "ReportItems").Add(caption);
                }
                invoiceHeader.SetElementValue(ns + "Height", PrintHeaderPresentation.Size(imageHeight + .22 +
                    captions.Max(box => PrintHeaderPresentation.Length(box.Element(ns + "Height")))));
                ShiftBody(body, ns, PrintHeaderPresentation.Length(lines.Element(ns + "Top")));
                return;
            }
            double top = PrintHeaderPresentation.Length(table.Element(ns + "Top"));
            var prefix = items.Elements().Where(item => item != table &&
                PrintHeaderPresentation.Length(item.Element(ns + "Top")) + PrintHeaderPresentation.Length(item.Element(ns + "Height")) <= top + .0001).ToArray();
            if (prefix.Length == 0 || !prefix.Any(item => item.Name == ns + "Textbox" &&
                item.Descendants(ns + "Value").Any(v => IsTitle(v.Value) || v.Value == "=Parameters!Description.Value"))) return;
            // Header expressions may use an explicit data-set aggregate but never a body report-item reference.
            if (prefix.Any(item => item.Name != ns + "Textbox" && item.Name != ns + "Line" &&
                !((string)item.Attribute("Name") ?? "").StartsWith("PetroXLetterheadSlot", StringComparison.Ordinal))) return;
            var header = Header(page, ns);
            var headerItems = header.Element(ns + "ReportItems");
            double height = PrintHeaderPresentation.Length(header.Element(ns + "Height"));
            foreach (var item in prefix)
            {
                double y = PrintHeaderPresentation.Length(item.Element(ns + "Top"));
                item.Remove();
                item.SetElementValue(ns + "Top", PrintHeaderPresentation.Size(height + y));
                headerItems.Add(item);
            }
            header.SetElementValue(ns + "Height", PrintHeaderPresentation.Size(height + top));
            ShiftBody(body, ns, top);
        }

        private static XElement Header(XElement page, XNamespace ns)
        {
            var header = page.Element(ns + "PageHeader");
            if (header == null) page.AddFirst(header = new XElement(ns + "PageHeader", new XElement(ns + "Height", "0cm"),
                new XElement(ns + "PrintOnFirstPage", true), new XElement(ns + "PrintOnLastPage", true)));
            if (header.Element(ns + "ReportItems") == null) header.Add(new XElement(ns + "ReportItems"));
            return header;
        }

        private static void ShiftBody(XElement body, XNamespace ns, double distance)
        {
            foreach (var item in body.Element(ns + "ReportItems").Elements())
                item.SetElementValue(ns + "Top", PrintHeaderPresentation.Size(Math.Max(0, PrintHeaderPresentation.Length(item.Element(ns + "Top")) - distance)));
            body.SetElementValue(ns + "Height", PrintHeaderPresentation.Size(Math.Max(0, PrintHeaderPresentation.Length(body.Element(ns + "Height")) - distance)));
        }

        private static XElement AddTableFooter(XElement page, XNamespace ns)
        {
            var body = page.Parent.Element(ns + "Body");
            var table = body?.Descendants(ns + "Tablix").FirstOrDefault();
            if (table == null || PrintHeaderPresentation.Length(page.Element(ns + "PageHeight")) < 18 ||
                PrintHeaderPresentation.Length(page.Element(ns + "PageWidth")) < 18) return null;
            var items = new XElement(ns + "ReportItems");
            var footer = new XElement(ns + "PageFooter", new XElement(ns + "Height", "0.72cm"),
                new XElement(ns + "PrintOnFirstPage", true), new XElement(ns + "PrintOnLastPage", true), items);
            page.Add(footer);
            double width = PrintHeaderPresentation.Length(page.Parent.Element(ns + "Width"));
            var audit = body.Element(ns + "ReportItems").Elements(ns + "Textbox").ToArray();
            void Add(string name, string value, double left, XElement original = null)
            {
                var box = original;
                if (box == null)
                {
                    var run = new XElement(ns + "TextRun", new XElement(ns + "Value", value),
                        new XElement(ns + "Style", new XElement(ns + "FontFamily", "Segoe UI"), new XElement(ns + "FontSize", "9pt")));
                    box = new XElement(ns + "Textbox", new XAttribute("Name", name), new XElement(ns + "Paragraphs",
                        new XElement(ns + "Paragraph", new XElement(ns + "TextRuns", run), new XElement(ns + "Style",
                            new XElement(ns + "TextAlign", "Center")))));
                }
                else box.Remove();
                box.SetElementValue(ns + "Top", "0.04cm");
                box.SetElementValue(ns + "Left", PrintHeaderPresentation.Size(width * left / 3));
                box.SetElementValue(ns + "Height", "0.63cm");
                box.SetElementValue(ns + "Width", PrintHeaderPresentation.Size(width / 3));
                var style = Style(box, ns);
                style.SetElementValue(ns + "Direction", "RTL");
                style.SetElementValue(ns + "VerticalAlign", "Middle");
                items.Add(box);
            }
            var time = audit.FirstOrDefault(box => box.Descendants(ns + "Value").Any(v => v.Value == "=Globals!ExecutionTime"));
            var user = audit.FirstOrDefault(box => box.Descendants(ns + "Value").Any(v => v.Value.Trim().StartsWith("المستخدم", StringComparison.Ordinal)));
            Add("PetroXPrintTime", "=CDate(Globals!ExecutionTime).ToString(\"dd/MM/yyyy  HH:mm\", System.Globalization.CultureInfo.InvariantCulture)", 0, time);
            Add("PetroXPageNumber", "=\"الصفحة \" & Globals!PageNumber & \" من \" & Globals!TotalPages", 1);
            Add("PetroXPrintUser", "=\"مستخدم الطباعة: \" & \"" + (clsSettings.userName ?? "").Replace("\"", "\"\"") + "\"", 2, user);
            return footer;
        }
    }
}
