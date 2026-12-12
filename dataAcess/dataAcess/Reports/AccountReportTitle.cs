using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.Reporting.WinForms;

namespace dataAcess.Reports
{
    public sealed class AccountReportTitle
    {
        private readonly List<(string Label, string Text, string AccountId)> parts =
            new List<(string, string, string)>();

        public AccountReportTitle(string period = "") => Append(period);

        public void Append(string text) => parts.Add(("", text, null));

        public void AppendAccount(string label, object accountId, string name) =>
            parts.Add((label, name, Convert.ToString(accountId, CultureInfo.InvariantCulture)));

        private string Format(string reportName)
        {
            var text = new StringBuilder(reportName).Append(' ');
            foreach (var part in parts)
            {
                string value = Presentation.AccountDirectoryUpdates.CurrentName(part.AccountId, part.Text);
                if (part.AccountId != null && string.IsNullOrEmpty(value)) continue;
                text.Append(part.Label).Append(value);
            }
            return text.ToString();
        }

        public frmShowReport CreatePreview(string reportName, ReportParameter[] parameters)
        {
            string CurrentTitle() => Format(reportName);
            var preview = new frmShowReport(CurrentTitle(), parameters);
            PrintNumberPresentation.SetAccountTitle(preview.reportViewer1.LocalReport, CurrentTitle);
            return preview;
        }
    }
}
