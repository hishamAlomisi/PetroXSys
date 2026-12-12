using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using dataAcess.forms;
using Microsoft.Reporting.WinForms;

namespace dataAcess
{
    internal static class PrintNumberPresentation
    {
        private sealed class State
        {
            internal string Source,Resource,Path,HeaderSignature,HeadingSignature;
            internal int Places=-1;
            internal string AccountColumn;
            internal bool StatementRows;
            internal Func<string> AccountTitle;
            internal Size Paper;
            internal Margins Margins;
            internal readonly Dictionary<string, Func<string>> AccountTexts = new Dictionary<string, Func<string>>(StringComparer.OrdinalIgnoreCase);
            internal readonly Dictionary<ReportDataSource, Tuple<object, object>> Rows = new Dictionary<ReportDataSource, Tuple<object, object>>();

            internal Dictionary<string, string> CurrentAccountTexts() =>
                AccountTexts.ToDictionary(field => field.Key, field => field.Value(), StringComparer.OrdinalIgnoreCase);
        }
        private static readonly ConditionalWeakTable<LocalReport,State> reports=new ConditionalWeakTable<LocalReport,State>();
        internal static void SetAccountColumn(LocalReport report, string column) => reports.GetOrCreateValue(report).AccountColumn = column;
        internal static void SetAccountTitle(LocalReport report, Func<string> currentTitle) =>
            reports.GetOrCreateValue(report).AccountTitle = currentTitle;
        internal static void SetAccountText(LocalReport report, string column, Func<string> currentText) =>
            reports.GetOrCreateValue(report).AccountTexts[column] = currentText;
        internal static string ResourceName(LocalReport report)=>!string.IsNullOrEmpty(report.ReportEmbeddedResource) ? report.ReportEmbeddedResource : reports.TryGetValue(report,out var state) ? state.Resource ?? "" : "";

        internal static void LoadDefinition(LocalReport report, Stream definition)
        {
            string source;
            using (var reader = new StreamReader(definition, System.Text.Encoding.UTF8, true, 1024, true)) source = reader.ReadToEnd();
            using (var reader = new StringReader(source)) report.LoadReportDefinition(reader);
            var state = reports.GetOrCreateValue(report);
            state.Source = source;
            state.Resource = report.ReportEmbeddedResource;
            state.Path = report.ReportPath;
            state.Places = -1;
            state.HeaderSignature = null;
            state.Paper = Size.Empty;
            state.Margins = null;
            state.Rows.Clear();
        }

        internal static void Apply(LocalReport report, Func<PageSettings> getPageSettings = null,
            IEnumerable<ReportParameter> initial = null, bool refreshRows = true)
        {
            var state=reports.GetOrCreateValue(report);
            var accountTexts = state.CurrentAccountTexts();
            bool statementRows = false;
            foreach (ReportDataSource dataSource in report.DataSources)
            {
                object original = dataSource.Value;
                if (original is StatementPrintTable snapshot)
                {
                    snapshot.RefreshPrecision();
                    statementRows = true;
                    continue;
                }
                if (state.Rows.TryGetValue(dataSource, out var previous) && ReferenceEquals(original, previous.Item2))
                {
                    if (!refreshRows) continue;
                    original = previous.Item1;
                }
                object prepared = PresentationRows(original, accountTexts);
                if (!ReferenceEquals(prepared, original))
                {
                    dataSource.Value = prepared;
                    state.Rows[dataSource] = Tuple.Create(original, prepared);
                }
            }
            string resource=report.ReportEmbeddedResource,path=report.ReportPath;
            if(!string.IsNullOrEmpty(resource) && resource!=state.Resource || !string.IsNullOrEmpty(path) && path!=state.Path)
            {
                state.Source = null;
                state.Resource = resource;
                state.Path = path;
                state.Places = -1;
                state.Paper = Size.Empty;
                state.Margins = null;
            }
            if(state.Source==null)
            {
                if(!string.IsNullOrEmpty(resource))
                    foreach(var assembly in AppDomain.CurrentDomain.GetAssemblies().Where(assembly=>!assembly.IsDynamic))
                    {
                        using(var stream=assembly.GetManifestResourceStream(resource))
                            if(stream!=null){using(var reader=new StreamReader(stream))state.Source=reader.ReadToEnd();break;}
                    }
                else if(!string.IsNullOrEmpty(path) && File.Exists(path))state.Source=File.ReadAllText(path);
            }
            var parameters=new List<ReportParameter>();
            var changedParameters = new List<ReportParameter>();
            IEnumerable<ReportParameter> current = initial;
            if (current == null)
            {
                try
                {
                    current = report.GetParameters().Where(p => p.Values.Count > 0)
                        .Select(p => new ReportParameter(p.Name, p.Values.ToArray())).ToArray();
                }
                catch (LocalProcessingException) { current = Array.Empty<ReportParameter>(); }
            }
            foreach (var parameter in current)
            {
                var supplied = parameter.Values.Cast<string>();
                string[] values = supplied.Select(value => PrintText(value, parameter.Name)).ToArray();
                var prepared = new ReportParameter(parameter.Name, values);
                parameters.Add(prepared);
                if (initial != null || !values.SequenceEqual(supplied)) changedParameters.Add(prepared);
            }
            var heading = parameters.Where(p => p.Name == "reportTitle" || p.Name == "printAccountName" ||
                p.Name == "printAccountNumber" || p.Name == "printCurrency").ToDictionary(p => p.Name, p => p.Values.Cast<string>().FirstOrDefault() ?? "");
            string headingSignature = string.Join("\0", heading.OrderBy(pair => pair.Key, StringComparer.Ordinal)
                .Select(pair => pair.Key + "=" + pair.Value));
            var header = PrintHeaderPresentation.Read(AppDomain.CurrentDomain.BaseDirectory);
            bool statement = state.Source != null && PrintReportStyle.IsStatement(state.Source,
                string.IsNullOrEmpty(state.Resource) ? state.Path : state.Resource);
            void ReadPageSettings()
            {
                Size paper = Size.Empty;
                Margins margins = null;
                try
                {
                    var page = getPageSettings();
                    paper = page.Bounds.Size;
                    margins = page.Margins;
                }
                catch (InvalidPrinterException) { } // Use the template's paper and margins without an installed printer.
                if (paper != state.Paper || !Equals(margins, state.Margins))
                {
                    state.Paper = paper;
                    state.Margins = (Margins)margins?.Clone();
                    state.Places = -1;
                }
            }
            // A freshly opened preview uses the template's own paper. Asking ReportViewer
            // for its defaults before loading the styled definition compiles the original as well.
            if (statement && getPageSettings != null && initial == null) ReadPageSettings();
            if(state.Source==null || state.Places==DisplayNumbers.Places && state.HeaderSignature==header.Signature &&
                state.HeadingSignature==headingSignature && state.StatementRows==statementRows)
            {
                if(changedParameters.Count>0)report.SetParameters(changedParameters);
                return;
            }
            var data=report.DataSources.Cast<ReportDataSource>().ToArray();
            report.ReportPath = "";
            report.ReportEmbeddedResource = "";
            var xml = XDocument.Parse(state.Source);
            if (statement)
            {
                var fit = PrintReportStyle.FitStatementPage(xml, state.Paper, state.Margins);
                // A new statement viewer uses these RDLC dimensions until its user selects
                // another page setup. GetPageSettings deep-clones the printer driver settings.
                if (statementRows && initial != null) { state.Paper = fit.Paper; state.Margins = fit.Margins; }
            }
            PrintHeaderPresentation.ApplyLetterhead(xml, header);
            PrintReportStyle.Apply(xml, statementRows);
            if (statement) PrintReportStyle.FitStatementHeader(xml, heading);
            FormatExpressions(xml, DisplayNumbers.Places, statementRows);
            using (var reader = new StringReader(xml.ToString(SaveOptions.DisableFormatting))) report.LoadReportDefinition(reader);
            report.DataSources.Clear();foreach(var source in data)report.DataSources.Add(source);
            if(parameters.Count>0)report.SetParameters(parameters);
            if (statement && !statementRows && getPageSettings != null && initial != null) ReadPageSettings();
            state.Places=DisplayNumbers.Places;
            state.StatementRows=statementRows;
            state.HeaderSignature=header.Signature;
            state.HeadingSignature=headingSignature;
        }

        internal static bool RefreshAccountNames(LocalReport report, Dictionary<string, string> names)
        {
            if (!reports.TryGetValue(report, out var state)) return false;
            string location = string.IsNullOrEmpty(state.Resource) ? state.Path : state.Resource;
            string template = Path.GetFileNameWithoutExtension(location ?? "").Split('.').Last();
            var currentTexts = state.CurrentAccountTexts();
            bool changed = false;
            foreach (ReportDataSource source in report.DataSources)
            {
                if (source.Value is StatementPrintTable statement)
                {
                    changed |= statement.RefreshAccountNames(names);
                    continue;
                }
                if (!(source.Value is DataTable shown)) continue;
                var accounts = NamedAccounts(shown);
                bool TryUpdate(DataRow row, string field, out string current)
                {
                    current = null;
                    return row[field] is string previous && previous.Length != 0 &&
                        (currentTexts.TryGetValue(field, out current) || TryAccountName(row, field, accounts, out current) ||
                            names.TryGetValue(previous, out current)) && current != null && current != previous;
                }
                var fields = shown.Columns.Cast<DataColumn>().Where(column => column.DataType == typeof(string) && !column.ReadOnly)
                    .Select(column => column.ColumnName).Where(field => currentTexts.ContainsKey(field) ||
                        accounts != null && field.Equals("accountName", StringComparison.OrdinalIgnoreCase) ||
                        names.Count != 0 && (field == state.AccountColumn || IsPrintedAccount(template, field))).ToArray();
                if (!fields.Any(field => shown.AsEnumerable().Any(row => TryUpdate(row, field, out _)))) continue;
                // Keep the precision of the original source for subsequent prints. Each preview owns
                // its revised copy, even when the caller supplied a list shared with another screen.
                var rows = CopyRows(state.Rows.TryGetValue(source, out var pair) && ReferenceEquals(shown, pair.Item2)
                    ? pair.Item1 : shown);
                if (rows == null) continue;
                foreach (var row in rows.AsEnumerable().ToArray())
                {
                    foreach (string field in fields)
                    {
                        if (!TryUpdate(row, field, out var current)) continue;
                        if (template == "AllAccountsRpt" && field == "currency" && current.Length == 0)
                        {
                            rows.Rows.Remove(row);
                            break;
                        }
                        row[field] = current;
                    }
                }
                state.Rows.Remove(source);
                source.Value = rows;
                changed = true;
            }
            if (state.AccountTitle != null)
            {
                string current = state.AccountTitle();
                if (report.GetParameters()["reportTitle"].Values.Cast<string>().FirstOrDefault() != current)
                {
                    report.SetParameters(new ReportParameter("reportTitle", current));
                    report.DisplayName = PrintFileName.GetDisplayName(current, report);
                    changed = true;
                }
            }
            if (template.StartsWith("rptOne", StringComparison.Ordinal) || template == "AmanatIncome")
            {
                var parameters = report.GetParameters();
                string field = template == "AmanatIncome" ? "Value1" : "printAccountName";
                string previous = parameters[field]?.Values.Cast<string>().FirstOrDefault();
                if (previous != null)
                {
                    var statement = report.DataSources.Cast<ReportDataSource>().Select(source => source.Value).OfType<StatementPrintTable>().FirstOrDefault();
                    string current = previous;
                    if (statement != null) current = statement.CurrentHeading(previous, names);
                    else if (names.TryGetValue(previous, out var renamed)) current = renamed;
                    if (current != previous)
                    {
                        report.SetParameters(new ReportParameter(field, current));
                        changed = true;
                    }
                }
            }
            return changed;
        }

        private static Dictionary<string, string> NamedAccounts(DataTable rows)
        {
            var directory = classes.initialClass.dtGeneralAccounts;
            if (!rows.Columns.Contains("accountName") || !rows.Columns.Contains("accountID") ||
                !directory.Columns.Contains("id") || !directory.Columns.Contains("accountName")) return null;
            return directory.AsEnumerable().ToDictionary(
                row => Convert.ToString(row["id"], CultureInfo.InvariantCulture), row => Convert.ToString(row["accountName"]));
        }

        private static bool TryAccountName(DataRow row, string field, Dictionary<string, string> accounts, out string current)
        {
            current = null;
            if (accounts == null || !field.Equals("accountName", StringComparison.OrdinalIgnoreCase)) return false;
            string id = Convert.ToString(row["accountID"], CultureInfo.InvariantCulture);
            if (id.Length == 0 || id == "0") return false;
            current = accounts.TryGetValue(id, out var name) ? name : "";
            return true;
        }

        private static bool IsPrintedAccount(string template, string field)
        {
            // These legacy RDLCs reuse positional properties for different business fields.
            switch (template)
            {
                case "AllAccountsRpt": return field == "currency" || field == "amount";
                case "BuysBillRpt": case "BuysBillRptWithDesc": return field == "accountname";
                case "rpt_buyBill": case "rpt_imports": return field == "param9" || field == "param13" || field == "param14";
                case "rpt_returnSalse": case "rpt_saleBill": return field == "param13" || field == "param14";
                case "ajoorRpt1": case "BillsDetails_rpt": return field == "param2";
                case "ajoorRpt2": return field == "param2" || field == "param7" || field == "param8";
                case "specialBuyRpt": return field == "param0" || field == "param13" || field == "param19" || field == "param20";
                case "buyDetailsRpt": return field == "param1";
                case "storeRpt1": return field == "param0";
                case "storeRpt3": return field == "param2";
                case "DialyDetailsRpt": case "DocumentsAmountRpt": return field == "param4";
                case "MonthAmounts": return field == "param8";
                case "rptTrialBalance": return field == "param7";
                case "Bills_rptBuies": case "Bills_rptSalse": return field == "param3" || field == "param10";
                case "Bills_rptFirstAmount": return field == "param10";
                default: return field.Equals("Account", StringComparison.OrdinalIgnoreCase) || Presentation.AccountDirectoryUpdates.IsAccountCaption(field);
            }
        }

        private static DataTable CopyRows(object source)
        {
            if (source is IListSource listSource && !(source is DataTable)) source = listSource.GetList();
            DataTable table;
            if (source is DataTable original) table = original.DefaultView.ToTable();
            else if (source is DataView view) table = view.ToTable();
            else if (source is IEnumerable rows && !(source is string))
            {
                object[] items = rows.Cast<object>().ToArray();
                if (items.Length == 0 || items[0] == null) return null;
                if (items[0] is DataRowView first)
                {
                    table = first.Row.Table.Clone();
                    foreach (DataRowView item in items) table.ImportRow(item.Row);
                }
                else
                {
                    var properties = TypeDescriptor.GetProperties(items[0], new Attribute[] { BrowsableAttribute.Yes }).Cast<PropertyDescriptor>().ToArray();
                    if (properties.Length == 0 || properties.Any(property => !SimpleType(property.PropertyType))) return null;
                    table = new DataTable();
                    foreach (var property in properties) table.Columns.Add(property.Name, Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType);
                    foreach (object item in items) table.Rows.Add(properties.Select(property => property.GetValue(item) ?? DBNull.Value).ToArray());
                }
            }
            else return null;
            return table;
        }

        private static object PresentationRows(object source, Dictionary<string, string> accountTexts)
        {
            var table = CopyRows(source);
            if (table == null) return source;
            var accounts = NamedAccounts(table);
            foreach (DataColumn column in table.Columns)
            {
                if (column.DataType != typeof(string) || column.ReadOnly) continue;
                foreach (DataRow row in table.Rows)
                {
                    if (!(row[column] is string text)) continue;
                    string field = column.ColumnName;
                    string clean = text.Length != 0 && (accountTexts.TryGetValue(field, out var current) ||
                        TryAccountName(row, field, accounts, out current)) ? current ?? text : PrintText(text, field);
                    if (clean != text) row[column] = clean;
                }
            }
            return table;
        }

        private static string PrintText(string text, string caption)
        {
            string exact = DisplayNumbers.EditorText(text, caption);
            if (exact == null) return text;
            // Report expressions can sum these strings. Keep extra significant digits until
            // the expression is rendered, and preserve the display scale of exact fractions.
            if (decimal.TryParse(exact, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amount) &&
                amount == DisplayNumbers.RoundForDisplay(amount))
                return DisplayNumbers.Format(amount, exact.Contains(","));
            return exact;
        }

        private static bool SimpleType(Type type)
        {
            type = Nullable.GetUnderlyingType(type) ?? type;
            return type.IsPrimitive || type.IsEnum || type == typeof(string) || type == typeof(decimal) || type == typeof(DateTime) || type == typeof(Guid) || type == typeof(byte[]);
        }
        private static string Definition(string source,int configuredPlaces)
        {
            var xml=XDocument.Parse(source,LoadOptions.PreserveWhitespace);
            PrintReportStyle.Apply(xml);
            FormatExpressions(xml, configuredPlaces);
            return xml.ToString(SaveOptions.DisableFormatting);
        }

        private static void FormatExpressions(XDocument xml, int configuredPlaces, bool statementRows = false)
        {
            XNamespace ns=xml.Root.Name.Namespace;
            foreach(var value in xml.Descendants(ns+"Value").Where(value=>value.Parent.Name==ns+"TextRun" || value.Parent.Name==ns+"Textbox"))
            {
                string expression=value.Value.TrimStart();
                if(!expression.StartsWith("=",StringComparison.Ordinal))continue;
                if (statementRows && Regex.IsMatch(expression, @"^=Fields!\w+\.Value$")) continue;
                string[] fields=Regex.Matches(expression,@"Fields!([\p{L}\p{N}_]+)\.Value",RegexOptions.IgnoreCase).Cast<Match>().Select(match=>match.Groups[1].Value).ToArray();
                bool money=fields.Any(DisplayNumbers.IsQuantity);
                if(!money && fields.Length>0 && fields.All(field => DisplayNumbers.IsIdentifier(field) &&
                    !Regex.IsMatch(field, "note|description|ملاحظ|البيان", RegexOptions.IgnoreCase)))continue;
                value.Value="=Code.PetroXDisplayNumber("+expression.Substring(1)+", "+(money ? "True" : "False")+")";
            }
            var code=xml.Root.Element(ns+"Code");
            if(code==null){code=new XElement(ns+"Code");xml.Root.Add(code);}
            int places=Math.Min(9,Math.Max(0,configuredPlaces));
            string mask="#,##0"+(places==0 ? "" : "."+new string('0',places));
            code.Value+=@"
Public Function PetroXDisplayNumber(ByVal value As Object, ByVal money As Boolean) As Object
    If value Is Nothing OrElse System.Convert.IsDBNull(value) Then Return value
    Dim amount As Decimal
    If TypeOf value Is Decimal OrElse TypeOf value Is Double OrElse TypeOf value Is Single Then
        Try
            amount = System.Convert.ToDecimal(value, System.Globalization.CultureInfo.InvariantCulture)
        Catch
            Return value
        End Try
    ElseIf TypeOf value Is String Then
        Dim text As String = CStr(value)
        If Not money AndAlso Not System.Text.RegularExpressions.Regex.IsMatch(text, ""^[+-]?(?:0|[1-9]\d*)\.\d{6,}$"") Then Return value
        If Not Decimal.TryParse(text, System.Globalization.NumberStyles.Number Or System.Globalization.NumberStyles.AllowExponent, System.Globalization.CultureInfo.InvariantCulture, amount) Then Return value
    ElseIf money AndAlso (TypeOf value Is Integer OrElse TypeOf value Is Long OrElse TypeOf value Is Short OrElse TypeOf value Is Byte) Then
        amount = System.Convert.ToDecimal(value, System.Globalization.CultureInfo.InvariantCulture)
    Else
        Return value
    End If
    amount = System.Math.Round(amount, "+places.ToString(CultureInfo.InvariantCulture)+@", System.MidpointRounding.AwayFromZero)
    If amount = System.Decimal.Truncate(amount) Then Return amount.ToString(""#,##0"", System.Globalization.CultureInfo.InvariantCulture)
    Return amount.ToString("""+mask+@""", System.Globalization.CultureInfo.InvariantCulture)
End Function
";
        }
    }
}
