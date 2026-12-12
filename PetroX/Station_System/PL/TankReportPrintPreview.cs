using System.Linq;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace Station_System.PL
{
	internal sealed class TankReportPrintPreview : Form
	{
		private readonly ReportViewer viewer;

		private readonly DataTable printData;

		private bool rendered;

		public TankReportPrintPreview(DataTable report, int reportKind, string period, string filters)
		{
			if (report == null)
			{
				throw new ArgumentNullException("report");
			}
			if (reportKind < 0 || reportKind > 2)
			{
				throw new ArgumentOutOfRangeException("reportKind");
			}
			base.Name = "TankReportPrintPreview";
			Text = "طباعة تقرير الخزانات";
			base.Icon = PetroXBrand.Icon;
			Font = PetroXTypography.Create(11f);
			BackColor = Color.FromArgb(241, 246, 252);
			base.ClientSize = new Size(1100, 760);
			MinimumSize = new Size(800, 570);
			base.StartPosition = FormStartPosition.CenterParent;
			RightToLeft = RightToLeft.Yes;
			RightToLeftLayout = true;
			FlowLayoutPanel flowLayoutPanel = new FlowLayoutPanel
			{
				Dock = DockStyle.Top,
				Height = 58,
				Padding = new Padding(12, 4, 12, 4),
				FlowDirection = FlowDirection.LeftToRight,
				WrapContents = false
			};
			PetroXButton petroXButton = new PetroXButton
			{
				Name = "btnPrint",
				Text = "طباعة",
				Primary = true,
				Width = 150,
				Height = 44
			};
			PetroXButton petroXButton2 = new PetroXButton
			{
				Name = "btnClose",
				Text = "إغلاق",
				Width = 130,
				Height = 44,
				CausesValidation = false
			};
			flowLayoutPanel.Controls.AddRange(new Control[2] { petroXButton, petroXButton2 });
			viewer = new ReportViewer
			{
				Name = "reportViewer",
				Dock = DockStyle.Fill,
				ProcessingMode = ProcessingMode.Local,
				ShowBackButton = false,
				ShowDocumentMapButton = false,
				ShowPrintButton = true,
				ShowExportButton = true,
				ZoomMode = ZoomMode.PageWidth
			};
			base.Controls.Add(viewer);
			base.Controls.Add(flowLayoutPanel);
			base.CancelButton = petroXButton2;
			petroXButton2.Click += delegate
			{
				Close();
			};
			petroXButton.Click += delegate
			{
				try
				{
					if (rendered)
					{
						viewer.PrintDialog();
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show(this, "تعذر الطباعة: " + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			};
			string[] array = new string[3] { "TankQuantitySummary.rdlc", "TankQuantityTotals.rdlc", "TankQuantityDetails.rdlc" };
			using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Station_System.Reports." + array[reportKind]))
			{
				if (stream == null)
				{
					throw new InvalidOperationException("ملف تقرير الخزانات غير موجود في التطبيق.");
				}
				var definition = System.Xml.Linq.XDocument.Load(stream);
                foreach (var element in definition.Descendants().Where(e => e.Name.LocalName == "Format" && e.Value == "N3"))
                    element.Value = dataAcess.DisplayNumbers.Mask;
                using (var configured = new MemoryStream())
                {
                    definition.Save(configured);
                    configured.Position = 0;
                    dataAcess.DisplayNumbers.LoadPrintDefinition(viewer.LocalReport, configured);
                }
			}
			printData = PrepareData(report, reportKind);
			viewer.LocalReport.DataSources.Add(new ReportDataSource("TankData", printData));
			string[] array2 = new string[3] { "تقرير إجمالي كميات الخزانات", "تقرير إجمالي الوارد والمنصرف للخزانات", "تقرير حركات الخزانات التفصيلي" };
			viewer.LocalReport.SetParameters(new ReportParameter[3]
			{
				new ReportParameter("Title", array2[reportKind]),
				new ReportParameter("Period", period ?? ""),
				new ReportParameter("Filters", filters ?? "")
			});
			viewer.LocalReport.DisplayName = dataAcess.PrintFileName.Sanitize(array2[reportKind] + " " + (period ?? "") + " " + (filters ?? ""));
		}

		internal static DataTable PrepareData(DataTable source, int kind)
		{
			DataTable dataTable = new DataTable("TankData");
			dataTable.Columns.Add("TankName", typeof(string));
			dataTable.Columns.Add("MaterialName", typeof(string));
			if (kind == 2)
			{
				dataTable.Columns.Add("MovementType", typeof(string));
				dataTable.Columns.Add("Quantity", typeof(decimal));
				dataTable.Columns.Add("MovementDate", typeof(DateTime));
				dataTable.Columns.Add("MovementMethod", typeof(string));
			}
			else
			{
				if (kind == 1)
				{
					dataTable.Columns.Add("Incoming", typeof(decimal));
					dataTable.Columns.Add("Outgoing", typeof(decimal));
				}
				dataTable.Columns.Add("Balance", typeof(decimal));
			}
			dataTable.Columns.Add("Excess", typeof(decimal));
			foreach (DataRow row in source.Rows)
			{
				if (row.RowState == DataRowState.Deleted)
				{
					continue;
				}
				DataRow dataRow2 = dataTable.NewRow();
				dataRow2["TankName"] = row["اسم الخزان"];
				dataRow2["MaterialName"] = row["اسم المادة"];
				if (kind == 2)
				{
					dataRow2["MovementType"] = row["نوع الحركة"];
					dataRow2["Quantity"] = row["الكمية"];
					dataRow2["MovementDate"] = row["التاريخ"];
					dataRow2["MovementMethod"] = row["طريقة الحركة"];
				}
				else
				{
					if (kind == 1)
					{
						dataRow2["Incoming"] = row["إجمالي وارد"];
						dataRow2["Outgoing"] = row["إجمالي منصرف"];
					}
					dataRow2["Balance"] = row["الكمية المتبقية"];
				}
				dataRow2["Excess"] = row[TankReportRepository.ExcessColumn];
				dataTable.Rows.Add(dataRow2);
			}
			return dataTable;
		}

		protected override void OnShown(EventArgs e)
		{
			base.OnShown(e);
			try
			{
				dataAcess.DisplayNumbers.PreparePrintViewer(viewer);
				viewer.SetDisplayMode(DisplayMode.PrintLayout);
				rendered = true;
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, "تعذر إعداد معاينة التقرير: " + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			if (disposing && printData != null)
			{
				printData.Dispose();
			}
		}
	}
}
