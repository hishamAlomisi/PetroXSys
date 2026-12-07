using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Microsoft.Reporting.WinForms;

namespace dataAcess
{
    internal static class PrintNumberPresentation
    {
        private sealed class State
        {
            internal string Source,Resource,Path,HeaderSignature;
            internal int Places=-1;
            internal readonly Dictionary<ReportDataSource, Tuple<object, object>> Rows = new Dictionary<ReportDataSource, Tuple<object, object>>();
        }
        private static readonly ConditionalWeakTable<LocalReport,State> reports=new ConditionalWeakTable<LocalReport,State>();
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
            state.Rows.Clear();
        }

        internal static void Apply(LocalReport report)
        {
            var state=reports.GetOrCreateValue(report);
            foreach (ReportDataSource dataSource in report.DataSources)
            {
                object original = dataSource.Value;
                if (state.Rows.TryGetValue(dataSource, out var previous) && ReferenceEquals(original, previous.Item2)) original = previous.Item1;
                object prepared = PresentationRows(original);
                if (!ReferenceEquals(prepared, original))
                {
                    dataSource.Value = prepared;
                    state.Rows[dataSource] = Tuple.Create(original, prepared);
                }
            }
            string resource=report.ReportEmbeddedResource,path=report.ReportPath;
            if(!string.IsNullOrEmpty(resource) && resource!=state.Resource || !string.IsNullOrEmpty(path) && path!=state.Path)
            {state.Source=null;state.Resource=resource;state.Path=path;state.Places=-1;}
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
            try
            {
                foreach (var parameter in report.GetParameters().Where(parameter => parameter.Values.Count > 0))
                {
                    string[] values = parameter.Values.Select(value => DisplayNumbers.EditorText(value, parameter.Name) ?? value).ToArray();
                    var prepared = new ReportParameter(parameter.Name, values);
                    parameters.Add(prepared);
                    if (!values.SequenceEqual(parameter.Values)) changedParameters.Add(prepared);
                }
            }
            catch(LocalProcessingException) { }
            var header = PrintHeaderPresentation.Read(AppDomain.CurrentDomain.BaseDirectory);
            if(state.Source==null || state.Places==DisplayNumbers.Places && state.HeaderSignature==header.Signature)
            {
                if(changedParameters.Count>0)report.SetParameters(changedParameters);
                return;
            }
            var data=report.DataSources.Cast<ReportDataSource>().ToArray();
            report.ReportPath = "";
            report.ReportEmbeddedResource = "";
            using(var reader=new StringReader(PrintHeaderPresentation.Definition(Definition(state.Source,DisplayNumbers.Places),header)))report.LoadReportDefinition(reader);
            report.DataSources.Clear();foreach(var source in data)report.DataSources.Add(source);
            if(parameters.Count>0)report.SetParameters(parameters);
            state.Places=DisplayNumbers.Places;
            state.HeaderSignature=header.Signature;
        }

        private static object PresentationRows(object source)
        {
            object originalSource = source;
            if (source is IListSource listSource && !(source is DataTable)) source = listSource.GetList();
            DataTable table;
            if (source is DataTable original) table = original.DefaultView.ToTable();
            else if (source is DataView view) table = view.ToTable();
            else if (source is IEnumerable rows && !(source is string))
            {
                object[] items = rows.Cast<object>().ToArray();
                if (items.Length == 0 || items[0] == null) return originalSource;
                if (items[0] is DataRowView first)
                {
                    table = first.Row.Table.Clone();
                    foreach (DataRowView item in items) table.ImportRow(item.Row);
                }
                else
                {
                    var properties = TypeDescriptor.GetProperties(items[0]).Cast<PropertyDescriptor>().ToArray();
                    if (properties.Length == 0 || properties.Any(property => !SimpleType(property.PropertyType))) return originalSource;
                    table = new DataTable();
                    foreach (var property in properties) table.Columns.Add(property.Name, Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType);
                    foreach (object item in items) table.Rows.Add(properties.Select(property => property.GetValue(item) ?? DBNull.Value).ToArray());
                }
            }
            else return originalSource;
            foreach (DataColumn column in table.Columns)
            {
                if (column.DataType != typeof(string) || column.ReadOnly) continue;
                foreach (DataRow row in table.Rows)
                {
                    if (!(row[column] is string text)) continue;
                    string clean = DisplayNumbers.EditorText(text, column.ColumnName);
                    if (clean != null && clean != text) row[column] = clean;
                }
            }
            return table;
        }

        private static bool SimpleType(Type type)
        {
            type = Nullable.GetUnderlyingType(type) ?? type;
            return type.IsPrimitive || type.IsEnum || type == typeof(string) || type == typeof(decimal) || type == typeof(DateTime) || type == typeof(Guid) || type == typeof(byte[]);
        }
        private static string Definition(string source,int configuredPlaces)
        {
            var xml=XDocument.Parse(source,LoadOptions.PreserveWhitespace);
            XNamespace ns=xml.Root.Name.Namespace;
            foreach(var value in xml.Descendants(ns+"Value").Where(value=>value.Parent.Name==ns+"TextRun" || value.Parent.Name==ns+"Textbox"))
            {
                string expression=value.Value.TrimStart();
                if(!expression.StartsWith("=",StringComparison.Ordinal))continue;
                string[] fields=Regex.Matches(expression,@"Fields!([\p{L}\p{N}_]+)\.Value",RegexOptions.IgnoreCase).Cast<Match>().Select(match=>match.Groups[1].Value).ToArray();
                bool money=fields.Any(DisplayNumbers.IsQuantity);
                if(!money && fields.Length>0 && fields.All(field => DisplayNumbers.IsIdentifier(field) &&
                    !Regex.IsMatch(field, "note|description|ملاحظ|البيان", RegexOptions.IgnoreCase)))continue;
                value.Value="=Code.PetroXDisplayNumber("+expression.Substring(1)+", "+(money ? "True" : "False")+")";
            }
            var code=xml.Root.Element(ns+"Code");
            if(code==null){code=new XElement(ns+"Code");xml.Root.Add(code);}
            int places=Math.Min(9,Math.Max(0,configuredPlaces));
            string mask="#,##0"+(places==0 ? "" : "."+new string('#',places));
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
    Return System.Math.Round(amount, "+places.ToString(CultureInfo.InvariantCulture)+@", System.MidpointRounding.AwayFromZero).ToString("""+mask+@""", System.Globalization.CultureInfo.InvariantCulture)
End Function
";
            return xml.ToString(SaveOptions.DisableFormatting);
        }
    }
}
