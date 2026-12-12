using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.IO;
using System.Text;
using Microsoft.Reporting.WinForms;
using Station_System.Properties;
using dataAcess.Properties;

namespace Station_System.Report
{
	internal class Cls_print
	{
		public List<ReportParameter> purl = new List<ReportParameter>();

		private static List<Stream> m_streams;

		private static int m_currentPageIndex;

        private static PageSettings renderedPageSettings;

		public static List<ReportParameter> purl2 = new List<ReportParameter>();

		public void addDefultParams()
		{
			purl.Add(new ReportParameter("theName_param", dataAcess.Properties.Settings.Default.arabicName));
			purl.Add(new ReportParameter("theAddress_param", dataAcess.Properties.Settings.Default.arabicAddress));
			purl.Add(new ReportParameter("thetell_param", dataAcess.Properties.Settings.Default.tell));
		}

		public static void PrintWithoutShow2(string RptPath, ReportDataSource rs)
		{
			LocalReport localReport = new LocalReport();
			localReport.DataSources.Clear();
			localReport.ReportEmbeddedResource = RptPath;
			localReport.DataSources.Add(rs);
			purl2.Add(new ReportParameter("image_param", dataAcess.Properties.Settings.Default.reportImage));
			localReport.EnableExternalImages = true;
			localReport.SetParameters(purl2.ToArray());
			PrintToPrinter(localReport);
		}

		public static void prints(ReportDataSource rss, string rptpath)
		{
			if (!Station_System.Properties.Settings.Default.showDoc)
			{
				PrintWithoutShow2(rptpath, rss);
				return;
			}
			frm_ShowReport frm_ShowReport2 = new frm_ShowReport();
			frm_ShowReport2.reportViewer1.LocalReport.DataSources.Clear();
			frm_ShowReport2.reportViewer1.LocalReport.DataSources.Add(rss);
			frm_ShowReport2.reportViewer1.LocalReport.ReportEmbeddedResource = rptpath;
			frm_ShowReport2.ShowDialog();
		}

		internal static void PrintNotices(dataAcess.Reports.VoucherNotice[] notices)
		{
			if (Station_System.Properties.Settings.Default.showDoc)
			{
				using var preview = dataAcess.Reports.VoucherNoticePrint.Preview(notices);
				preview.ShowDialog();
			}
			else
			{
				using var report = new LocalReport();
				dataAcess.Reports.VoucherNoticePrint.Bind(report, notices);
				PrintToPrinter(report);
			}
		}

		public static Stream CreateStream(string name, string fileNameExtension, Encoding encoding, string mimeType, bool willSeek)
		{
			Stream stream = new MemoryStream();
			m_streams.Add(stream);
			return stream;
		}

		public static void DisposePrint()
		{
			if (m_streams == null)
			{
				return;
			}
			foreach (Stream stream in m_streams)
			{
				stream.Close();
			}
			m_streams = null;
		}

		public static void Export(LocalReport report, bool print = true)
		{
            string resourceName=dataAcess.DisplayNumbers.PrintResourceName(report);
            var page = report.GetDefaultPageSettings();
            renderedPageSettings = new PageSettings { PaperSize = page.PaperSize, Margins = page.Margins, Landscape = page.IsLandscape };
            string deviceInfo = "<DeviceInfo><OutputFormat>EMF</OutputFormat></DeviceInfo>";
            if ((Station_System.Properties.Settings.Default.Billreports.Contains("Small_Bills") && resourceName.Contains("Small_Bills")) || resourceName.Contains("Small"))
			{
                renderedPageSettings = null;
				deviceInfo = ((!Station_System.Properties.Settings.Default.chk_billSize) ? "<DeviceInfo>\r\n            <OutputFormat>EMF</OutputFormat>\r\n            <PageWidth>{pageSettings.PaperSize.Width * 100}in</PageWidth>\r\n            <PageHeight>{pageSettings.PaperSize.Height * 100}in</PageHeight>\r\n            <MarginTop>0in</MarginTop>\r\n            <MarginLeft>0in</MarginLeft>\r\n            <MarginRight>0in</MarginRight>\r\n            <MarginBottom>0in</MarginBottom>\r\n        </DeviceInfo>" : ("<DeviceInfo>\r\n                        <OutputFormat>EMF</OutputFormat>\r\n                        <PageWidth>" + Station_System.Properties.Settings.Default.smallBillWidth + "cm</PageWidth>\r\n                        <PageHeight>" + Station_System.Properties.Settings.Default.smallBillHeight + "cm</PageHeight>\r\n                        <MarginTop>0cm</MarginTop>\r\n                        <MarginLeft>0.2cm</MarginLeft>\r\n                        <MarginRight>0.2cm</MarginRight>\r\n                        <MarginBottom>0cm</MarginBottom>\r\n                    </DeviceInfo>"));
			}
			m_streams = new List<Stream>();
            dataAcess.DisplayNumbers.FormatPrintRows(report);
			report.Render("Image", deviceInfo, CreateStream, out var _);
			foreach (Stream stream in m_streams)
			{
				stream.Position = 0L;
			}
			if (print)
			{
				Print();
			}
		}

		public static void Print()
		{
			if (m_streams == null || m_streams.Count == 0)
			{
				throw new Exception("Error: no stream to print.");
			}
			PrintDocument printDocument = new PrintDocument();
            if (renderedPageSettings != null) printDocument.DefaultPageSettings = renderedPageSettings;
			if (!printDocument.PrinterSettings.IsValid)
			{
				throw new Exception("Error: cannot find the default printer.");
			}
			printDocument.PrintPage += PrintPage;
			m_currentPageIndex = 0;
			printDocument.Print();
		}

		public static void PrintPage(object sender, PrintPageEventArgs ev)
		{
			Metafile image = new Metafile(m_streams[m_currentPageIndex]);
			int x = ev.PageBounds.Left - (int)ev.PageSettings.HardMarginX;
			int y = ev.PageBounds.Top - (int)ev.PageSettings.HardMarginY;
			int width = ev.PageBounds.Width;
			Rectangle rect = new Rectangle(x, y, width, ev.PageBounds.Height);
			ev.Graphics.FillRectangle(Brushes.White, rect);
			ev.Graphics.DrawImage(image, rect);
			m_currentPageIndex++;
			ev.HasMorePages = m_currentPageIndex < m_streams.Count;
		}

		public static void PrintToPrinter(LocalReport report)
		{
            dataAcess.DisplayNumbers.FormatPrintRows(report);
			Export(report);
		}

		public void PrintWithoutShow(string RptPath, ReportDataSource rs)
		{
			LocalReport localReport = new LocalReport();
			localReport.DataSources.Clear();
			localReport.ReportEmbeddedResource = RptPath;
			localReport.DataSources.Add(rs);
			purl.Add(new ReportParameter("image_param", dataAcess.Properties.Settings.Default.reportImage));
			localReport.EnableExternalImages = true;
			localReport.SetParameters(purl.ToArray());
			PrintToPrinter(localReport);
		}
	}
}
