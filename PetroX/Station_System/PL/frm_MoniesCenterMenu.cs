using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using Microsoft.Reporting.WinForms;
using Station_System.BL;
using Station_System.Properties;
using Station_System.Report;
using dataAcess;

namespace Station_System.PL
{
	public class frm_MoniesCenterMenu : dataAcess.BaseForm
	{
		private sealed class PreparedReport : IDisposable
		{
			internal DataTable Table;

			internal int ReadCommands;

			public void Dispose()
			{
				if (Table != null)
				{
					Table.Dispose();
				}
			}
		}

		private sealed class ReportSnapshot
		{
			internal object Source;

			internal DataGridViewCellStyle[] Columns;

			internal DataGridViewCellStyle[] Rows;

			internal int[] Widths;

			internal int[] Heights;

			internal bool[] Visible;

			internal int FirstRow;

			internal int HorizontalOffset;

			internal int CurrentRow;

			internal int CurrentColumn;
		}

		private readonly CancellationTokenSource formCancellation = new CancellationTokenSource();

		private CancellationTokenSource reportCancellation;

		private bool reportBusy;

		private bool reportClosing;

		private bool reportResourcesDisposed;

		private int lastReportReadCommands;

		private Dictionary<Control, bool> enabledBeforeReport;

		private string refreshText;

		private string normalCaption;

		private Image refreshImage;

		private bool previousWaitCursor;

		private Label reportStatus;

		private readonly Font reportBoldFont = new Font("Tahoma", 8f, FontStyle.Bold);

		private readonly Font reportRegularFont = new Font("Tahoma", 8f, FontStyle.Regular);

		private string date_type;


		private string eradat;

		private string select_report;

		private int x;

		private ReportDataSource rs = new ReportDataSource();

		private decimal amount;

		private IContainer components;

		private DataGridView dgv_currency;

		private DateTimePicker dtp_selected;

		private Button button2;

		private Button button6;

		private Button button1;

		private BalloonTip ballon;

		private GroupBox groupBox4;

		private GroupBox groupBox3;

		private Label label7;

		private Label label11;

		private PanelEx panelEx2;

		private ComboBoxEx cmb_level;

		private ComboBoxEx cmb_showType;

		private TableLayoutPanel tableLayoutPanel1;

		public frm_MoniesCenterMenu()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
			InitializeReportState();
			dataAcess.Presentation.BranchRecordScreen.ConfigureReport(this, () => _ = LoadReportAsync(null), dgv_currency);
			FinancialReportLayout.Install(tableLayoutPanel1, panelEx2, dgv_currency, reportStatus,
				new[] { new Control[] { label11, cmb_showType, dtp_selected }, new Control[] { label7, cmb_level } },
				new Control[] { button2, button6, button1 }, new Control[] {  });
		}

		public void get_first()
		{
			dtp_selected.Format = DateTimePickerFormat.Custom;
			dtp_selected.CustomFormat = "dd/MM/yyyy";
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("sho_type");
			dataTable.Columns.Add("sho_diplay");
			dataTable.Rows.Add();
			dataTable.Rows[0]["sho_type"] = "toDay";
			dataTable.Rows[0]["sho_diplay"] = "حتى يوم";
			cmb_showType.DataSource = dataTable;
			cmb_showType.DisplayMember = "sho_diplay";
			cmb_showType.ValueMember = "sho_type";
			DataTable dataTable2 = new DataTable();
			dataTable2.Columns.Add("sho_type");
			dataTable2.Columns.Add("sho_diplay");
			dataTable2.Rows.Add();
			dataTable2.Rows[0]["sho_type"] = "AllLevels";
			dataTable2.Rows[0]["sho_diplay"] = "كـافـة المستويـات";
			dataTable2.Rows.Add();
			dataTable2.Rows[1]["sho_type"] = "1st";
			dataTable2.Rows[1]["sho_diplay"] = "المستـــــوى الأول";
			dataTable2.Rows.Add();
			dataTable2.Rows[2]["sho_type"] = "2nd";
			dataTable2.Rows[2]["sho_diplay"] = "المستـــوى الثاني";
			dataTable2.Rows.Add();
			dataTable2.Rows[3]["sho_type"] = "3rd";
			dataTable2.Rows[3]["sho_diplay"] = "المستـــوى الثالث";
			dataTable2.Rows.Add();
			dataTable2.Rows[4]["sho_type"] = "4th";
			dataTable2.Rows[4]["sho_diplay"] = "المستـــوى الرابع";
			dataTable2.Rows.Add();
			dataTable2.Rows[5]["sho_type"] = "5th";
			dataTable2.Rows[5]["sho_diplay"] = "المستـــوى الخامس";
			cmb_level.DataSource = dataTable2;
			cmb_level.DisplayMember = "sho_diplay";
			cmb_level.ValueMember = "sho_type";
		}

		public void get_showType()
		{
			try
			{
				date_type = ReportDateRange.ThroughDay(dtp_selected.Value).Predicate("thed");
			}
			catch
			{
			}
		}

		public void get_levels()
		{
			try
			{
			}
			catch
			{
			}
		}

		private static string FormatNumber<T>(T number, int maxDecimals = 4)
		{
			return dataAcess.DisplayNumbers.Format(Convert.ToDecimal(number));
		}

		private void frm_MoniesCenterMenu_Load(object sender, EventArgs e)
		{
			get_first();
		}

		public async void general()
		{
			await LoadReportAsync(null);
		}

		private static DataTable ReadTable(FinancialReportReadSession session, Dictionary<string, DataTable> cache, string sql)
		{
			session.CancellationToken.ThrowIfCancellationRequested();
			if (!cache.TryGetValue(sql, out var value))
			{
				value = session.GetTable(sql);
				cache.Add(sql, value);
			}
			return value.Copy();
		}

		private static DataTable SearchAccounts(FinancialReportReadSession session, Dictionary<string, DataTable> cache, string accountName)
		{
			return ReadTable(session, cache, "select tblAccounts.id,tblAccounts.accountnumber,accountname,fathernumber,accountreference from tblAccounts where tblAccounts.accountname like '%" + accountName.Replace("'", "''") + "%'" + AccountVisibility.And("tblAccounts.id"));
		}

		private static DataTable BuildReport(FinancialReportReadSession session, string level, string dateFilter)
		{
			Dictionary<string, DataTable> cache = new Dictionary<string, DataTable>(StringComparer.Ordinal);
			string text = "";
			string text2 = "";
			int num = 0;
			DataTable dataTable2 = new DataTable();
			dataTable2.Columns.Add("كلي");
			dataTable2.Columns.Add("جزئي");
			dataTable2.Columns.Add("اسم الحساب");
			dataTable2.Columns.Add("رقم الحساب");
			dataTable2.Columns.Add(" المستوى");
			text = "";
			DataTable dataTable3 = new DataTable();
			DataTable dataTable4 = new DataTable();
			DataTable dataTable5 = new DataTable();
			DataTable dataTable6 = new DataTable();
			new DataTable();
			DataTable dataTable7 = new DataTable();
			DataTable dataTable8 = new DataTable();
			text2 = "SELECT accountname,accountnumber from tblaccounts where tblaccounts.fathernumber=0 " + AccountVisibility.And("id");
			dataTable8 = ReadTable(session, cache, text2);
			if (dataTable8.Rows.Count > 0)
			{
				for (int i = 0; i < dataTable8.Rows.Count; i++)
				{
					num = Convert.ToInt32(dataTable8.Rows[i]["accountnumber"].ToString());
					dataTable4 = SearchAccounts(session, cache, dataTable8.Rows[i]["accountname"].ToString());
					if (dataTable4.Rows.Count <= 0)
					{
						continue;
					}
					dataTable2.Rows.Add();
					dataTable2.Rows[dataTable2.Rows.Count - 1][2] = dataTable4.Rows[0]["accountname"].ToString();
					dataTable2.Rows[dataTable2.Rows.Count - 1][3] = dataTable4.Rows[0]["accountnumber"].ToString();
					dataTable2.Rows[dataTable2.Rows.Count - 1][4] = "1";
					dataTable3 = ReadTable(session, cache, "select * from tblaccounts where fathernumber=" + dataTable4.Rows[0]["accountnumber"] + AccountVisibility.And("id"));
					if (dataTable3.Rows.Count > 0)
					{
						switch (level)
						{
						default:
							if (!(level == "5th"))
							{
								break;
							}
							goto case "AllLevels";
						case "AllLevels":
						case "2nd":
						case "3rd":
						case "4th":
						{
							for (int j = 0; j < dataTable3.Rows.Count; j++)
							{
								dataTable2.Rows.Add();
								dataTable2.Rows[dataTable2.Rows.Count - 1][2] = dataTable3.Rows[j]["accountname"].ToString();
								dataTable2.Rows[dataTable2.Rows.Count - 1][3] = dataTable3.Rows[j]["accountnumber"].ToString();
								text = "accountnumber in(" + dataTable3.Rows[0]["accountnumber"].ToString();
								dataTable5 = ReadTable(session, cache, "select * from tblaccounts where fathernumber=" + dataTable3.Rows[j]["accountnumber"] + AccountVisibility.And("id"));
								if (dataTable5.Rows.Count > 0)
								{
									switch (level)
									{
									default:
										if (!(level == "5th"))
										{
											break;
										}
										goto case "AllLevels";
									case "AllLevels":
									case "3rd":
									case "4th":
									{
										dataTable2.Rows[dataTable2.Rows.Count - 1][4] = "2";
										for (int k = 0; k < dataTable5.Rows.Count; k++)
										{
											dataTable2.Rows.Add();
											dataTable2.Rows[dataTable2.Rows.Count - 1][2] = "------ " + dataTable5.Rows[k]["accountname"].ToString();
											dataTable2.Rows[dataTable2.Rows.Count - 1][3] = dataTable5.Rows[k]["accountnumber"].ToString();
											text = text + "," + dataTable5.Rows[k]["accountnumber"].ToString();
											dataTable6 = ReadTable(session, cache, "select * from tblaccounts where fathernumber=" + dataTable5.Rows[k]["accountnumber"] + AccountVisibility.And("id"));
											if (dataTable6.Rows.Count > 0)
											{
												if (level == "AllLevels" || level == "4th" || level == "5th")
												{
													dataTable2.Rows[dataTable2.Rows.Count - 1][4] = "3";
													for (int l = 0; l < dataTable6.Rows.Count; l++)
													{
														dataTable2.Rows.Add();
														dataTable2.Rows[dataTable2.Rows.Count - 1][2] = "-------------------" + dataTable6.Rows[l]["accountname"].ToString();
														dataTable2.Rows[dataTable2.Rows.Count - 1][3] = dataTable6.Rows[l]["accountnumber"].ToString();
														text = text + "," + dataTable6.Rows[l]["accountnumber"].ToString();
														dataTable7 = ReadTable(session, cache, "select * from tblaccounts where fathernumber=" + dataTable6.Rows[l]["accountnumber"] + AccountVisibility.And("id"));
														if (dataTable7.Rows.Count > 0)
														{
															if (level == "AllLevels" || level == "5th")
															{
																dataTable2.Rows[dataTable2.Rows.Count - 1][4] = "5";
																for (int m = 0; m < dataTable7.Rows.Count; m++)
																{
																	dataTable2.Rows.Add();
																	dataTable2.Rows[dataTable2.Rows.Count - 1][2] = "---------------------------" + dataTable7.Rows[m]["accountname"].ToString();
																	dataTable2.Rows[dataTable2.Rows.Count - 1][3] = dataTable7.Rows[m]["accountnumber"].ToString();
																	dataTable2.Rows[dataTable2.Rows.Count - 1][4] = "4";
																	text = text + "," + dataTable7.Rows[m]["accountnumber"].ToString();
																}
															}
															dataAcess.Presentation.GridSummaryRows.Mark(dataTable2.Rows.Add());
															dataTable2.Rows[dataTable2.Rows.Count - 1][2] = "-------------------إجمالي " + dataTable6.Rows[l]["accountname"].ToString();
															dataTable2.Rows[dataTable2.Rows.Count - 1][3] = dataTable6.Rows[l]["accountnumber"].ToString();
															dataTable2.Rows[dataTable2.Rows.Count - 1][4] = "55";
														}
														else
														{
															dataTable2.Rows[dataTable2.Rows.Count - 1][4] = "66";
														}
													}
												}
												dataAcess.Presentation.GridSummaryRows.Mark(dataTable2.Rows.Add());
												dataTable2.Rows[dataTable2.Rows.Count - 1][2] = "------  إجمالــي " + dataTable5.Rows[k]["accountname"].ToString();
												dataTable2.Rows[dataTable2.Rows.Count - 1][3] = dataTable5.Rows[k]["accountnumber"].ToString();
												dataTable2.Rows[dataTable2.Rows.Count - 1][4] = "11";
											}
											else
											{
												dataTable2.Rows[dataTable2.Rows.Count - 1][4] = "66";
											}
										}
										break;
									}
									}
									dataAcess.Presentation.GridSummaryRows.Mark(dataTable2.Rows.Add());
									dataTable2.Rows[dataTable2.Rows.Count - 1][2] = "<< إجمالــي " + dataTable3.Rows[j]["accountname"].ToString() + ">>";
									dataTable2.Rows[dataTable2.Rows.Count - 1][3] = dataTable3.Rows[j]["accountnumber"].ToString();
									dataTable2.Rows[dataTable2.Rows.Count - 1][4] = "22";
								}
								else
								{
									dataTable2.Rows[dataTable2.Rows.Count - 1][4] = "66";
								}
								text += ") and";
							}
							break;
						}
						}
					}
					else
					{
						text = "";
					}
					dataAcess.Presentation.GridSummaryRows.Mark(dataTable2.Rows.Add());
					dataTable2.Rows[dataTable2.Rows.Count - 1][2] = "اجمــــالي " + dataTable8.Rows[i]["accountname"].ToString();
					dataTable2.Rows[dataTable2.Rows.Count - 1][3] = dataTable8.Rows[i]["accountnumber"].ToString();
					dataTable2.Rows[dataTable2.Rows.Count - 1][4] = "12";
					dataTable4.Clear();
					dataTable3.Clear();
					dataTable5.Clear();
					dataTable6.Clear();
				}
				dataAcess.Presentation.GridSummaryRows.Mark(dataTable2.Rows.Add());
				dataTable2.Rows[dataTable2.Rows.Count - 1][2] = "الاجـــمالي ";
				dataTable2.Rows[dataTable2.Rows.Count - 1][3] = dataTable8.Rows[0]["accountnumber"].ToString();
				dataTable2.Rows[dataTable2.Rows.Count - 1][4] = "15";
				ApplyValues(session, dataTable2, dateFilter);
				return dataTable2;
			}
			return null;
		}

		private async void button2_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "Refresh")) return;
			await LoadReportAsync(null);
		}

		public void printSelected()
		{
			try
			{
				if (dgv_currency.Rows.Count > 1)
				{
					int num = dgv_currency.Rows.Count - 1;
					List<Cls_AccountReports> list = new List<Cls_AccountReports>();
					list.Clear();
					frm_ShowReport frm_ShowReport = new frm_ShowReport();
					for (int i = 0; i < num; i++)
					{
						string currency = ((!(dgv_currency.Rows[i].Cells[4].Value.ToString() == "12") && !(dgv_currency.Rows[i].Cells[4].Value.ToString() == "13") && !(dgv_currency.Rows[i].Cells[4].Value.ToString() == "15")) ? "يمني" : "-");
						Cls_AccountReports item = new Cls_AccountReports
						{
							maden = dgv_currency.Rows[i].Cells[0].Value.ToString(),
							daen = dgv_currency.Rows[i].Cells[1].Value.ToString(),
							currency = currency,
							accountname = dgv_currency.Rows[i].Cells[2].Value.ToString(),
							username = clsSettings.userName,
							time = BusinessDate.Display(DateTime.Now),
							type = "قائمة المركز المالي",
							ExchangeNameA = Program.dal.ExchangeNameA,
							ExchangeNameE = Program.dal.ExchangeNameE,
							AddressA = Program.dal.AddressA,
							AddressE = Program.dal.AddressE,
							Tell = Program.dal.Tell
						};
						list.Add(item);
					}
					frm_ShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = "Station_System." + Station_System.Properties.Settings.Default.RptName + ".ArbaahAndKhasaerRpt.rdlc";
					rs.Name = "DataSet1";
					rs.Value = list;
					frm_ShowReport.reportViewer1.LocalReport.DataSources.Clear();
					frm_ShowReport.reportViewer1.LocalReport.DataSources.Add(rs);
					frm_ShowReport.ShowDialog();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void button6_Click(object sender, EventArgs e)
		{
			if (!dataAcess.BranchPermissions.Check(this, "PrintAll")) return;
			printSelected();
		}

		public void styles()
		{
			try
			{
				for (int i = 0; i < dgv_currency.Rows.Count - 1; i++)
				{
					if (dgv_currency.Rows[i].Cells[4].Value.ToString() == "1")
					{
						dgv_currency.Rows[i].DefaultCellStyle.Font = reportBoldFont;
					}
					else if (dgv_currency.Rows[i].Cells[4].Value.ToString() == "2" || dgv_currency.Rows[i].Cells[4].Value.ToString() == "11" || dgv_currency.Rows[i].Cells[4].Value.ToString() == "22" || dgv_currency.Rows[i].Cells[4].Value.ToString() == "66")
					{
						dgv_currency.Rows[i].DefaultCellStyle.Font = reportBoldFont;
					}
					else if (dgv_currency.Rows[i].Cells[4].Value.ToString() == "3")
					{
						dgv_currency.Rows[i].DefaultCellStyle.Font = reportBoldFont;
					}
					else if (dgv_currency.Rows[i].Cells[4].Value.ToString() == "12")
					{
						dgv_currency.Rows[i].DefaultCellStyle.Font = reportBoldFont;
						dataAcess.Presentation.GridSummaryRows.ApplyFinancialStyle(dgv_currency.Rows[i].DefaultCellStyle);
					}
					else if (dgv_currency.Rows[i].Cells[4].Value.ToString() == "5" || dgv_currency.Rows[i].Cells[4].Value.ToString() == "55")
					{
						dgv_currency.Rows[i].DefaultCellStyle.Font = reportBoldFont;
					}
					else if (dgv_currency.Rows[i].Cells[4].Value.ToString() == "4")
					{
						dgv_currency.Rows[i].DefaultCellStyle.Font = reportRegularFont;
					}
					else if (dgv_currency.Rows[i].Cells[4].Value.ToString() == "15")
					{
						dgv_currency.Rows[i].DefaultCellStyle.Font = reportBoldFont;
						dataAcess.Presentation.GridSummaryRows.ApplyFinancialStyle(dgv_currency.Rows[i].DefaultCellStyle, subtotal: true);
					}
				}
				dgv_currency.Columns[3].Visible = false;
				dgv_currency.Columns[4].Visible = false;
			}
			catch
			{
			}
		}

		private void button7_Click(object sender, EventArgs e)
		{
		}

		public async void get_values(DataTable dt5)
		{
			await LoadReportAsync(dt5);
		}

		private static void ApplyValues(FinancialReportReadSession session, DataTable dt5, string dateFilter)
		{
			if (dt5.Rows.Count == 0)
			{
				return;
			}
			bool flag = dt5.Rows.Count > 100;
			List<string> list = new List<string>();
			for (int i = 0; i < dt5.Rows.Count; i++)
			{
				string text = "";
				text = ((dt5.Rows[i][4].ToString() == "11") ? ("select case when sum(exchangeAmount)=0 then 0 else sum(exchangeAmount) end as totales from vewmain where   accountnumber like '" + dt5.Rows[i][3].ToString() + "%' and " + dateFilter + " ") : ((dt5.Rows[i][4].ToString() == "12") ? ("select case when sum(exchangeAmount)=0 then 0 else sum(exchangeAmount) end as totales from vewmain where accountnumber like '" + dt5.Rows[i][3].ToString() + "%' and " + dateFilter) : ((dt5.Rows[i][4].ToString() == "15") ? ("select case when sum(exchangeAmount)=0 then 0 else sum(exchangeAmount) end as totales from vewmain where " + dateFilter) : ((dt5.Rows[i][4].ToString() == "22") ? ("select case when sum(exchangeAmount)=0 then 0 else sum(exchangeAmount) end as totales from vewmain    where accountnumber like '" + dt5.Rows[i][3].ToString() + "%' and " + dateFilter + "  ") : ((!(dt5.Rows[i][4].ToString() == "55")) ? ("select case when sum(exchangeAmount)=0 then 0 else sum(exchangeAmount) end as totales from vewmain where accountnumber=" + dt5.Rows[i][3].ToString() + " and " + dateFilter + " group by accountnumber ") : ("select case when sum(exchangeAmount)=0 then 0 else sum(exchangeAmount) end as totales from vewmain    where father=" + dt5.Rows[i][3].ToString() + " and " + dateFilter + "  group by father"))))));
				string text2 = dt5.Rows[i][4].ToString();
				if (!flag)
				{
					list.Add(text);
				}
				else if (text2 != "55" && text2 != "11" && text2 != "12" && text2 != "15" && text2 != "22")
				{
					list.Add("select totales from #FinancialCenterAccountTotals where accountnumber=" + dt5.Rows[i][3].ToString());
				}
				else
				{
					list.Add(text.Replace("vewmain", "#FinancialCenterValues"));
				}
			}
			if (flag)
			{
				using (session.GetDataSet("select accountnumber,father,exchangeAmount,thed into #FinancialCenterValues from vewmain where " + dateFilter + AccountVisibility.And("accountid") + ";"))
				{
				}
				using (session.GetDataSet("select accountnumber,case when sum(exchangeAmount)=0 then 0 else sum(exchangeAmount) end as totales into #FinancialCenterAccountTotals from #FinancialCenterValues group by accountnumber;"))
				{
				}
			}
			using (DataSet dataSet = session.GetDataSet(string.Join(";\r\n", list)))
			{
				if (dataSet.Tables.Count != dt5.Rows.Count)
				{
					throw new InvalidOperationException("لم تكتمل بيانات المركز المالي.");
				}
				for (int j = 0; j < dt5.Rows.Count; j++)
				{
					session.CancellationToken.ThrowIfCancellationRequested();
					DataTable dataTable = dataSet.Tables[j];
					decimal num = 0m;
					if (dataTable.Rows.Count > 0 && dataTable.Rows[0][0].ToString() != "error" && dataTable.Rows[0][0].ToString() != "" && dataTable.Rows[0][0].ToString() != null)
					{
						num = Convert.ToDecimal(dataTable.Rows[0][0]);
						if (num > 0m)
						{
							if (dt5.Rows[j][4].ToString() == "12" || dt5.Rows[j][4].ToString() == "15" || dt5.Rows[j][4].ToString() == "22" || dt5.Rows[j][4].ToString() == "11" || dt5.Rows[j][4].ToString() == "55")
							{
								dt5.Rows[j][0] = FormatNumber(num);
							}
							else
							{
								dt5.Rows[j][1] = FormatNumber(num);
							}
						}
						else if (num < 0m)
						{
							if (dt5.Rows[j][4].ToString() == "12" || dt5.Rows[j][4].ToString() == "15" || dt5.Rows[j][4].ToString() == "22")
							{
								dt5.Rows[j][0] = "(" + FormatNumber(-num) + ")";
							}
							else
							{
								dt5.Rows[j][1] = "(" + FormatNumber(-num) + ")";
							}
						}
					}
					else
					{
						dt5.Rows[j][1] = "";
						dt5.Rows[j][0] = "";
					}
				}
			}
		}

		private void cmb_showType_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void frm_MoniesCenterMenu_FormClosing(object sender, FormClosingEventArgs e)
		{
			reportClosing = true;
			if (!reportResourcesDisposed)
			{
				formCancellation.Cancel();
			}
		}

		private void label7_Click(object sender, EventArgs e)
		{
		}

		private void dtp_selected_ValueChanged(object sender, EventArgs e)
		{
		}

		private void button1_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void dtp_selected_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				e.SuppressKeyPress = true;
				button2.PerformClick();
			}
		}

		private void InitializeReportState()
		{
			normalCaption = panelEx2.Text;
			reportStatus = new Label
			{
				Name = "reportStatus",
				AutoSize = true,
				Dock = DockStyle.Fill,
				Visible = false,
				Padding = new System.Windows.Forms.Padding(6),
				RightToLeft = RightToLeft.Yes,
				TextAlign = ContentAlignment.MiddleLeft
			};
			tableLayoutPanel1.RowCount = 2;
			tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.AutoSize));
			tableLayoutPanel1.Controls.Add(reportStatus, 0, 1);
			tableLayoutPanel1.SetColumnSpan(reportStatus, tableLayoutPanel1.ColumnCount);
		}

		private void SetReportStatus(string message, bool error)
		{
			if (!reportClosing && !base.IsDisposed && !base.Disposing)
			{
				reportStatus.Text = message ?? "";
				reportStatus.BackColor = (error ? Color.FromArgb(252, 232, 230) : Color.FromArgb(234, 241, 248));
				reportStatus.ForeColor = (error ? Color.DarkRed : Color.FromArgb(23, 54, 93));
				if (!string.IsNullOrEmpty(message))
				{
					reportStatus.MaximumSize = new Size(Math.Max(50, reportStatus.Parent.ClientSize.Width - 12), 0);
					reportStatus.Height = Math.Max(32, TextRenderer.MeasureText(message, reportStatus.Font, new Size(Math.Max(50, reportStatus.Parent.ClientSize.Width - 12), int.MaxValue), TextFormatFlags.RightToLeft | TextFormatFlags.WordBreak).Height + 12);
				}
				reportStatus.Visible = !string.IsNullOrEmpty(message);
			}
		}

		private string PriorResultMessage()
		{
			return (dgv_currency.DataSource == null) ? " لا توجد نتيجة معروضة بعد." : " ما تزال آخر نتيجة ناجحة معروضة.";
		}

		private void SetReportBusy(bool busy)
		{
			if (reportClosing || base.IsDisposed || base.Disposing)
			{
				return;
			}
			if (busy)
			{
				enabledBeforeReport = new Dictionary<Control, bool>();
				Control[] array = new Control[6] { dtp_selected, cmb_showType, cmb_level, button2, button6, dgv_currency };
				foreach (Control control in array)
				{
					enabledBeforeReport.Add(control, control.Enabled);
				}
				refreshText = button2.Text;
				refreshImage = button2.Image;
				previousWaitCursor = base.UseWaitCursor;
				Control[] array2 = new Control[5] { dtp_selected, cmb_showType, cmb_level, button6, dgv_currency };
				foreach (Control control2 in array2)
				{
					control2.Enabled = false;
				}
				button2.Text = "إيقاف التحميل";
				button2.Image = null;
				panelEx2.Text = normalCaption + " — جار\u064d إعداد التقرير...";
				base.UseWaitCursor = true;
			}
			else
			{
				if (enabledBeforeReport != null)
				{
					foreach (KeyValuePair<Control, bool> item in enabledBeforeReport)
					{
						if (!item.Key.IsDisposed)
						{
							item.Key.Enabled = item.Value;
						}
					}
				}
				enabledBeforeReport = null;
				button2.Text = refreshText;
				button2.Image = refreshImage;
				panelEx2.Text = normalCaption;
				base.UseWaitCursor = previousWaitCursor;
			}
			reportBusy = busy;
		}

		private void UpdateReportProgress(CancellationTokenSource request, FinancialReportLoadProgress progress)
		{
			if (!reportClosing && !base.IsDisposed && !base.Disposing && reportBusy && request == reportCancellation && !request.IsCancellationRequested && progress.ElapsedSeconds >= 2)
			{
				string text = progress.Message + " (" + progress.ElapsedSeconds.ToString(CultureInfo.InvariantCulture) + " ثانية)";
				panelEx2.Text = normalCaption + " — " + text;
				SetReportStatus(text + PriorResultMessage(), error: false);
			}
		}

		private ReportSnapshot CaptureReportSnapshot()
		{
			ReportSnapshot reportSnapshot = new ReportSnapshot
			{
				Source = dgv_currency.DataSource,
				FirstRow = dgv_currency.FirstDisplayedScrollingRowIndex,
				HorizontalOffset = dgv_currency.HorizontalScrollingOffset,
				CurrentRow = -1,
				CurrentColumn = -1
			};
			if (dgv_currency.CurrentCell != null)
			{
				reportSnapshot.CurrentRow = dgv_currency.CurrentCell.RowIndex;
				reportSnapshot.CurrentColumn = dgv_currency.CurrentCell.ColumnIndex;
			}
			reportSnapshot.Columns = new DataGridViewCellStyle[dgv_currency.Columns.Count];
			reportSnapshot.Widths = new int[reportSnapshot.Columns.Length];
			reportSnapshot.Visible = new bool[reportSnapshot.Columns.Length];
			for (int i = 0; i < reportSnapshot.Columns.Length; i++)
			{
				reportSnapshot.Columns[i] = dgv_currency.Columns[i].DefaultCellStyle.Clone();
				reportSnapshot.Widths[i] = dgv_currency.Columns[i].Width;
				reportSnapshot.Visible[i] = dgv_currency.Columns[i].Visible;
			}
			reportSnapshot.Rows = new DataGridViewCellStyle[dgv_currency.Rows.Count];
			reportSnapshot.Heights = new int[reportSnapshot.Rows.Length];
			for (int j = 0; j < reportSnapshot.Rows.Length; j++)
			{
				reportSnapshot.Rows[j] = dgv_currency.Rows[j].DefaultCellStyle.Clone();
				reportSnapshot.Heights[j] = dgv_currency.Rows[j].Height;
			}
			return reportSnapshot;
		}

		private void RestoreReportSnapshot(ReportSnapshot snapshot)
		{
			if (reportClosing || base.IsDisposed || base.Disposing || snapshot.Source == dgv_currency.DataSource)
			{
				return;
			}
			DataGridViewAutoSizeRowsMode autoSizeRowsMode = dgv_currency.AutoSizeRowsMode;
			DataGridViewColumnHeadersHeightSizeMode columnHeadersHeightSizeMode = dgv_currency.ColumnHeadersHeightSizeMode;
			dgv_currency.SuspendLayout();
			try
			{
				dgv_currency.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
				dgv_currency.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
				dgv_currency.DataSource = snapshot.Source;
				for (int i = 0; i < Math.Min(snapshot.Columns.Length, dgv_currency.Columns.Count); i++)
				{
					dgv_currency.Columns[i].DefaultCellStyle = snapshot.Columns[i];
					dgv_currency.Columns[i].Width = snapshot.Widths[i];
					dgv_currency.Columns[i].Visible = snapshot.Visible[i];
				}
				for (int j = 0; j < Math.Min(snapshot.Rows.Length, dgv_currency.Rows.Count); j++)
				{
					dgv_currency.Rows[j].DefaultCellStyle = snapshot.Rows[j];
					dgv_currency.Rows[j].Height = snapshot.Heights[j];
				}
				if (snapshot.CurrentRow >= 0 && snapshot.CurrentRow < dgv_currency.Rows.Count && snapshot.CurrentColumn >= 0 && snapshot.CurrentColumn < dgv_currency.Columns.Count && dgv_currency.Columns[snapshot.CurrentColumn].Visible)
				{
					dgv_currency.CurrentCell = dataAcess.Presentation.GridNavigation.VisibleCell(dgv_currency.Rows[snapshot.CurrentRow].Cells[snapshot.CurrentColumn]);
				}
				if (snapshot.FirstRow >= 0 && snapshot.FirstRow < dgv_currency.Rows.Count && !dgv_currency.Rows[snapshot.FirstRow].IsNewRow)
				{
					dgv_currency.FirstDisplayedScrollingRowIndex = snapshot.FirstRow;
				}
				dgv_currency.HorizontalScrollingOffset = snapshot.HorizontalOffset;
			}
			finally
			{
				dgv_currency.AutoSizeRowsMode = autoSizeRowsMode;
				dgv_currency.ColumnHeadersHeightSizeMode = columnHeadersHeightSizeMode;
				dgv_currency.ResumeLayout();
			}
		}

		private void PublishReport(DataTable table)
		{
			if (reportClosing || base.IsDisposed || base.Disposing)
			{
				return;
			}
			DataGridViewAutoSizeRowsMode autoSizeRowsMode = dgv_currency.AutoSizeRowsMode;
			DataGridViewColumnHeadersHeightSizeMode columnHeadersHeightSizeMode = dgv_currency.ColumnHeadersHeightSizeMode;
			dgv_currency.SuspendLayout();
			try
			{
				dgv_currency.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
				dgv_currency.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
				dgv_currency.DataSource = table;
				dgv_currency.Columns[0].Width = 130;
				dgv_currency.Columns[1].Width = 150;
				dgv_currency.Columns[2].Width = dgv_currency.Width - 285;
				dgv_currency.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dgv_currency.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dgv_currency.Rows[dgv_currency.Rows.Count - 2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				styles();
			}
			finally
			{
				dgv_currency.AutoSizeRowsMode = autoSizeRowsMode;
				dgv_currency.ColumnHeadersHeightSizeMode = columnHeadersHeightSizeMode;
				dgv_currency.ResumeLayout();
			}
		}

		private async Task LoadReportAsync(DataTable suppliedTable)
		{
			using var operation = dataAcess.Presentation.OperationProgress.Begin(this);
			using var branchScope = dataAcess.Presentation.BranchRecordScreen.Use(this);
			if (reportClosing || base.IsDisposed || base.Disposing || formCancellation.IsCancellationRequested)
			{
				return;
			}
			if (reportBusy)
			{
				if (reportCancellation != null)
				{
					reportCancellation.Cancel();
				}
				return;
			}
			ReportSnapshot previous = CaptureReportSnapshot();
			CancellationTokenSource request = CancellationTokenSource.CreateLinkedTokenSource(formCancellation.Token);
			reportCancellation = request;
			Exception genericError = null;
			SetReportBusy(busy: true);
			try
			{
				get_showType();
				string dateFilter = date_type;
				string level = Convert.ToString(cmb_level.SelectedValue);
				CultureInfo culture = (CultureInfo)CultureInfo.CurrentCulture.Clone();
				CultureInfo uiCulture = (CultureInfo)CultureInfo.CurrentUICulture.Clone();
				DataTable copy = suppliedTable?.Copy();
				Progress<FinancialReportLoadProgress> progress = new Progress<FinancialReportLoadProgress>(delegate(FinancialReportLoadProgress value)
				{
					UpdateReportProgress(request, value);
				});
				if (reportStatus.Visible)
				{
					SetReportStatus("جار\u064d إعادة تحميل التقرير." + PriorResultMessage(), error: false);
				}
				PreparedReport prepared = await FinancialReportDataLoader.RunAsync("المركز المالي", delegate(FinancialReportReadSession session)
				{
					CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
					CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
					try
					{
						Thread.CurrentThread.CurrentCulture = culture;
						Thread.CurrentThread.CurrentUICulture = uiCulture;
						DataTable table2;
						if (copy == null)
						{
							table2 = BuildReport(session, level, dateFilter);
						}
						else
						{
							ApplyValues(session, copy, dateFilter);
							table2 = copy;
						}
						return new PreparedReport
						{
							Table = table2,
							ReadCommands = session.CommandCount
						};
					}
					finally
					{
						Thread.CurrentThread.CurrentCulture = currentCulture;
						Thread.CurrentThread.CurrentUICulture = currentUICulture;
					}
				}, request.Token, progress);
				if (reportClosing || base.IsDisposed || base.Disposing || formCancellation.IsCancellationRequested)
				{
					prepared.Dispose();
					return;
				}
				request.Token.ThrowIfCancellationRequested();
				DataTable table = prepared.Table;
				if (table != null)
				{
					if (table.Columns.Count != 5 || table.Rows.Count == 0 || (copy == null && table.Rows[table.Rows.Count - 1][4].ToString() != "15"))
					{
						throw new InvalidOperationException("لم تكتمل بيانات المركز المالي.");
					}
					PublishReport(table);
					lastReportReadCommands = prepared.ReadCommands;
				}
				SetReportStatus(null, error: false);
			}
			catch (Exception ex)
			{
				Exception error = ex;
				if (!reportClosing && !base.IsDisposed && !base.Disposing && !formCancellation.IsCancellationRequested)
				{
					RestoreReportSnapshot(previous);
					if (request.IsCancellationRequested)
					{
						SetReportStatus("تم إيقاف تحميل التقرير." + PriorResultMessage(), error: false);
					}
					else if (error is FinancialReportLoadException)
					{
						SetReportStatus(error.Message + PriorResultMessage(), error: true);
					}
					else
					{
						SetReportStatus("تعذر إعداد تقرير المركز المالي." + PriorResultMessage(), error: true);
						genericError = error;
					}
				}
			}
			finally
			{
				if (reportCancellation == request)
				{
					reportCancellation = null;
				}
				request.Dispose();
				if (!reportClosing && !base.IsDisposed && !base.Disposing && !formCancellation.IsCancellationRequested)
				{
					SetReportBusy(busy: false);
				}
			}
			if (genericError != null && !reportClosing && !base.IsDisposed && !base.Disposing && !formCancellation.IsCancellationRequested)
			{
				MessageBox.Show(genericError.Message, "خطأ");
			}
		}

		private void DisposeReportResources()
		{
			reportClosing = true;
			if (!reportResourcesDisposed)
			{
				reportResourcesDisposed = true;
				formCancellation.Cancel();
				formCancellation.Dispose();
				reportBoldFont.Dispose();
				reportRegularFont.Dispose();
			}
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				DisposeReportResources();
			}
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
			this.dgv_currency = new System.Windows.Forms.DataGridView();
			this.button6 = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.dtp_selected = new System.Windows.Forms.DateTimePicker();
			this.ballon = new DevComponents.DotNetBar.BalloonTip();
			this.groupBox4 = new System.Windows.Forms.GroupBox();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.cmb_showType = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_level = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label7 = new System.Windows.Forms.Label();
			this.label11 = new System.Windows.Forms.Label();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).BeginInit();
			this.groupBox4.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
			dataGridViewCellStyle.NullValue = null;
			this.dgv_currency.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
			this.dgv_currency.BackgroundColor = Station_System.Properties.Settings.Default.backColor;
			this.dgv_currency.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle2.BackColor = System.Drawing.Color.LightSkyBlue;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle2.NullValue = null;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_currency.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
			this.dgv_currency.ColumnHeadersHeight = 33;
			dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle3.NullValue = null;
			dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dgv_currency.DefaultCellStyle = dataGridViewCellStyle3;
			this.dgv_currency.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgv_currency.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.dgv_currency.EnableHeadersVisualStyles = false;
			this.dgv_currency.Location = new System.Drawing.Point(405, 4);
			this.dgv_currency.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dgv_currency.Name = "dgv_currency";
			this.dgv_currency.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle4.BackColor = System.Drawing.Color.LightSkyBlue;
			dataGridViewCellStyle4.Font = new System.Drawing.Font("Tahoma", 8f);
			dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_currency.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
			this.dgv_currency.RowHeadersVisible = false;
			dataGridViewCellStyle5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle5.NullValue = null;
			this.dgv_currency.RowsDefaultCellStyle = dataGridViewCellStyle5;
			this.dgv_currency.Size = new System.Drawing.Size(1088, 483);
			this.dgv_currency.TabIndex = 212;
			this.button6.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button6.Image = Station_System.Properties.Resources.Print1;
			this.button6.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button6.Location = new System.Drawing.Point(131, 164);
			this.button6.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button6.Name = "button6";
			this.button6.Size = new System.Drawing.Size(122, 39);
			this.button6.TabIndex = 554;
			this.button6.Text = "طباعة الكل";
			this.button6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button6.UseVisualStyleBackColor = true;
			this.button6.Click += new System.EventHandler(button6_Click);
			this.button1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button1.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button1.Image = Station_System.Properties.Resources.Exit;
			this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button1.Location = new System.Drawing.Point(5, 164);
			this.button1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(111, 39);
			this.button1.TabIndex = 553;
			this.button1.Text = "خـــروج";
			this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			this.button2.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button2.Image = Station_System.Properties.Resources.Sync1;
			this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button2.Location = new System.Drawing.Point(267, 164);
			this.button2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(118, 39);
			this.button2.TabIndex = 11;
			this.button2.Text = "تحــــــــديث";
			this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(button2_Click);
			this.button2.KeyDown += new System.Windows.Forms.KeyEventHandler(dtp_selected_KeyDown);
			this.dtp_selected.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.dtp_selected.Location = new System.Drawing.Point(12, 19);
			this.dtp_selected.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dtp_selected.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_selected.Name = "dtp_selected";
			this.dtp_selected.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_selected.Size = new System.Drawing.Size(137, 24);
			this.dtp_selected.TabIndex = 99;
			this.dtp_selected.ValueChanged += new System.EventHandler(dtp_selected_ValueChanged);
			this.dtp_selected.KeyDown += new System.Windows.Forms.KeyEventHandler(dtp_selected_KeyDown);
			this.ballon.AutoCloseTimeOut = 15;
			this.ballon.CaptionImage = Station_System.Properties.Resources.Info;
			this.ballon.DefaultBalloonWidth = 60;
			this.ballon.MinimumBalloonWidth = 40;
			this.ballon.ShowAlways = true;
			this.ballon.ShowBalloonOnFocus = true;
			this.ballon.ShowCloseButton = false;
			this.groupBox4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.groupBox4.Controls.Add(this.button6);
			this.groupBox4.Controls.Add(this.groupBox3);
			this.groupBox4.Controls.Add(this.button1);
			this.groupBox4.Controls.Add(this.panelEx2);
			this.groupBox4.Controls.Add(this.button2);
			this.groupBox4.Location = new System.Drawing.Point(2, 3);
			this.groupBox4.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox4.Name = "groupBox4";
			this.groupBox4.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox4.Size = new System.Drawing.Size(398, 216);
			this.groupBox4.TabIndex = 267;
			this.groupBox4.TabStop = false;
			this.groupBox3.Controls.Add(this.cmb_showType);
			this.groupBox3.Controls.Add(this.cmb_level);
			this.groupBox3.Controls.Add(this.label7);
			this.groupBox3.Controls.Add(this.label11);
			this.groupBox3.Controls.Add(this.dtp_selected);
			this.groupBox3.Font = new System.Drawing.Font("Tahoma", 8f);
			this.groupBox3.Location = new System.Drawing.Point(5, 65);
			this.groupBox3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.groupBox3.Size = new System.Drawing.Size(380, 93);
			this.groupBox3.TabIndex = 0;
			this.groupBox3.TabStop = false;
			this.cmb_showType.DisplayMember = "Text";
			this.cmb_showType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_showType.FormattingEnabled = true;
			this.cmb_showType.ItemHeight = 19;
			this.cmb_showType.Location = new System.Drawing.Point(157, 20);
			this.cmb_showType.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.cmb_showType.Name = "cmb_showType";
			this.cmb_showType.Size = new System.Drawing.Size(160, 25);
			this.cmb_showType.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_showType.TabIndex = 1023;
			this.cmb_showType.KeyDown += new System.Windows.Forms.KeyEventHandler(dtp_selected_KeyDown);
			this.cmb_level.DisplayMember = "Text";
			this.cmb_level.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_level.FormattingEnabled = true;
			this.cmb_level.ItemHeight = 19;
			this.cmb_level.Location = new System.Drawing.Point(157, 49);
			this.cmb_level.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.cmb_level.Name = "cmb_level";
			this.cmb_level.Size = new System.Drawing.Size(160, 25);
			this.cmb_level.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_level.TabIndex = 1023;
			this.cmb_level.KeyDown += new System.Windows.Forms.KeyEventHandler(dtp_selected_KeyDown);
			this.label7.AutoSize = true;
			this.label7.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label7.ForeColor = System.Drawing.Color.Black;
			this.label7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label7.Location = new System.Drawing.Point(322, 53);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(30, 14);
			this.label7.TabIndex = 101;
			this.label7.Text = "الفئة";
			this.label7.Click += new System.EventHandler(label7_Click);
			this.label11.AutoSize = true;
			this.label11.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label11.ForeColor = System.Drawing.Color.Black;
			this.label11.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label11.Location = new System.Drawing.Point(323, 24);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(34, 14);
			this.label11.TabIndex = 101;
			this.label11.Text = "الفترة";
			this.panelEx2.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.panelEx2.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx2.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.panelEx2.Location = new System.Drawing.Point(2, 20);
			this.panelEx2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.panelEx2.Name = "panelEx2";
			this.panelEx2.Size = new System.Drawing.Size(394, 34);
			this.panelEx2.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx2.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.panelEx2.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx2.Style.BackgroundImage = Station_System.Properties.Resources.inner;
			this.panelEx2.Style.BackgroundImageAlpha = 30;
			this.panelEx2.Style.BackgroundImagePosition = DevComponents.DotNetBar.eBackgroundImagePosition.Tile;
			this.panelEx2.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx2.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx2.Style.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.panelEx2.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx2.Style.GradientAngle = 255;
			this.panelEx2.Style.UseMnemonic = false;
			this.panelEx2.TabIndex = 237;
			this.panelEx2.Text = "قـــــــــــــــائمة المــــــركز المـالـي";
			this.tableLayoutPanel1.ColumnCount = 2;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.Controls.Add(this.dgv_currency, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.groupBox4, 1, 0);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 1;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1496, 491);
			this.tableLayoutPanel1.TabIndex = 277;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = Station_System.Properties.Settings.Default.backColor;
			base.ClientSize = new System.Drawing.Size(1496, 491);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "frm_MoniesCenterMenu";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "قائمة المركز المالي";
			base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_MoniesCenterMenu_FormClosing);
			base.Load += new System.EventHandler(frm_MoniesCenterMenu_Load);
			((System.ComponentModel.ISupportInitialize)this.dgv_currency).EndInit();
			this.groupBox4.ResumeLayout(false);
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			this.tableLayoutPanel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
