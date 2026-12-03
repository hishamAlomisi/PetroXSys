using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using Station_System.PL;
using dataAcess;
using dataAcess.Properties;

namespace Station_System.Report
{
	public class frm_ShowReport : dataAcess.BaseForm
	{
		public List<ReportParameter> purl = new List<ReportParameter>();

		private IContainer components;

		public ReportViewer reportViewer1;

		private BindingSource Cls_PassDataToReportBindingSource;

		public frm_ShowReport()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
		}

		public void addDefultParams()
		{
			purl.Add(new ReportParameter("arabicName", dataAcess.Properties.Settings.Default.arabicName));
			purl.Add(new ReportParameter("englishName", dataAcess.Properties.Settings.Default.englishName));
			purl.Add(new ReportParameter("arabicAddress", dataAcess.Properties.Settings.Default.arabicAddress));
		}

		private void Cls_PassDataToReportBindingSource_CurrentChanged(object sender, EventArgs e)
		{
		}

		private void frm_ShowReport_Load(object sender, EventArgs e)
		{
			reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
			purl.Add(new ReportParameter("image_param", dataAcess.Properties.Settings.Default.reportImage));
			reportViewer1.LocalReport.DisplayName = dataAcess.PrintFileName.GetDisplayName(null, reportViewer1.LocalReport);
			reportViewer1.LocalReport.EnableExternalImages = true;
			dataAcess.DisplayNumbers.FormatPrintRows(reportViewer1.LocalReport);
			reportViewer1.LocalReport.SetParameters(purl.ToArray());
			reportViewer1.RefreshReport();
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
			this.components = new System.ComponentModel.Container();
			Microsoft.Reporting.WinForms.ReportDataSource reportDataSource = new Microsoft.Reporting.WinForms.ReportDataSource();
			this.Cls_PassDataToReportBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
			((System.ComponentModel.ISupportInitialize)this.Cls_PassDataToReportBindingSource).BeginInit();
			base.SuspendLayout();
			this.Cls_PassDataToReportBindingSource.DataSource = typeof(Station_System.PL.Cls_PassDataToReport);
			this.Cls_PassDataToReportBindingSource.CurrentChanged += new System.EventHandler(Cls_PassDataToReportBindingSource_CurrentChanged);
			this.reportViewer1.AutoSize = true;
			this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
			reportDataSource.Name = "DataSet1";
			reportDataSource.Value = this.Cls_PassDataToReportBindingSource;
			this.reportViewer1.LocalReport.DataSources.Add(reportDataSource);
			this.reportViewer1.LocalReport.ReportEmbeddedResource = "Station_System.Report.BuyCurrencyRpt.rdlc";
			this.reportViewer1.Location = new System.Drawing.Point(0, 0);
			this.reportViewer1.Name = "reportViewer1";
			this.reportViewer1.PageCountMode = Microsoft.Reporting.WinForms.PageCountMode.Actual;
			this.reportViewer1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.reportViewer1.Size = new System.Drawing.Size(659, 463);
			this.reportViewer1.TabIndex = 0;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new System.Drawing.Size(659, 463);
			base.Controls.Add(this.reportViewer1);
			base.Name = "frm_ShowReport";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "frm_ShowReport";
			base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			base.Load += new System.EventHandler(frm_ShowReport_Load);
			((System.ComponentModel.ISupportInitialize)this.Cls_PassDataToReportBindingSource).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
