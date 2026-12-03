using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using Station_System.DAL;
using Station_System.PL;
using Station_System.Properties;
using Station_System.Report;
using dataAcess;

namespace Station_System.BL
{
	internal class cls_BillsPrints
	{
		private CultureInfo culturez = new CultureInfo("en-US");

		private Cls_PassDataToReport rep;

		private ReportDataSource rs = new ReportDataSource();

		private string billType;

		private string RPT;

		private string FormatNumber<T>(T number, int maxDecimals = 4)
		{
			return dataAcess.DisplayNumbers.Format(Convert.ToDecimal(number));
		}

		public void prints(DataTable dgv_billDetails, DataAccessLayer dal, string billT)
		{
			try
			{
				List<Cls_PassDataToReport> list = new List<Cls_PassDataToReport>();
				list.Clear();
				ToWord toWord = new ToWord(Convert.ToDecimal(dgv_billDetails.Rows[0]["lastTotal"].ToString()), Program.dal.Currencys(dgv_billDetails.Rows[0]["currencyName"].ToString()));
				if (billT.Contains("مباع"))
				{
					billType = "مبيعات";
				}
				else if (billT.Contains("مشترى"))
				{
					billType = "مشتريات";
				}
				else if (billT.Contains("مردود مبيعات/"))
				{
					billType = "مردودات مبيعات";
					billT = "اسم العميل /";
				}
				else if (billT.Contains("مردود مشتريات/"))
				{
					billType = "مردودات المشتريات";
					billT = "اسم المورد /";
				}
				else if (billT.Contains("حساب اول مدة/"))
				{
					billType = "رصيد افتتاحي";
				}
				rs = new ReportDataSource();
				for (int i = 0; i < dgv_billDetails.Rows.Count; i++)
				{
					Cls_PassDataToReport cls_PassDataToReport = new Cls_PassDataToReport
					{
						amount = billT,
						det1 = dgv_billDetails.Rows[i]["Reallyquintity"].ToString(),
						time = dgv_billDetails.Rows[i]["processNumber"].ToString(),
						det2 = FormatNumber(Convert.ToDouble(dgv_billDetails.Rows[i]["Billdesc"].ToString())),
						username = FormatNumber(Convert.ToDouble(dgv_billDetails.Rows[i]["lastTotal"].ToString())),
						currency = clsSettings.userName,
						price = FormatNumber(Convert.ToDouble(dgv_billDetails.Rows[i]["amount"].ToString())),
						notes = dgv_billDetails.Rows[i]["ProductName_Arabic"].ToString(),
						number = dgv_billDetails.Rows[i]["BillID"].ToString(),
						currency2 = FormatNumber(Convert.ToDouble(dgv_billDetails.Rows[i]["price"].ToString())),
						accountname = dgv_billDetails.Rows[i]["customerName"].ToString()
					};
					cls_PassDataToReport.date = events.DetectDateTimeFormat(dgv_billDetails.Rows[i]["theDate"].ToString(), culturez).ToString("yyyy/MM/dd");
					cls_PassDataToReport.stringAmount = toWord.ConvertToArabic().ToString();
					cls_PassDataToReport.type = "فاتورة " + billType + " " + dgv_billDetails.Rows[i]["BillType"].ToString();
					cls_PassDataToReport.stringAmount2 = dgv_billDetails.Rows[i]["UnitName_Arabic"].ToString();
					cls_PassDataToReport.prints = FormatNumber(Convert.ToDouble(dgv_billDetails.Rows[i]["BillTotal"].ToString()));
					cls_PassDataToReport.accountname2 = dgv_billDetails.Rows[i]["Barcode"].ToString();
					cls_PassDataToReport.mcamount = dgv_billDetails.Rows[i]["currencyName"].ToString();
					cls_PassDataToReport.ExchangeNameA = Program.dal.ExchangeNameA;
					cls_PassDataToReport.ExchangeNameE = Program.dal.ExchangeNameE;
					cls_PassDataToReport.AddressA = Program.dal.AddressA;
					cls_PassDataToReport.AddressE = Program.dal.AddressE;
					cls_PassDataToReport.Tell = Program.dal.Tell;
					rep = cls_PassDataToReport;
					list.Add(rep);
				}
				rs.Name = "DataSet1";
				rs.Value = list;
				RPT = "Station_System.SalsePoint_System.bills_Rpt.FullBills.FullBills_withDesc.rdlc";
				if (!Station_System.Properties.Settings.Default.showDoc)
				{
					new Cls_print().PrintWithoutShow(RPT, rs);
					return;
				}
				frm_ShowReport frm_ShowReport = new frm_ShowReport();
				frm_ShowReport.reportViewer1.LocalReport.DataSources.Clear();
				frm_ShowReport.reportViewer1.LocalReport.DataSources.Add(rs);
				frm_ShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = RPT;
				frm_ShowReport.ShowDialog();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}
	}
}
