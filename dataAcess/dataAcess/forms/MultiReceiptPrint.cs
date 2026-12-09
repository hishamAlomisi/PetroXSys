using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using dataAcess.models;
using dataAcess.Reports;
using Microsoft.Reporting.WinForms;
using Station_System.PL;

namespace dataAcess.forms
{
    internal static class MultiReceiptPrint
    {
        internal static DataTable Rows(MultiReceiptHeader header,IList<MultiReceiptLine> lines,IList<ReceiptCurrency> currencies,IList<DailySalesPaymentAccount> accounts)
            => CreateRows(header,lines,currencies,accounts,MultiReceiptStore.DocumentType);

        private static DataTable CreateRows(MultiReceiptHeader header,IList<MultiReceiptLine> lines,
            IList<ReceiptCurrency> currencies,IList<DailySalesPaymentAccount> accounts,string documentType)
        {
            var table=new DataTable("MultiReceipt");
            foreach(string name in new[]{"Amount","Currency","Rate","AccountAmount","AccountCurrency","AccountRate","Account","Notes","Entered","number","date","accountname","type"})table.Columns.Add(name);
            foreach(var line in lines)
                table.Rows.Add(DisplayNumbers.Format(line.Amount.Value),currencies.FirstOrDefault(value=>value.ID==line.CurrencyID)?.Name??line.CurrencyID.ToString(),
                    DisplayNumbers.Format(line.Rate.Value),DisplayNumbers.Format(line.AccountAmount.Value),currencies.FirstOrDefault(value=>value.ID==line.AccountCurrencyID)?.Name??line.AccountCurrencyID.ToString(),
                    DisplayNumbers.Format(line.AccountRate.Value),accounts.FirstOrDefault(value=>value.Id==line.AccountID)?.Name??line.AccountID.ToString(),line.Notes,
                    line.EnterTime?.ToString("dd/MM/yyyy HH:mm:ss",CultureInfo.InvariantCulture),header.Number.ToString(CultureInfo.InvariantCulture),
                    header.Date.ToString("dd/MM/yyyy",CultureInfo.InvariantCulture),header.FundName,documentType);
            return table;
        }
        internal static void Show(MultiReceiptHeader header,IList<MultiReceiptLine> lines,IList<ReceiptCurrency> currencies,
            IList<DailySalesPaymentAccount> accounts,MultiVoucherStore store)
        {
            if(lines.Count==0)throw new InvalidOperationException("لا توجد صفوف محفوظة للطباعة.");
            string info="رقم السند: "+header.Number+"     التاريخ: "+header.Date.ToString("dd/MM/yyyy",CultureInfo.InvariantCulture)+
                "     الصندوق: "+header.FundName+"     "+(header.Posted?"مرحل":"غير مرحل");
            var report=new frmShowReport(store.DocumentType,new[]{new ReportParameter("receiptInfo",info),new ReportParameter("receiptNotes",header.Notes??"")});
            report.Text=store.DocumentType;
            report.reportViewer1.LocalReport.ReportEmbeddedResource="dataAcess.Reports.MultiReceipt.rdlc";
            report.reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSet1",CreateRows(header,lines,currencies,accounts,store.DocumentType)));
            report.reportViewer1.Print+=delegate {store.Printed(header.EntryID);};
            report.Show();
        }
    }
}
