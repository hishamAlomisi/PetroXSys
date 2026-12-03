using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.Reporting.WinForms;
using System.Windows.Forms;

namespace dataAcess
{
    public static class PrintFileName
    {
        public static string GetDisplayName(string preferredName, LocalReport report)
        {
            string documentName = TryBuildDocumentName(preferredName, report);
            string name = documentName;
            if (String.IsNullOrWhiteSpace(name)) name = preferredName;
            if (String.IsNullOrWhiteSpace(name)) name = TryGetReportTitle(report);
            if (String.IsNullOrWhiteSpace(name) && report != null)
                name = Path.GetFileNameWithoutExtension(report.ReportEmbeddedResource ?? String.Empty);
            return Sanitize(name);
        }

        public static string Sanitize(string name)
        {
            if (String.IsNullOrWhiteSpace(name)) return "تقرير";
            name = name.Trim().Replace('/', '_').Replace((char)92, '_');
            name = Regex.Replace(name, "[<>:\"|?*]", " ");
            name = Regex.Replace(name, @"\s+", " ").Trim();
            name = Regex.Replace(name, @"_+", "_");
            name = Regex.Replace(name, @"\s*_\s*", "_");
            name = name.TrimEnd('.');
            if (name.Length > 160) name = name.Substring(0, 160).TrimEnd(' ', '_', '.');
            return String.IsNullOrWhiteSpace(name) ? "تقرير" : name;
        }

        private static string TryBuildDocumentName(string preferredName, LocalReport report)
        {
            if (report == null) return null;
            foreach (ReportDataSource source in report.DataSources)
            {
                foreach (object item in GetItems(source.Value))
                {
                    string dataType = ReadValue(item, "type");
                    string title = IsDocumentName(dataType) ? dataType : preferredName;
                    if (!IsDocumentName(title)) continue;

                    string number = ReadValue(item, "number");
                    if (String.IsNullOrWhiteSpace(number)) continue;

                    var parts = new List<string> { title.Trim() };
                    string accountName = ReadValue(item, "accountname");
                    if (!String.IsNullOrWhiteSpace(accountName)) parts.Add(accountName.Trim());
                    string date = FormatDate(ReadValue(item, "date"));
                    if (!String.IsNullOrWhiteSpace(date)) parts.Add("بتاريخ " + date);
                    parts.Add("رقم " + number.Trim());
                    return String.Join(" ", parts);
                }
            }
            return null;
        }

        private static string TryGetReportTitle(LocalReport report)
        {
            if (report == null) return null;
            foreach (ReportDataSource source in report.DataSources)
            {
                foreach (object item in GetItems(source.Value))
                {
                    string title = ReadValue(item, "type");
                    if (!String.IsNullOrWhiteSpace(title) &&
                        (title.TrimStart().StartsWith("كشف", StringComparison.Ordinal) ||
                         title.TrimStart().StartsWith("تقرير", StringComparison.Ordinal)))
                        return title;
                }
            }
            return null;
        }

        private static bool IsDocumentName(string value)
        {
            return !String.IsNullOrWhiteSpace(value) &&
                (value.IndexOf("سند", StringComparison.OrdinalIgnoreCase) >= 0 ||
                 value.IndexOf("فاتورة", StringComparison.OrdinalIgnoreCase) >= 0 ||
                 value.IndexOf("invoice", StringComparison.OrdinalIgnoreCase) >= 0 ||
                 value.IndexOf("voucher", StringComparison.OrdinalIgnoreCase) >= 0);
        }

        private static IEnumerable<object> GetItems(object value)
        {
            if (value == null) yield break;
            BindingSource bindingSource = value as BindingSource;
            if (bindingSource != null) value = bindingSource.List;
            DataTable table = value as DataTable;
            if (table != null) value = table.DefaultView;
            IEnumerable items = value as IEnumerable;
            if (items == null || value is string) yield break;
            foreach (object item in items)
                if (item != null) yield return item;
        }

        private static string ReadValue(object item, string name)
        {
            DataRowView rowView = item as DataRowView;
            if (rowView != null && rowView.DataView.Table.Columns.Contains(name))
                return Convert.ToString(rowView[name], CultureInfo.CurrentCulture);
            DataRow row = item as DataRow;
            if (row != null && row.Table.Columns.Contains(name))
                return Convert.ToString(row[name], CultureInfo.CurrentCulture);
            PropertyInfo property = item.GetType().GetProperty(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.IgnoreCase);
            return property == null ? null : Convert.ToString(property.GetValue(item, null), CultureInfo.CurrentCulture);
        }

        private static string FormatDate(string value)
        {
            DateTime date;
            if (DateTime.TryParseExact(value, new[] { "d/M/yyyy", "dd/MM/yyyy", "yyyy/M/d", "yyyy-MM-dd", "d/M/yyyy H:mm:ss", "dd/MM/yyyy HH:mm:ss" },
                    CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out date) ||
                DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out date) ||
                DateTime.TryParse(value, CultureInfo.CurrentCulture, DateTimeStyles.None, out date))
                return date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            return value;
        }
    }
}
