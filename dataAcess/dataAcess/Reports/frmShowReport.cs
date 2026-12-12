using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using dataAcess.Properties;

namespace dataAcess.Reports
{
	public class frmShowReport : BaseForm
	{
		private readonly string reportTitle;

		private List<ReportParameter> purl = new List<ReportParameter>();

		private IContainer components;

		public ReportViewer reportViewer1;

		public frmShowReport(string reportTitle, ReportParameter[] plarams = null)
		{
			this.reportTitle = reportTitle;
			InitializeComponent();
			layoutSettings.checkTableLay(this);
			purl.Add(new ReportParameter("arabicName", Settings.Default.arabicName));
			purl.Add(new ReportParameter("englishName", Settings.Default.englishName));
			purl.Add(new ReportParameter("arabicAddress", Settings.Default.arabicAddress));
			purl.Add(new ReportParameter("englishAddress", Settings.Default.englishAddress));
			purl.Add(new ReportParameter("tell", Settings.Default.tell));
			purl.Add(new ReportParameter("image_param", Settings.Default.reportImage));
			purl.Add(new ReportParameter("reportTitle", reportTitle));
			if (plarams != null && plarams.Length != 0)
			{
				purl.AddRange(plarams);
			}
		}

		private void frmShowReport_Load(object sender, EventArgs e)
		{
			string template = reportViewer1.LocalReport.ReportEmbeddedResource ?? "";
			reportViewer1.LocalReport.DisplayName = PrintFileName.GetDisplayName(reportTitle, reportViewer1.LocalReport);
			reportViewer1.LocalReport.EnableExternalImages = true;
			dataAcess.DisplayNumbers.PreparePrintViewer(reportViewer1, purl);
			if (template.StartsWith("dataAcess.Reports.rpt", StringComparison.Ordinal))
				AddOrientationSelector();
			reportViewer1.ZoomMode = ZoomMode.Percent;
			reportViewer1.ZoomPercent = 150;
			reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
		}

		private void AddOrientationSelector()
		{
			var bar = new ToolStrip { Dock = DockStyle.Top, GripStyle = ToolStripGripStyle.Hidden, RightToLeft = RightToLeft.Yes };
			var choice = new ToolStripComboBox { DropDownStyle = ComboBoxStyle.DropDownList, AccessibleName = "اتجاه الصفحة" };
			choice.Items.AddRange(new object[] { "عمودي", "أفقي" });
			choice.SelectedIndex = reportViewer1.LocalReport.GetDefaultPageSettings().IsLandscape ? 1 : 0;
			reportViewer1.PageSettingsChanged += (sender, args) =>
				choice.SelectedIndex = reportViewer1.GetPageSettings().Landscape ? 1 : 0;
			bar.Items.Add(new ToolStripLabel("اتجاه الصفحة"));
			bar.Items.Add(choice);
			Controls.Add(bar);
			bar.SendToBack();
			choice.SelectedIndexChanged += (sender, args) =>
			{
				var page = reportViewer1.GetPageSettings();
				bool landscape = choice.SelectedIndex == 1;
				if (page.Landscape == landscape) return;
				reportViewer1.CancelRendering(0);
				page.Landscape = landscape;
				reportViewer1.SetPageSettings(page);
				reportViewer1.RefreshReport();
			};
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
			base.SuspendLayout();
			this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.reportViewer1.Location = new System.Drawing.Point(0, 0);
			this.reportViewer1.Name = "reportViewer1";
			this.reportViewer1.PageCountMode = Microsoft.Reporting.WinForms.PageCountMode.Actual;
			this.reportViewer1.Size = new System.Drawing.Size(448, 461);
			this.reportViewer1.TabIndex = 0;
			this.reportViewer1.ZoomMode = Microsoft.Reporting.WinForms.ZoomMode.PageWidth;
			this.reportViewer1.ZoomPercent = 150;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new System.Drawing.Size(448, 461);
			base.Controls.Add(this.reportViewer1);
			base.Name = "frmShowReport";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			this.Text = "frmShowReport";
			base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			base.Load += new System.EventHandler(frmShowReport_Load);
			base.ResumeLayout(false);
		}
	}
}
