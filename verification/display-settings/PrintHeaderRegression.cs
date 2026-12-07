using System;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using System.Xml.Linq;
using Microsoft.Reporting.WinForms;
using dataAcess;

internal static class PrintHeaderRegression
{
    private static int checks;
    private static readonly Type headers = typeof(DisplayNumbers).Assembly.GetType("dataAcess.PrintHeaderPresentation", true);
    private static readonly Regex company = new Regex(@"(?:Fields|Parameters)!(?:ExchangeName[AE]|Address[AE]|Tell|arabicName|englishName|arabicAddress|englishAddress|theName_param|theAddress_param|thetell_param|image_param)\.Value", RegexOptions.IgnoreCase);
    private static readonly string directory = AppDomain.CurrentDomain.BaseDirectory;
    private static string output;
    private static object Read() { return headers.GetMethod("Read", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, new object[] { directory }); }
    private static string Definition(string source) { return (string)headers.GetMethod("Definition", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, new[] { (object)source, Read() }); }
    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
        checks++;
    }
    private static void ImageFile(string name, Color color)
    {
        using (var bitmap = new Bitmap(name == "Header.png" ? 2480 : 3508, 379))
        using (var graphics = Graphics.FromImage(bitmap))
        { graphics.Clear(color); bitmap.Save(Path.Combine(directory, name), ImageFormat.Png); }
    }
    private static double Length(XElement element)
    {
        string value = element.Value;
        double number = double.Parse(Regex.Match(value, @"[\d.]+").Value, CultureInfo.InvariantCulture);
        return value.EndsWith("in") ? number * 2.54 : value.EndsWith("mm") ? number / 10 : number;
    }
    private static void Inventory(string root)
    {
        int templates = 0;
        foreach (string path in Directory.GetFiles(Path.Combine(root, "PetroX"), "*.rdlc").Concat(Directory.GetFiles(Path.Combine(root, "dataAcess"), "*.rdlc")))
        {
            var original = XDocument.Load(path);
            var prepared = XDocument.Parse(Definition(original.ToString()));
            XNamespace ns = prepared.Root.Name.Namespace;
            string label = Path.GetFileName(path);
            Check(!prepared.Descendants(ns + "ReportItems").Descendants(ns + "Value").Any(value => company.IsMatch(value.Value)), label + ": old company header is still displayed");
            foreach (string property in new[] { "PageWidth", "PageHeight", "LeftMargin", "RightMargin", "TopMargin", "BottomMargin" })
                Check(original.Descendants(ns + property).Select(element => element.Value).SequenceEqual(prepared.Descendants(ns + property).Select(element => element.Value)), label + ": paper geometry changed: " + property);
            Check(original.Descendants(ns + "DataSet").Select(element => element.ToString()).SequenceEqual(prepared.Descendants(ns + "DataSet").Select(element => element.ToString())), label + ": data set changed");
            Check(original.Descendants(ns + "Tablix").Select(element => element.Element(ns + "TablixBody").ToString()).SequenceEqual(prepared.Descendants(ns + "Tablix").Select(element => element.Element(ns + "TablixBody").ToString())), label + ": table contents changed");
            foreach (var slot in prepared.Descendants(ns + "Rectangle").Where(element => ((string)element.Attribute("Name") ?? "").StartsWith("PetroXLetterheadSlot")))
            {
                var page = prepared.Descendants(ns + "Page").First();
                double available = Length(page.Element(ns + "PageWidth")) - Length(page.Element(ns + "LeftMargin")) - Length(page.Element(ns + "RightMargin"));
                Check(Length(slot.Element(ns + "Width")) <= available + .00001, label + ": header crosses margins");
            }
            using (var report = new LocalReport())
            using (var reader = new StringReader(prepared.ToString()))
            { report.LoadReportDefinition(reader); report.GetParameters(); checks++; }
            templates++;
        }
        Console.WriteLine("PASS " + templates + " production templates: old header removal, RDLC validation, preserved margins and data/table definitions");
    }
    private static string Fixture(bool landscape)
    {
        string width = landscape ? "29.7" : "21", height = landscape ? "21" : "29.7", body = landscape ? "27.7" : "19";
        return "<Report xmlns=\"http://schemas.microsoft.com/sqlserver/reporting/2008/01/reportdefinition\"><Body><ReportItems><Textbox Name=\"ReportTitle\"><Paragraphs><Paragraph><TextRuns><TextRun><Value>=Parameters!Title.Value</Value><Style /></TextRun></TextRuns><Style /></Paragraph></Paragraphs><Top>0cm</Top><Left>0cm</Left><Height>1cm</Height><Width>" + body + "cm</Width><Style /></Textbox></ReportItems><Height>2cm</Height><Style /></Body><Width>" + body + "cm</Width><Page><PageHeader><Height>3.2cm</Height><PrintOnFirstPage>true</PrintOnFirstPage><PrintOnLastPage>true</PrintOnLastPage><ReportItems><Textbox Name=\"OldCompany\"><Paragraphs><Paragraph><TextRuns><TextRun><Value>=Parameters!arabicName.Value</Value><Style /></TextRun></TextRuns><Style /></Paragraph></Paragraphs><Top>0cm</Top><Left>0cm</Left><Height>3cm</Height><Width>" + body + "cm</Width><Style /></Textbox></ReportItems><Style /></PageHeader><PageHeight>" + height + "cm</PageHeight><PageWidth>" + width + "cm</PageWidth><LeftMargin>1cm</LeftMargin><RightMargin>1cm</RightMargin><TopMargin>1cm</TopMargin><BottomMargin>1cm</BottomMargin><Style /></Page><ReportParameters><ReportParameter Name=\"arabicName\"><DataType>String</DataType><Prompt>Company</Prompt></ReportParameter><ReportParameter Name=\"Title\"><DataType>String</DataType><Prompt>Title</Prompt></ReportParameter></ReportParameters><Language>en-US</Language></Report>";
    }
    private static void Configure(LocalReport report, bool landscape)
    {
        using (var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(Fixture(landscape)))) DisplayNumbers.LoadPrintDefinition(report, stream);
        report.SetParameters(new[] { new ReportParameter("arabicName", "OLD COMPANY MUST NOT PRINT"), new ReportParameter("Title", "Preserved document title") });
    }
    private static Bitmap Render(LocalReport report, string name)
    {
        byte[] bytes = report.Render("IMAGE", "<DeviceInfo><OutputFormat>PNG</OutputFormat><DpiX>100</DpiX><DpiY>100</DpiY></DeviceInfo>");
        File.WriteAllBytes(Path.Combine(output, name + ".png"), bytes);
        using (var stream = new MemoryStream(bytes))
        using (var bitmap = new Bitmap(stream)) return new Bitmap(bitmap);
    }
    private static void ColorAtHeader(Bitmap bitmap, Color expected)
    {
        Color actual = bitmap.GetPixel(bitmap.Width / 2, 70);
        Check(Math.Abs(actual.R - expected.R) < 8 && Math.Abs(actual.G - expected.G) < 8 && Math.Abs(actual.B - expected.B) < 8, "Rendered header image is wrong: " + actual + " expected " + expected);
    }
    private static void ReloadChecks()
    {
        ImageFile("Header.png", Color.Red); ImageFile("WideHeader.png", Color.Blue);
        using (var portrait = new LocalReport())
        using (var landscape = new LocalReport())
        {
            Configure(portrait, false); Configure(landscape, true);
            DisplayNumbers.FormatPrintRows(portrait); DisplayNumbers.FormatPrintRows(landscape);
            using (var bitmap = Render(portrait, "portrait-red")) { Check(bitmap.Width < bitmap.Height, "Portrait orientation changed"); ColorAtHeader(bitmap, Color.Red); }
            using (var bitmap = Render(landscape, "landscape-blue")) { Check(bitmap.Width > bitmap.Height, "Landscape orientation changed"); ColorAtHeader(bitmap, Color.Blue); }
            ImageFile("Header.png", Color.Green);
            DisplayNumbers.FormatPrintRows(portrait);
            using (var bitmap = Render(portrait, "portrait-replaced")) ColorAtHeader(bitmap, Color.Green);
            File.Delete(Path.Combine(directory, "Header.png"));
            DisplayNumbers.FormatPrintRows(portrait);
            using (var bitmap = Render(portrait, "portrait-missing")) ColorAtHeader(bitmap, Color.White);
            DisplayNumbers.FormatPrintRows(landscape);
            using (var bitmap = Render(landscape, "landscape-still-blue")) ColorAtHeader(bitmap, Color.Blue);
            File.WriteAllText(Path.Combine(directory, "Header.png"), "incomplete png during replacement");
            DisplayNumbers.FormatPrintRows(portrait);
            using (var bitmap = Render(portrait, "portrait-invalid")) ColorAtHeader(bitmap, Color.White);
            Check(portrait.GetParameters()["Title"].Values.Single() == "Preserved document title", "Header reload changed document parameters");
        }
        Console.WriteLine("PASS rendered portrait/landscape selection, live replacement, missing/corrupt image and preserved report parameters");
    }
    private static void ViewerChecks()
    {
        ImageFile("Header.png", Color.Red);
        using (var form = new Form { ShowInTaskbar = false, Width = 800, Height = 600, StartPosition = FormStartPosition.Manual, Location = new Point(-5000, -5000) })
        using (var viewer = new ReportViewer { Dock = DockStyle.Fill })
        {
            form.Controls.Add(viewer); form.Show(); Configure(viewer.LocalReport, false); DisplayNumbers.PreparePrintViewer(viewer);
            bool done = false; Exception failure = null;
            viewer.RenderingComplete += (sender, args) => { failure = args.Exception; done = true; };
            viewer.RefreshReport(); Wait(() => done); Check(failure == null, "Initial viewer render failed: " + failure);
            ImageFile("Header.png", Color.Purple); done = false;
            viewer.RefreshReport(); Wait(() => done); Check(failure == null, "Viewer image replacement failed: " + failure);
            using (var bitmap = Render(viewer.LocalReport, "viewer-replaced")) ColorAtHeader(bitmap, Color.Purple);
            form.Close();
        }
        Console.WriteLine("PASS actual ReportViewer refresh reloads the current application-directory image");
    }
    private static void Wait(Func<bool> done)
    {
        DateTime limit = DateTime.UtcNow.AddSeconds(40);
        while (!done() && DateTime.UtcNow < limit) { Application.DoEvents(); Thread.Sleep(20); }
        Check(done(), "Report viewer render timed out");
    }
    private static void ProductionPreview(string root, string relative, string name)
    {
        string source = File.ReadAllText(Path.Combine(root, relative));
        var xml = XDocument.Parse(source); XNamespace ns = xml.Root.Name.Namespace;
        using (var report = new LocalReport())
        {
            using (var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(source))) DisplayNumbers.LoadPrintDefinition(report, stream);
            foreach (var dataset in xml.Descendants(ns + "DataSet"))
            {
                var table = new DataTable();
                foreach (var field in dataset.Element(ns + "Fields").Elements(ns + "Field"))
                {
                    var dataField = field.Element(ns + "DataField");
                    string column = dataField == null ? null : dataField.Value;
                    if (column == null || table.Columns.Contains(column)) continue;
                    var typename = field.Elements().FirstOrDefault(element => element.Name.LocalName == "TypeName");
                    Type type = Type.GetType(typename == null ? "System.String" : typename.Value) ?? typeof(string);
                    if (type == typeof(byte[])) type = typeof(string);
                    table.Columns.Add(column, type);
                }
                var row = table.NewRow();
                foreach (DataColumn column in table.Columns)
                    row[column] = column.DataType == typeof(string) ? (object)(column.ColumnName.IndexOf("name", StringComparison.OrdinalIgnoreCase) >= 0 ? "حساب تجريبي" : "123") : column.DataType == typeof(DateTime) ? new DateTime(2026, 12, 6) : column.DataType == typeof(bool) ? (object)false : Convert.ChangeType(1, column.DataType, CultureInfo.InvariantCulture);
                table.Rows.Add(row); report.DataSources.Add(new ReportDataSource((string)dataset.Attribute("Name"), table));
            }
            report.SetParameters(report.GetParameters().Select(parameter => new ReportParameter(parameter.Name, parameter.DataType == ParameterDataType.Integer || parameter.DataType == ParameterDataType.Float ? "1" : parameter.DataType == ParameterDataType.Boolean ? "false" : "تقرير تجريبي")));
            DisplayNumbers.FormatPrintRows(report);
            using (var bitmap = Render(report, name)) Check(bitmap.Width > 0, "Production preview failed");
        }
    }
    [STAThread]
    private static int Main(string[] args)
    {
        try
        {
            Application.EnableVisualStyles(); output = args[1]; Directory.CreateDirectory(output);
            ImageFile("Header.png", Color.Red); ImageFile("WideHeader.png", Color.Blue);
            Inventory(args[0]); ReloadChecks(); ViewerChecks();
            File.Copy(args[2], Path.Combine(directory, "Header.png"), true); File.Copy(args[3], Path.Combine(directory, "WideHeader.png"), true);
            ProductionPreview(args[0], "dataAcess/dataAcess.Reports.rptOneDetails1.rdlc", "account-statement-header");
            ProductionPreview(args[0], "PetroX/Station_System.Report.ReceiveFundRpt.rdlc", "receipt-header");
            ProductionPreview(args[0], "dataAcess/dataAcess.Reports.MultiReceipt.rdlc", "landscape-voucher-header");
            ProductionPreview(args[0], "PetroX/Station_System.Reports.TankQuantitySummary.rdlc", "landscape-tanks-header");
            Console.WriteLine("PASS " + checks + " print header checks; synthetic data only, no user settings or database opened"); return 0;
        }
        catch (Exception exception) { Console.Error.WriteLine(exception); return 1; }
    }
}
