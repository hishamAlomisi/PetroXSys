using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.IO.Compression;
using System.Xml.Linq;
using System.CodeDom.Compiler;
using Microsoft.Reporting.WinForms;
using dataAcess;

internal static class NumberFormattingRegression
{
    private static int checks;
    private sealed class PrintRow
    {
        public string maden { get; set; }
        public string daen { get; set; }
        public string accountNumber { get; set; }
        public string notes { get; set; }
    }

    private static void PrintRowsChecks()
    {
        using (var report = new LocalReport())
        using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(Report())))
        {
            DisplayNumbers.LoadPrintDefinition(report, stream);
            report.SetParameters(new ReportParameter("ReportTitle", "Preserved title"));
            DisplayNumbers.FormatPrintRows(report);
            var presentation = typeof(DisplayNumbers).Assembly.GetType("dataAcess.PrintNumberPresentation");
            object states = presentation.GetField("reports", BindingFlags.NonPublic | BindingFlags.Static).GetValue(null);
            object[] arguments = { report, null };
            Check((bool)states.GetType().GetMethod("TryGetValue").Invoke(states, arguments), "stream definition is registered for print formatting");
            object state = arguments[1];
            var precision = state.GetType().GetField("Places", BindingFlags.NonPublic | BindingFlags.Instance);
            Check((int)precision.GetValue(state) == 3, "stream reports use configured precision");
            if (Environment.GetEnvironmentVariable("PETROX_VERIFY_RENDER_PRINT") == "1")
                Check(RenderText(report).Contains("12.346"), "stream report rendering applies display precision");
            DisplayNumbers.Places = 2;
            DisplayNumbers.FormatPrintRows(report);
            Check((int)precision.GetValue(state) == 2, "stream reports follow changed display settings");
            if (Environment.GetEnvironmentVariable("PETROX_VERIFY_RENDER_PRINT") == "1")
                Check(RenderText(report).Contains("12.35"), "stream report rendering follows changed precision");
            Check(report.GetParameters()["ReportTitle"].Values.Single() == "Preserved title", "stream reformatting preserves parameters");
            DisplayNumbers.Places = 3;
        }
        using (var report = new LocalReport())
        using (var definition = new StringReader(Report()))
        using (var table = new System.Data.DataTable())
        {
            report.LoadReportDefinition(definition);
            report.SetParameters(new ReportParameter("ReportTitle", "653555.000000000000000000"));
            table.Columns.Add("المبلغ"); table.Columns.Add("القراءات"); table.Columns.Add("رقم الحساب");
            table.Rows.Add("653555.000000000000000000", "12.340000000000000000", "001.020000000000000000");
            var source = new ReportDataSource("Numbers", table);
            var row = new PrintRow { maden = "26590.000000000000000000", daen = "211.000000000000000000", accountNumber = "001.020000000000000000", notes = "unchanged description" };
            var objects = new ReportDataSource("Objects", new[] { row });
            report.DataSources.Add(source); report.DataSources.Add(objects);
            DisplayNumbers.FormatPrintRows(report);
            Check(report.GetParameters()["ReportTitle"].Values.Single() == "653555", "numeric print parameters also lose insignificant zeroes");
            var printed = (System.Data.DataTable)source.Value;
            Check((string)printed.Rows[0][0] == "653555" && (string)printed.Rows[0][1] == "12.34", "stream-loaded print sources remove only insignificant zeroes");
            Check((string)printed.Rows[0][2] == "001.020000000000000000", "print sources preserve account codes");
            Check((string)table.Rows[0][0] == "653555.000000000000000000", "print presentation never modifies the original table");
            var amounts = (System.Data.DataTable)objects.Value;
            Check((string)amounts.Rows[0]["maden"] == "26590" && (string)amounts.Rows[0]["daen"] == "211", "account statement object sources have clean debit and credit strings");
            Check(row.maden == "26590.000000000000000000" && (string)amounts.Rows[0]["notes"] == row.notes, "original report objects and notes are preserved");
            table.Rows[0][0] = "1059442.000000000000000000";
            DisplayNumbers.FormatPrintRows(report);
            Check((string)((System.Data.DataTable)source.Value).Rows[0][0] == "1059442", "reprinting reads current original rows");
            table.Rows.Add("211.000000000000000000", "50.000000000000000000", "002");
            table.DefaultView.RowFilter = "[المبلغ] = '211.000000000000000000'";
            DisplayNumbers.FormatPrintRows(report);
            var filtered = (System.Data.DataTable)source.Value;
            Check(filtered.Rows.Count == 1 && (string)filtered.Rows[0][0] == "211" && table.Rows.Count == 2,
                "print presentation preserves the selected records and original rows");
        }
        using (var report = new LocalReport())
        {
            report.ReportEmbeddedResource = "dataAcess.Reports.rptOneDetails1.rdlc";
            string dataSet;
            using (var definition = typeof(DisplayNumbers).Assembly.GetManifestResourceStream(report.ReportEmbeddedResource))
                dataSet = XDocument.Load(definition).Descendants().Single(element => element.Name.LocalName == "DataSet").Attribute("Name").Value;
            var source = new ReportDataSource(dataSet, new[] {
                new PrintRow { maden = "26590.000000000000000000", daen = "211.000000000000000000", accountNumber = "001.020000000000000000", notes = "statement row" }
            });
            report.DataSources.Add(source);
            DisplayNumbers.FormatPrintRows(report);
            Check((string)((System.Data.DataTable)source.Value).Rows[0]["maden"] == "26590", "embedded account statement receives a clean debit string");
            Check(DisplayNumbers.PrintResourceName(report) == "dataAcess.Reports.rptOneDetails1.rdlc", "statement presentation preserves the report resource identity");
            if (Environment.GetEnvironmentVariable("PETROX_VERIFY_RENDER_PRINT") == "1")
            using (var table = new System.Data.DataTable())
            {
                XDocument definition;
                using (var stream = typeof(DisplayNumbers).Assembly.GetManifestResourceStream(DisplayNumbers.PrintResourceName(report))) definition = XDocument.Load(stream);
                foreach (var field in definition.Descendants().Where(element => element.Name.LocalName == "DataField")) table.Columns.Add(field.Value);
                var record = table.NewRow();
                foreach (System.Data.DataColumn column in table.Columns) record[column] = "";
                record["maden"] = "26590.000000000000000000";
                record["daen"] = "99060.17500000003";
                record["processNumber"] = "001.020";
                table.Rows.Add(record);
                source.Value = table;
                report.SetParameters(report.GetParameters().Select(parameter => new ReportParameter(parameter.Name, "")));
                DisplayNumbers.FormatPrintRows(report);
                string rendered = RenderText(report);
                Check(rendered.Contains("26,590") && rendered.Contains("99,060.175") && !rendered.Contains("99060.17500000003"), "production embedded statement renders both screenshot amounts correctly");
                Check(rendered.Contains("001.020") && !rendered.Contains("#Error"), "production statement preserves document numbers without expression errors");
                DisplayNumbers.Places = 2;
                DisplayNumbers.FormatPrintRows(report);
                Check(RenderText(report).Contains("99,060.18"), "production statement rendering follows saved precision changes");
                DisplayNumbers.Places = 3;
            }
        }
    }
    private static void Check(bool condition,string message){if(!condition)throw new Exception(message);checks++;}
    private static string Textbox(string name,string expression,int index,string format)
    {
        return "<Textbox Name=\""+name+"\"><Paragraphs><Paragraph><TextRuns><TextRun><Value>"+System.Security.SecurityElement.Escape(expression)+"</Value><Style>"+(format==null ? "" : "<Format>"+format+"</Format>")+"</Style></TextRun></TextRuns><Style /></Paragraph></Paragraphs><Top>"+(index*.3).ToString(CultureInfo.InvariantCulture)+"in</Top><Left>0in</Left><Height>0.25in</Height><Width>7in</Width><DataElementOutput>Output</DataElementOutput><Style /></Textbox>";
    }
    private static string Report()
    {
        return "<?xml version=\"1.0\"?><Report xmlns=\"http://schemas.microsoft.com/sqlserver/reporting/2008/01/reportdefinition\"><Body><ReportItems>"+
            Textbox("Whole","=CDec(55555.000000000)",0,"N9")+Textbox("Fraction","=CDec(500000055.24)",1,"N9")+
            Textbox("Projected","=\"55555.000000000\"",2,"N9")+Textbox("Rounded","=CDec(12.3456)",3,"N9")+
            Textbox("Identifier","=\"001.020\"",4,null)+Textbox("Day","=DateSerial(2026,12,5)",5,"dd/MM/yyyy")+
            Textbox("Title","=Parameters!ReportTitle.Value",6,null)+Textbox("Screenshot","=CDec(99060.17500000003)",7,"N9")+
            Textbox("ScreenshotText","=\"99060.17500000003\"",8,null)+"</ReportItems><Height>3in</Height><Style /></Body><Width>7in</Width><Page><PageHeight>11in</PageHeight><PageWidth>8.5in</PageWidth><LeftMargin>0.5in</LeftMargin><RightMargin>0.5in</RightMargin><TopMargin>0.5in</TopMargin><BottomMargin>0.5in</BottomMargin><Style /></Page><ReportParameters><ReportParameter Name=\"ReportTitle\"><DataType>String</DataType><Prompt>Title</Prompt></ReportParameter></ReportParameters><Language>en-US</Language></Report>";
    }
    private static string RenderText(LocalReport report)
    {
        using(var stream=new MemoryStream(report.Render("WORDOPENXML")))
        using(var archive=new ZipArchive(stream,ZipArchiveMode.Read))
        using(var content=archive.GetEntry("word/document.xml").Open())
            return string.Join(" ",XDocument.Load(content).Descendants().Where(element=>element.Name.LocalName=="t").Select(element=>element.Value));
    }
    private static void PrintCodeChecks()
    {
        var definition=typeof(DisplayNumbers).Assembly.GetType("dataAcess.PrintNumberPresentation").GetMethod("Definition",BindingFlags.NonPublic|BindingFlags.Static);
        string source=(string)definition.Invoke(null,new object[]{Report(),3});var xml=XDocument.Parse(source);
        string fields = Textbox("NumericNote", "=Fields!notes.Value", 0, null) + Textbox("AccountCode", "=Fields!accountNumber.Value", 1, null);
        var aliases = XDocument.Parse((string)definition.Invoke(null, new object[] { Report().Replace("<ReportItems>", "<ReportItems>" + fields), 3 }));
        var note = aliases.Descendants().Single(element => element.Name.LocalName == "Textbox" && (string)element.Attribute("Name") == "NumericNote");
        Check(note.Descendants().Single(element => element.Name.LocalName == "Value").Value.Contains("Code.PetroXDisplayNumber"), "numeric statement amounts carried in notes fields receive print precision");
        var account = aliases.Descendants().Single(element => element.Name.LocalName == "Textbox" && (string)element.Attribute("Name") == "AccountCode");
        Check(account.Descendants().Single(element => element.Name.LocalName == "Value").Value == "=Fields!accountNumber.Value", "true account identifiers remain unchanged");
        string code=xml.Root.Elements().Single(element=>element.Name.LocalName=="Code").Value;
        using(var provider=new Microsoft.VisualBasic.VBCodeProvider())
        {
            var options=new CompilerParameters(new[]{"System.dll","System.Core.dll"}){GenerateInMemory=true};
            var compilation=provider.CompileAssemblyFromSource(options,"Imports System\nPublic Class NumericPrintCode\n"+code+"\nEnd Class");
            Check(!compilation.Errors.HasErrors,"RDLC formatting function compiles: "+string.Join(";",compilation.Errors.Cast<CompilerError>().Select(error=>error.ToString())));
            object instance=Activator.CreateInstance(compilation.CompiledAssembly.GetType("NumericPrintCode"));
            var method=instance.GetType().GetMethod("PetroXDisplayNumber");
            foreach(var pair in new[]{new object[]{55555.000000000m,"55,555"},new object[]{"55555.000000000","55,555"},new object[]{"0.000000000","0"},new object[]{500000055.24m,"500,000,055.24"},new object[]{12.3456m,"12.346"},new object[]{"001.020","001.020"}})
                Check(object.Equals(method.Invoke(instance,new object[]{pair[0],false}),pair[1]),"compiled print function: "+pair[0]);
            var day=new DateTime(2026,12,5);Check(object.Equals(method.Invoke(instance,new object[]{day,false}),day),"compiled print function preserves native date values");
            foreach (object amount in new object[] { "99060.17500000003", 99060.17500000003m, 99060.17500000003d })
                Check(object.Equals(method.Invoke(instance, new object[] { amount, false }), "99,060.175"), "screenshot amount follows three decimal places: " + amount);
            Check(object.Equals(method.Invoke(instance, new object[] { "statement description", false }), "statement description"), "print wrapping preserves textual notes");
        }
    }
    [MTAThread]
    private static int Main(string[] args)
    {
        string runtime=args[0];AppDomain.CurrentDomain.AssemblyResolve+=(sender,request)=>{string file=Path.Combine(runtime,new AssemblyName(request.Name).Name+".dll");return File.Exists(file) ? Assembly.LoadFrom(file) : null;};
        return Run(args);
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static int Run(string[] args)
    {
        string path=Path.Combine(Path.GetTempPath(),"PetroX-NumberFormatting-"+Guid.NewGuid().ToString("N")+".rdlc");
        try
        {
            foreach(string culture in new[]{"en-US","ar-SA","de-DE"})
            {
                System.Threading.Thread.CurrentThread.CurrentCulture=CultureInfo.GetCultureInfo(culture);
                for(int places=0;places<=9;places++)
                {
                    DisplayNumbers.Places=places;
                    Check(DisplayNumbers.Format(55555.000000000m)=="55,555",culture+": whole amounts must never have a decimal separator");
                    Check(DisplayNumbers.CellText("55555.000000000","مدين")=="55,555",culture+": SQL string amounts must format consistently");
                    Check(DisplayNumbers.CellText("001.020","رقم الحساب")==null,"account identifiers retain leading zeroes");
                    Check(DisplayNumbers.CellText("001.020000000","رقم الحساب")==null,"long account identifiers retain leading zeroes");
                    Check(DisplayNumbers.EditorText("653555.000000000000000000", "القراءات") == "653555", "reading editors omit zero fractions");
                    Check(DisplayNumbers.EditorText("1.234567891234567890000000", "السعر") == "1.23456789123456789", "editors preserve all significant fractional digits");
                    Check(DisplayNumbers.EditorText("001.020000000000000000", "رقم الحساب") == null, "editor codes are never normalized");
                    if(places>=3)Check(DisplayNumbers.CellText("1234.567","المبلغ")=="1,234.567",culture+": SQL decimal points remain decimal separators");
                    Check(DisplayNumbers.Format(12.345678901m)==Math.Round(12.345678901m,places,MidpointRounding.AwayFromZero).ToString("#,##0"+(places==0 ? "" : "."+new string('#',places)),CultureInfo.InvariantCulture),"configured rounding and grouping");
                    if(places>=2)Check(DisplayNumbers.Format(500000055.240000m)=="500,000,055.24","short fractions do not get padded with zeroes");
                }
            }
            System.Threading.Thread.CurrentThread.CurrentCulture=CultureInfo.InvariantCulture;
            File.WriteAllText(path,Report());DisplayNumbers.Places=3;
            Console.WriteLine("PASS "+checks+" display formatting checks; preparing RDLC");
            PrintCodeChecks();
            PrintRowsChecks();
            using(var report=new LocalReport())
            {
                report.ReportPath=path;Console.WriteLine("Setting original report parameters");report.SetParameters(new ReportParameter("ReportTitle","Preserved title"));
                if(Environment.GetEnvironmentVariable("PETROX_VERIFY_BASELINE_PRINT")=="1")
                {Console.WriteLine("Rendering untouched baseline RDLC");Console.WriteLine(RenderText(report));return 0;}
                Console.WriteLine("Preparing numeric print presentation");
                DisplayNumbers.FormatPrintRows(report);DisplayNumbers.FormatPrintRows(report);
                Check(report.GetParameters()["ReportTitle"].Values.Single()=="Preserved title","numeric print preparation preserves parameter values");
                if(Environment.GetEnvironmentVariable("PETROX_VERIFY_RENDER_PRINT")!="1")
                {Console.WriteLine("PASS "+checks+" display, compiled print function and RDLC parameter checks; rendering not requested; no database or user settings accessed");return 0;}
                Console.WriteLine("Rendering the prepared RDLC");
                string xml=RenderText(report);
                Console.WriteLine("Rendered text: " + xml);
                Check(xml.Contains("55,555") && !xml.Contains("55555.000000000"),"printed numeric and SQL text amounts omit zero fractions");
                Check(xml.Contains("500,000,055.24") && xml.Contains("12.346"),"printed fractions follow the configured precision");
                Check(xml.Contains("99,060.175") && !xml.Contains("17500000003"), "screenshot decimals and strings both render without floating point artifacts");
                Check(xml.Contains("001.020") && xml.Contains("05/12/2026") && xml.Contains("Preserved title"),"print preparation preserves codes, dates and report parameters");
                DisplayNumbers.Places=2;DisplayNumbers.FormatPrintRows(report);
                xml=RenderText(report);Check(xml.Contains("12.35") && !xml.Contains("12.346"),"existing reports follow changed decimal settings");
            }
            Console.WriteLine("PASS "+checks+" number and rendered RDLC checks; no database or user settings accessed");return 0;
        }
        catch(Exception error){Console.Error.WriteLine(error);return 1;}
        finally{if(File.Exists(path))File.Delete(path);}
    }
}
