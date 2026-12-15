using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;
using dataAcess;
using dataAcess.Reports;
using Microsoft.Reporting.WinForms;

namespace Station_System.PL
{
	internal static class RecordGridPreview
	{
		internal static void Show(DataGridView grid, bool selectedOnly, string caption, AccountReportTitle title = null)
		{
			var columns = grid.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible)
				.OrderBy(c => c.DisplayIndex).ToArray();
			if (columns.Length == 0) return;
			var data = new DataTable();
			for (int i = 0; i < columns.Length; i++) data.Columns.Add("param" + i);
			foreach (DataGridViewRow row in grid.Rows)
			{
				if (row.IsNewRow || !row.Visible || (selectedOnly && !columns.Any(c => row.Cells[c.Index].Selected))) continue;
				data.Rows.Add(columns.Select(c => row.Cells[c.Index].FormattedValue).ToArray());
			}
			if (data.Rows.Count == 0)
			{
				msg.warningMsg(selectedOnly ? "يرجى تحديد سجلات للطباعة." : "لا توجد سجلات للطباعة.");
				return;
			}

			var preview = (title ?? new AccountReportTitle()).CreatePreview(caption, new[] { new ReportParameter("userName", clsSettings.userName) });
			var report = preview.reportViewer1.LocalReport;
			ConfigurePrint(report, columns.Select(c => c.HeaderText).ToArray());
			report.DataSources.Add(new ReportDataSource("DataSet1", data));
			int account = Array.FindIndex(columns, c => c.Name == "حساب الامانات" || c.Name == "اسم الحساب");
			if (account >= 0) DisplayNumbers.SetPrintAccountColumn(report, "param" + account);
			preview.Show();
		}

		// Keep the station preview's header and cell styles, replacing its fixed sales columns.
		private static void ConfigurePrint(LocalReport report, string[] headers)
		{
			using var template = typeof(RecordGridPreview).Assembly.GetManifestResourceStream(
				"Station_System.PL.stationSystem.reports.salseDetailsRpt4.rdlc");
			var definition = XDocument.Load(template);
			var root = definition.Root;
			XNamespace ns = root.Name.Namespace;
			var table = root.Descendants(ns + "Tablix").Single();
			var rows = table.Descendants(ns + "TablixCells").ToArray();
			int count = headers.Length;
			int width = count > 6 ? 28 : 20;
			if (count > 6)
			{
				root.Element(ns + "Page").Element(ns + "PageWidth").Value = "29.7cm";
				root.Element(ns + "Page").Element(ns + "PageHeight").Value = "21cm";
			}
			root.Element(ns + "Width").Value = table.Element(ns + "Width").Value = width + "cm";
			table.Element(ns + "Left").Value = "0cm";
			var columnWidth = ((decimal)width / count).ToString("0.####", CultureInfo.InvariantCulture) + "cm";
			var indexes = Enumerable.Range(0, count);
			var fields = root.Descendants(ns + "Fields").Single();
			fields.ReplaceNodes(indexes.Select(i => new XElement(ns + "Field", new XAttribute("Name", "param" + i),
				new XElement(ns + "DataField", "param" + i))));
			table.Descendants(ns + "TablixColumns").Single().ReplaceNodes(indexes.Select(i =>
				new XElement(ns + "TablixColumn", new XElement(ns + "Width", columnWidth))));
			table.Element(ns + "TablixColumnHierarchy").Element(ns + "TablixMembers").ReplaceNodes(
				indexes.Select(i => new XElement(ns + "TablixMember")));
			rows[0].Descendants(ns + "ColSpan").Single().Value = count.ToString(CultureInfo.InvariantCulture);
			rows[0].ReplaceNodes(rows[0].Elements().First(), indexes.Skip(1).Select(i => new XElement(ns + "TablixCell")));
			for (int r = 1; r <= 2; r++)
			{
				var prototype = rows[r].Elements().First();
				rows[r].RemoveNodes();
				foreach (int i in indexes.Reverse())
				{
					var cell = new XElement(prototype);
					string name = "RecordGrid" + r + "_" + i;
					cell.Descendants(ns + "Textbox").Single().SetAttributeValue("Name", name);
					cell.Descendants().Single(e => e.Name.LocalName == "DefaultName").Value = name;
					cell.Descendants(ns + "Value").Single().Value = r == 1 ? headers[i] : "=Fields!param" + i + ".Value";
					if (r == 2)
					{
						cell.Descendants(ns + "FontWeight").Single().Value = "Normal";
						cell.Descendants(ns + "BackgroundColor").Single().Value = "White";
					}
					rows[r].Add(cell);
				}
			}
			using var stream = new MemoryStream();
			definition.Save(stream);
			stream.Position = 0;
			DisplayNumbers.LoadPrintDefinition(report, stream);
		}
	}
}
