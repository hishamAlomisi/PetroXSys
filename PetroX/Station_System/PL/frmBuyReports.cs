using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using Microsoft.Reporting.WinForms;
using Station_System.PL.stationSystem;
using Station_System.Properties;
using dataAcess;
using dataAcess.Reports;

namespace Station_System.PL
{
	public class frmBuyReports : dataAcess.BaseForm
	{
		private bool dragging;

		private int xOffset;

		private int yOffset;

		private cls_events cls_events = new cls_events();

		private string query = "";

		private string title = "";

		private ReportDataSource rs = new ReportDataSource();

		private IContainer components;

		private OpenFileDialog openFileDialog1;

		private ImageList imageList1;

		private SuperTabControlPanel superTabControlPanel1;

		private TableLayoutPanel tableLayoutPanel2;

		private Label label1;

		private Label label2;

		private DataGridViewX dgvMaterials;

		private SuperTabItem superTabItem1;

		private SuperTabControl superTabControl1;

		private SuperTabItem superTabItem4;

		private SuperTabItem superTabItem3;

		private SuperTabItem superTabItem2;

		private ButtonX btnClose;

		private ButtonX btnMaterialRef;

		private TableLayoutPanel tableLayoutPanel8;

		private PanelEx panelEx4;

		private ComboBoxEx cmbStorageAccount;

		private Label label19;

		private ComboBoxEx cmbSaleRptType;

		private ComboBoxEx cmbMaterialSale;

		private ComboBoxEx cmbShowType;

		private DateTimePicker dtpSale;

		private DateTimePicker dtpSale_2;

		private ButtonX buttonX1;

		private ButtonX buttonX2;

		private Label label3;

		private ComboBoxEx cmbMored;

		private CheckBox chekByBill;

		public frmBuyReports()
		{
			InitializeComponent();
			dataAcess.Presentation.BranchRecordScreen.ConfigureReport(this, getReport, dgvMaterials);
			layoutSettings.checkTableLay(this);
			DataTable dataSource = new DataTable
			{
				Columns = { "theValue", "theText" },
				Rows = 
				{
					new object[2] { "1", "تقرير اجمالي لحركة المشتريات" },
					new object[2] { "2", "تقرير تفصيلي لحركة المشتريات" }
				}
			};
			cmbSaleRptType.DataSource = dataSource;
			cmbSaleRptType.DisplayMember = "theText";
			cmbSaleRptType.ValueMember = "theValue";
			DataTable dataTable = new DataTable();
			dataTable = ReferenceData.Accounts("fatherNumber='1237' and accounttype='فرعي'");
			DataRow dataRow = dataTable.NewRow();
			dataRow[0] = "0";
			dataRow["accountName"] = "<كافة المخازن>";
			dataTable.Rows.InsertAt(dataRow, 0);
			cmbStorageAccount.DataSource = dataTable;
			cmbStorageAccount.DisplayMember = "accountName";
			cmbStorageAccount.ValueMember = "id";
			DataTable dataTable2 = new DataTable();
			dataTable2 = ReferenceData.Read(ReferenceKind.Materials, "select * from tblMaterials");
			DataRow dataRow2 = dataTable2.NewRow();
			dataRow2[0] = "0";
			dataRow2[1] = "<كافة المواد>";
			dataTable2.Rows.InsertAt(dataRow2, 0);
			cmbMaterialSale.DataSource = dataTable2;
			cmbMaterialSale.DisplayMember = "materialName";
			cmbMaterialSale.ValueMember = "id";
			DataTable dataTable3 = new DataTable();
			dataTable3 = ReferenceData.Accounts("accounttype='فرعي' and accountNumber like '1238%'");
			DataRow dataRow3 = dataTable3.NewRow();
			dataRow3[0] = "0";
			dataRow3["accountName"] = "<كافة الموردين>";
			dataTable3.Rows.InsertAt(dataRow3, 0);
			cmbMored.DataSource = dataTable3;
			cmbMored.DisplayMember = "accountName";
			cmbMored.ValueMember = "id";
			DataTable dataSource2 = new DataTable
			{
				Columns = { "theValue", "theText" },
				Rows = 
				{
					new object[2] { "theDate<=", "حتى يوم" },
					new object[2] { "theDate=", "خلال يوم" },
					new object[2] { "between", "خلال الفترة من" },
					new object[2] { "month(theDate)=", "خلال شهر" },
					new object[2] { "year(theDate)=", "خلال سنة" }
				}
			};
			cmbShowType.DataSource = dataSource2;
			cmbShowType.DisplayMember = "theText";
			cmbShowType.ValueMember = "theValue";
		}

		private void buttonX4_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void panelEx1_MouseDown(object sender, MouseEventArgs e)
		{
			dragging = true;
			xOffset = Cursor.Position.X - base.Location.X;
			yOffset = Cursor.Position.Y - base.Location.Y;
		}

		private void panelEx1_MouseMove(object sender, MouseEventArgs e)
		{
			if (dragging)
			{
				base.Location = new Point(Cursor.Position.X - xOffset, Cursor.Position.Y - yOffset);
				Update();
			}
		}

		private void panelEx1_MouseUp(object sender, MouseEventArgs e)
		{
			dragging = false;
		}

		private void txtPrice_KeyPress(object sender, KeyPressEventArgs e)
		{
			cls_events.checkMumbers(sender, e);
		}

		private void cmbShowType_SelectedIndexChanged(object sender, EventArgs e)
		{
			ComboBoxEx comboBoxEx = (ComboBoxEx)sender;
			dtpSale.CustomFormat = "dd/MM/yyyy";
			dtpSale_2.CustomFormat = "dd/MM/yyyy";
			dtpSale_2.Visible = false;
			if (comboBoxEx.SelectedIndex >= 0 && comboBoxEx.SelectedValue.ToString() == "between")
			{
				dtpSale_2.Visible = true;
			}
		}

		private void btnClose_Click(object sender, EventArgs e)
		{
			Close();
		}

		private string getWhere()
		{
			string text = "";
			title = cmbShowType.Text;
			if (cmbShowType.SelectedValue.ToString() == "between")
			{
				text = text + " and convert(datetime,TheDate) between '" + dtpSale.Value.Date.ToString("M/d/yyyy") + "' and '" + dtpSale_2.Value.Date.ToString("M/d/yyyy") + "' ";
				title = title + " " + dtpSale.Value.Date.ToString("dd/MM/yyyy") + " الى " + dtpSale_2.Value.Date.ToString("dd/MM/yyyy");
			}
			else
			{
				text = text + " and " + cmbShowType.SelectedValue.ToString() + ((cmbShowType.SelectedIndex == 3) ? dtpSale.Value.Date.Month.ToString() : ((cmbShowType.SelectedIndex == 4) ? dtpSale.Value.Date.ToString("yyyy") : ("'" + dtpSale.Value.Date.ToString("M/d/yyyy") + "'")));
				title = title + " " + ((cmbShowType.SelectedIndex == 3) ? dtpSale.Value.Date.Month.ToString() : ((cmbShowType.SelectedIndex == 4) ? dtpSale.Value.Date.ToString("yyyy") : ("'" + dtpSale.Value.Date.ToString("dd/MM/yyyy") + "'")));
			}
			if (cmbStorageAccount.SelectedIndex > 0)
			{
				text = text + " and storageID=" + cmbStorageAccount.SelectedValue;
				title = title + " مخزون " + cmbStorageAccount.Text;
			}
			if (cmbMaterialSale.SelectedIndex > 0)
			{
				text = text + " and  materialID=" + cmbMaterialSale.SelectedValue;
				title = title + " مادة " + cmbMaterialSale.Text;
			}
			if (cmbMored.SelectedIndex > 0)
			{
				text = text + " and moredAccountID=" + cmbMored.SelectedValue;
				title = title + " المورد " + cmbMored.Text;
			}
			return text;
		}

		private void getReport()
		{
			using var branchScope = dataAcess.Presentation.BranchRecordScreen.Use(this);
			if (cmbSaleRptType.SelectedIndex < 0)
			{
				msg.warningMsg("يجب تحديد نوع التقرير");
				dataAcess.Presentation.NativeInputState.Focus(cmbSaleRptType);
				return;
			}
			string text = getWhere();
			dgvMaterials.DataSource = null;
			if (cmbSaleRptType.SelectedIndex == 0)
			{
				query = "select 0 AS [__PetroXSummary], materialName as [المادة], CONVERT(varchar(64), CAST(ABS(sum(quitity)) AS decimal(38,18))) as [اجمالي الكمية],'لتر' as [الوحدة], CONVERT(varchar(64), CAST(ABS(sum(quitity*price)) AS decimal(38,18))) as[اجمالي القيمة],currencyName as [العملة] \r\nfrom vewBuies where materialID>0 " + text + " group by materialName,currencyName\r\nUNION all\r\nselect 1 AS [__PetroXSummary], 'الاجمالي' as [المادة],'' as [اجمالي الكمية],'' as [الوحدة], CONVERT(varchar(64), CAST(ABS(sum(quitity*price)) AS decimal(38,18))) as[اجمالي القيمة],currencyName as [العملة] \r\nfrom vewBuies where materialID>0 " + text + " group by currencyName";
			}
			else if (cmbSaleRptType.SelectedIndex == 1)
			{
				if (chekByBill.Enabled && chekByBill.Checked)
				{
					query = "select * from (select 0 AS [__PetroXSummary], entryID as [رقم],moredName as[اسم المورد],materialName as [المادة],storageName as[المخزن], CONVERT(varchar(64), CAST(ABS(quitity) AS decimal(38,18))) as الكمية,'لتر' as [الوحدة],CONVERT(varchar(64), CAST(ABS(price) AS decimal(38,18))) as [سعر اللتر], CONVERT(varchar(64), CAST(ABS(quitity*price) AS decimal(38,18))) as [القيمة],currencyName as [العملة],case when payAmount<>(quitity*price) then 'آجل من حساب' else 'نقدا\u064b' end as [الدفع],driverName as [السائق],trakNumber as [رقم الناقلة],receiverName as [المستلم],convert(varchar,thedate,103) as [التاريخ],CONVERT(varchar(64), CAST(ABS(payAmount) AS decimal(38,18))) as [المدفوع],1 as det\r\nfrom vewBuies where materialID>0 " + text + "\r\nUNION all\r\nselect 1 AS [__PetroXSummary], entryID as [رقم],'اجمالي الفاتورة ' + convert(varchar, entryID) + ' بتاريخ ' + convert(varchar, thedate, 103) as[اسم المورد],'اجمالي' as [المادة],'' as[المخزن], '' as الكمية,'' as [الوحدة],'' as [سعر اللتر], CONVERT(varchar(64), CAST(sum(quitity * price) AS decimal(38,18))) as [القيمة],currencyName as [العملة],case when sum(payAmount) <> sum(quitity * price) then 'آجل من حساب' else 'نقدا\u064b' end as [الدفع], '' as [السائق], '' as [رقم الناقلة], '' as [المستلم], convert(varchar, thedate, 103) as [التاريخ], CONVERT(varchar(64), CAST(sum(payAmount) AS decimal(38,18))) as [المدفوع], 2 as det\r\n           from vewBuies where materialID > 0 " + text + " group by currencyName, entryID, thedate) as details\r\nUNION all\r\nselect 1 AS [__PetroXSummary], max(entryID) + 1 as [رقم], 'الاجمالي' as[اسم المورد], 'الاجمالي' as [المادة], '' as[المخزن], '' as الكمية, '' as [الوحدة], '' as [سعر اللتر], CONVERT(varchar(64), CAST(sum(quitity * price) AS decimal(38,18))) as [القيمة], currencyName as [العملة], '' as [الدفع], '' as [السائق], '' as [رقم الناقلة], '' as [المستلم], '' as [التاريخ], CONVERT(varchar(64), CAST(sum(payAmount) AS decimal(38,18))) as [المدفوع], 3 as det\r\nfrom vewBuies where materialID > 0 " + text + " group by currencyName\r\norder by[رقم], det";
				}
				else
				{
					query = "select * from (select 0 AS [__PetroXSummary], entryID as [رقم],moredName as[اسم المورد],materialName as [المادة],storageName as[المخزن], CONVERT(varchar(64), CAST(ABS(quitity) AS decimal(38,18))) as الكمية,'لتر' as [الوحدة],CONVERT(varchar(64), CAST(ABS(price) AS decimal(38,18))) as [سعر اللتر], CONVERT(varchar(64), CAST(ABS(quitity*price) AS decimal(38,18))) as [القيمة],currencyName as [العملة],case when payAmount<>(quitity*price) then 'آجل من حساب' else 'نقدا\u064b' end as [الدفع],driverName as [السائق],trakNumber as [رقم الناقلة],receiverName as [المستلم],convert(varchar,thedate,103) as [التاريخ],CONVERT(varchar(64), CAST(ABS(payAmount) AS decimal(38,18))) as [المدفوع],1 as det\r\nfrom vewBuies where materialID>0 " + text + "\r\nUNION all\r\nselect 1 AS [__PetroXSummary], max(entryID) + 1 as [رقم], 'الاجمالي' as[اسم المورد], 'الاجمالي' as [المادة], '' as[المخزن], '' as الكمية, '' as [الوحدة], '' as [سعر اللتر], CONVERT(varchar(64), CAST(sum(quitity * price) AS decimal(38,18))) as [القيمة], currencyName as [العملة], '' as [الدفع], '' as [السائق], '' as [رقم الناقلة], '' as [المستلم], '' as [التاريخ], CONVERT(varchar(64), CAST(sum(payAmount) AS decimal(38,18))) as [المدفوع], 3 as det\r\nfrom vewBuies where materialID > 0 " + text + " group by currencyName) as details\r\norder by[رقم], det";
				}
			}
			dgvMaterials.DataSource = dataAcess.Presentation.GridSummaryRows.Extract(Requests.getData(query));
			if (dgvMaterials.Columns.Contains("det"))
			{
				dgvMaterials.Columns["det"].Visible = false;
			}
			if (dgvMaterials.Columns.Contains("اسم المورد"))
			{
				dgvMaterials.Columns["اسم المورد"].Width = 250;
			}
			if (dgvMaterials.Columns.Contains("المادة") && dgvMaterials.Rows.Count > 1)
			{
				(from DataGridViewRow row in dgvMaterials.Rows
					where row.Cells["المادة"].FormattedValue != null && row.Cells["المادة"].FormattedValue.ToString().Contains("اجمالي") && row.Cells["المادة"].FormattedValue.ToString() != "الاجمالي"
					select row.DefaultCellStyle.BackColor = Color.Lavender).Count();
				(from DataGridViewRow row in dgvMaterials.Rows
					where row.Cells["المادة"].FormattedValue != null && row.Cells["المادة"].FormattedValue.ToString().Contains("اجمالي")
					select row.DefaultCellStyle.Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold, GraphicsUnit.Point, 0)).Count();
				(from DataGridViewRow row in dgvMaterials.Rows
					where row.Cells["المادة"].FormattedValue != null && row.Cells["المادة"].FormattedValue.ToString() == "الاجمالي"
					select row.DefaultCellStyle.BackColor = SystemColors.MenuBar).Count();
			}
		}

		private void btnMaterialRef_Click(object sender, EventArgs e)
		{
			getReport();
		}

		private string getCellValue(DataGridViewCell cell)
		{
			if (cell.FormattedValue == null)
			{
				return "";
			}
			return cell.FormattedValue.ToString();
		}

		private void print(int type)
		{
			if (dgvMaterials.Rows.Count <= 1)
			{
				return;
			}
			int cellCount = dgvMaterials.GetCellCount(DataGridViewElementStates.Selected);
			ListBox listBox = new ListBox();
			int num = 0;
			int num2;
			if (cellCount <= 0 || type <= 0)
			{
				num2 = dgvMaterials.Rows.Count - 1;
			}
			else
			{
				for (int num3 = cellCount - 1; num3 >= 0; num3--)
				{
					for (int i = 0; i < listBox.Items.Count; i++)
					{
						if (listBox.Items[i].Equals(dgvMaterials.SelectedCells[num3].RowIndex.ToString()))
						{
							num++;
						}
					}
					if (num <= 0)
					{
						listBox.Items.Add(dgvMaterials.SelectedCells[num3].RowIndex.ToString());
					}
					else
					{
						num = 0;
					}
				}
				num2 = listBox.Items.Count;
			}
			List<printModel> list = new List<printModel>();
			if (dgvMaterials.Columns.Count == 16)
			{
				for (int j = 0; j < num2; j++)
				{
					int index = ((cellCount <= 0 || type <= 0) ? j : Convert.ToInt32(listBox.Items[j]));
					list.Add(new printModel
					{
						param0 = getCellValue(dgvMaterials.Rows[index].Cells[0]),
						param1 = getCellValue(dgvMaterials.Rows[index].Cells[1]),
						param2 = getCellValue(dgvMaterials.Rows[index].Cells[2]),
						param3 = getCellValue(dgvMaterials.Rows[index].Cells[3]),
						param4 = getCellValue(dgvMaterials.Rows[index].Cells[4]),
						param5 = getCellValue(dgvMaterials.Rows[index].Cells[5]),
						param6 = getCellValue(dgvMaterials.Rows[index].Cells[6]),
						param7 = getCellValue(dgvMaterials.Rows[index].Cells[7]),
						param8 = getCellValue(dgvMaterials.Rows[index].Cells[8]),
						param9 = getCellValue(dgvMaterials.Rows[index].Cells[9]),
						param10 = getCellValue(dgvMaterials.Rows[index].Cells[10]),
						param11 = getCellValue(dgvMaterials.Rows[index].Cells[11]),
						param12 = getCellValue(dgvMaterials.Rows[index].Cells[12])
					});
				}
			}
			else if (dgvMaterials.Columns.Count == 5)
			{
				for (int k = 0; k < num2; k++)
				{
					int index2 = ((cellCount <= 0 || type <= 0) ? k : Convert.ToInt32(listBox.Items[k]));
					list.Add(new printModel
					{
						param2 = getCellValue(dgvMaterials.Rows[index2].Cells[0]),
						param1 = getCellValue(dgvMaterials.Rows[index2].Cells[1]),
						param0 = getCellValue(dgvMaterials.Rows[index2].Cells[2]),
						param3 = getCellValue(dgvMaterials.Rows[index2].Cells[3]),
						param4 = getCellValue(dgvMaterials.Rows[index2].Cells[4])
					});
				}
			}
			rs.Value = list;
			rs.Name = "DataSet1";
			frmShowReport frmShowReport = new frmShowReport(cmbSaleRptType.Text + " " + title, new ReportParameter[1]
			{
				new ReportParameter("userName", clsSettings.userName)
			});
			frmShowReport.reportViewer1.LocalReport.DataSources.Clear();
			frmShowReport.reportViewer1.LocalReport.DataSources.Add(rs);
			if (dgvMaterials.Columns.Count == 16)
			{
				frmShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = "Station_System.PL.stationSystem.reports.buyDetailsRpt.rdlc";
			}
			else if (dgvMaterials.Columns.Count == 5)
			{
				frmShowReport.reportViewer1.LocalReport.ReportEmbeddedResource = "Station_System.PL.stationSystem.reports.buyDetailsRpt1.rdlc";
			}
			frmShowReport.reportViewer1.LocalReport.Refresh();
			frmShowReport.Show();
		}

		private void buttonX2_Click(object sender, EventArgs e)
		{
			int cellCount = dgvMaterials.GetCellCount(DataGridViewElementStates.Selected);
			if (dgvMaterials.Rows.Count > 1 && cellCount > 0 && !dgvMaterials.CurrentRow.Index.Equals(dgvMaterials.Rows.Count - 1))
			{
				print(1);
			}
		}

		private void frmBuyReports_Load(object sender, EventArgs e)
		{
			applayPermissions.getFormPermission(this);
		}

		private void cmbSaleRptType_SelectedIndexChanged(object sender, EventArgs e)
		{
			chekByBill.Enabled = cmbSaleRptType.SelectedIndex == 1;
		}

		private void buttonX1_Click(object sender, EventArgs e)
		{
			print(0);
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Station_System.PL.frmBuyReports));
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			this.imageList1 = new System.Windows.Forms.ImageList(this.components);
			this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
			this.superTabControlPanel1 = new DevComponents.DotNetBar.SuperTabControlPanel();
			this.tableLayoutPanel8 = new System.Windows.Forms.TableLayoutPanel();
			this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
			this.panelEx4 = new DevComponents.DotNetBar.PanelEx();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.btnClose = new DevComponents.DotNetBar.ButtonX();
			this.btnMaterialRef = new DevComponents.DotNetBar.ButtonX();
			this.cmbStorageAccount = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label19 = new System.Windows.Forms.Label();
			this.cmbSaleRptType = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmbMaterialSale = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmbShowType = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.dtpSale = new System.Windows.Forms.DateTimePicker();
			this.dtpSale_2 = new System.Windows.Forms.DateTimePicker();
			this.buttonX1 = new DevComponents.DotNetBar.ButtonX();
			this.buttonX2 = new DevComponents.DotNetBar.ButtonX();
			this.label3 = new System.Windows.Forms.Label();
			this.cmbMored = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.dgvMaterials = new DevComponents.DotNetBar.Controls.DataGridViewX();
			this.superTabItem1 = new DevComponents.DotNetBar.SuperTabItem();
			this.superTabControl1 = new DevComponents.DotNetBar.SuperTabControl();
			this.superTabItem3 = new DevComponents.DotNetBar.SuperTabItem();
			this.superTabItem2 = new DevComponents.DotNetBar.SuperTabItem();
			this.superTabItem4 = new DevComponents.DotNetBar.SuperTabItem();
			this.chekByBill = new System.Windows.Forms.CheckBox();
			this.superTabControlPanel1.SuspendLayout();
			this.tableLayoutPanel8.SuspendLayout();
			this.tableLayoutPanel2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dgvMaterials).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.superTabControl1).BeginInit();
			this.superTabControl1.SuspendLayout();
			base.SuspendLayout();
			this.imageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("imageList1.ImageStream");
			this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
			this.imageList1.Images.SetKeyName(0, "floder.png");
			this.imageList1.Images.SetKeyName(1, "account.png");
			this.openFileDialog1.FileName = "openFileDialog1";
			this.superTabControlPanel1.Controls.Add(this.tableLayoutPanel8);
			this.superTabControlPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.superTabControlPanel1.Location = new System.Drawing.Point(0, 30);
			this.superTabControlPanel1.Name = "superTabControlPanel1";
			this.superTabControlPanel1.Size = new System.Drawing.Size(1174, 705);
			this.superTabControlPanel1.TabIndex = 1;
			this.superTabControlPanel1.TabItem = this.superTabItem1;
			this.tableLayoutPanel8.ColumnCount = 1;
			this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel8.Controls.Add(this.tableLayoutPanel2, 0, 0);
			this.tableLayoutPanel8.Controls.Add(this.dgvMaterials, 0, 1);
			this.tableLayoutPanel8.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel8.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel8.Name = "tableLayoutPanel8";
			this.tableLayoutPanel8.RowCount = 2;
			this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel8.Size = new System.Drawing.Size(1174, 705);
			this.tableLayoutPanel8.TabIndex = 1035;
			this.tableLayoutPanel2.BackColor = System.Drawing.Color.Transparent;
			this.tableLayoutPanel2.ColumnCount = 5;
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel2.Controls.Add(this.panelEx4, 0, 0);
			this.tableLayoutPanel2.Controls.Add(this.label1, 0, 1);
			this.tableLayoutPanel2.Controls.Add(this.label2, 0, 2);
			this.tableLayoutPanel2.Controls.Add(this.btnClose, 3, 7);
			this.tableLayoutPanel2.Controls.Add(this.btnMaterialRef, 1, 6);
			this.tableLayoutPanel2.Controls.Add(this.cmbStorageAccount, 1, 3);
			this.tableLayoutPanel2.Controls.Add(this.label19, 0, 3);
			this.tableLayoutPanel2.Controls.Add(this.cmbSaleRptType, 1, 1);
			this.tableLayoutPanel2.Controls.Add(this.cmbMaterialSale, 1, 2);
			this.tableLayoutPanel2.Controls.Add(this.cmbShowType, 2, 2);
			this.tableLayoutPanel2.Controls.Add(this.dtpSale, 3, 2);
			this.tableLayoutPanel2.Controls.Add(this.dtpSale_2, 3, 3);
			this.tableLayoutPanel2.Controls.Add(this.buttonX1, 1, 7);
			this.tableLayoutPanel2.Controls.Add(this.buttonX2, 2, 7);
			this.tableLayoutPanel2.Controls.Add(this.label3, 0, 4);
			this.tableLayoutPanel2.Controls.Add(this.cmbMored, 1, 4);
			this.tableLayoutPanel2.Controls.Add(this.chekByBill, 3, 4);
			this.tableLayoutPanel2.Location = new System.Drawing.Point(555, 3);
			this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(10, 3, 10, 3);
			this.tableLayoutPanel2.Name = "tableLayoutPanel2";
			this.tableLayoutPanel2.RowCount = 8;
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel2.Size = new System.Drawing.Size(609, 238);
			this.tableLayoutPanel2.TabIndex = 0;
			this.panelEx4.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx4.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.tableLayoutPanel2.SetColumnSpan(this.panelEx4, 4);
			this.panelEx4.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx4.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelEx4.Font = new System.Drawing.Font("Tahoma", 9f);
			this.panelEx4.Location = new System.Drawing.Point(101, 0);
			this.panelEx4.Margin = new System.Windows.Forms.Padding(0);
			this.panelEx4.Name = "panelEx4";
			this.panelEx4.Size = new System.Drawing.Size(508, 40);
			this.panelEx4.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx4.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.panelEx4.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx4.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx4.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx4.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx4.Style.GradientAngle = 90;
			this.panelEx4.TabIndex = 1035;
			this.panelEx4.Text = "تقرير حركة المشتريات";
			this.label1.AutoSize = true;
			this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label1.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new System.Drawing.Point(526, 40);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(80, 25);
			this.label1.TabIndex = 17;
			this.label1.Text = "نوع التقرير";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label2.AutoSize = true;
			this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label2.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new System.Drawing.Point(526, 65);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(80, 25);
			this.label2.TabIndex = 17;
			this.label2.Text = "المادة";
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btnClose.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnClose.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.btnClose.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnClose.Image = (System.Drawing.Image)resources.GetObject("btnClose.Image");
			this.btnClose.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnClose.ImageTextSpacing = 5;
			this.btnClose.Location = new System.Drawing.Point(103, 201);
			this.btnClose.Margin = new System.Windows.Forms.Padding(1, 3, 2, 3);
			this.btnClose.Name = "btnClose";
			this.btnClose.Size = new System.Drawing.Size(162, 34);
			this.btnClose.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnClose.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnClose.TabIndex = 7;
			this.btnClose.Text = "خــــروج";
			this.btnClose.Click += new System.EventHandler(btnClose_Click);
			this.btnMaterialRef.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.btnMaterialRef.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.tableLayoutPanel2.SetColumnSpan(this.btnMaterialRef, 3);
			this.btnMaterialRef.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnMaterialRef.Image = (System.Drawing.Image)resources.GetObject("btnMaterialRef.Image");
			this.btnMaterialRef.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.btnMaterialRef.ImageTextSpacing = 5;
			this.btnMaterialRef.Location = new System.Drawing.Point(102, 161);
			this.btnMaterialRef.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.btnMaterialRef.Name = "btnMaterialRef";
			this.btnMaterialRef.Size = new System.Drawing.Size(420, 34);
			this.btnMaterialRef.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.btnMaterialRef.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.btnMaterialRef.TabIndex = 6;
			this.btnMaterialRef.Text = "تحديث";
			this.btnMaterialRef.Click += new System.EventHandler(btnMaterialRef_Click);
			this.tableLayoutPanel2.SetColumnSpan(this.cmbStorageAccount, 2);
			this.cmbStorageAccount.DisplayMember = "Text";
			this.cmbStorageAccount.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbStorageAccount.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbStorageAccount.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbStorageAccount.FormattingEnabled = true;
			this.cmbStorageAccount.ItemHeight = 18;
			this.cmbStorageAccount.Location = new System.Drawing.Point(269, 90);
			this.cmbStorageAccount.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.cmbStorageAccount.Name = "cmbStorageAccount";
			this.cmbStorageAccount.Size = new System.Drawing.Size(251, 24);
			this.cmbStorageAccount.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbStorageAccount.TabIndex = 1036;
			this.label19.AutoSize = true;
			this.label19.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label19.Location = new System.Drawing.Point(526, 90);
			this.label19.Name = "label19";
			this.label19.Size = new System.Drawing.Size(80, 15);
			this.label19.TabIndex = 17;
			this.label19.Text = "حساب المخزون";
			this.label19.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.tableLayoutPanel2.SetColumnSpan(this.cmbSaleRptType, 3);
			this.cmbSaleRptType.DisplayMember = "Text";
			this.cmbSaleRptType.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbSaleRptType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbSaleRptType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbSaleRptType.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbSaleRptType.FormattingEnabled = true;
			this.cmbSaleRptType.ItemHeight = 18;
			this.cmbSaleRptType.Location = new System.Drawing.Point(104, 40);
			this.cmbSaleRptType.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.cmbSaleRptType.Name = "cmbSaleRptType";
			this.cmbSaleRptType.Size = new System.Drawing.Size(416, 24);
			this.cmbSaleRptType.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbSaleRptType.TabIndex = 1036;
			this.cmbSaleRptType.SelectedIndexChanged += new System.EventHandler(cmbSaleRptType_SelectedIndexChanged);
			this.cmbMaterialSale.DisplayMember = "Text";
			this.cmbMaterialSale.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbMaterialSale.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbMaterialSale.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbMaterialSale.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbMaterialSale.FormattingEnabled = true;
			this.cmbMaterialSale.ItemHeight = 18;
			this.cmbMaterialSale.Location = new System.Drawing.Point(395, 65);
			this.cmbMaterialSale.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.cmbMaterialSale.Name = "cmbMaterialSale";
			this.cmbMaterialSale.Size = new System.Drawing.Size(125, 24);
			this.cmbMaterialSale.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbMaterialSale.TabIndex = 1036;
			this.cmbShowType.DisplayMember = "Text";
			this.cmbShowType.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbShowType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbShowType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbShowType.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbShowType.FormattingEnabled = true;
			this.cmbShowType.ItemHeight = 18;
			this.cmbShowType.Location = new System.Drawing.Point(269, 65);
			this.cmbShowType.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.cmbShowType.Name = "cmbShowType";
			this.cmbShowType.Size = new System.Drawing.Size(120, 24);
			this.cmbShowType.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbShowType.TabIndex = 1036;
			this.cmbShowType.SelectedIndexChanged += new System.EventHandler(cmbShowType_SelectedIndexChanged);
			this.dtpSale.CustomFormat = "dd/MM/yyyy";
			this.dtpSale.Dock = System.Windows.Forms.DockStyle.Top;
			this.dtpSale.Font = new System.Drawing.Font("Segoe UI", 8.5f);
			this.dtpSale.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpSale.Location = new System.Drawing.Point(104, 65);
			this.dtpSale.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.dtpSale.Name = "dtpSale";
			this.dtpSale.RightToLeftLayout = true;
			this.dtpSale.Size = new System.Drawing.Size(159, 23);
			this.dtpSale.TabIndex = 1037;
			this.dtpSale_2.CustomFormat = "dd/MM/yyyy";
			this.dtpSale_2.Dock = System.Windows.Forms.DockStyle.Top;
			this.dtpSale_2.Font = new System.Drawing.Font("Segoe UI", 8.5f);
			this.dtpSale_2.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpSale_2.Location = new System.Drawing.Point(104, 90);
			this.dtpSale_2.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.dtpSale_2.Name = "dtpSale_2";
			this.dtpSale_2.RightToLeftLayout = true;
			this.dtpSale_2.Size = new System.Drawing.Size(159, 23);
			this.dtpSale_2.TabIndex = 1037;
			this.dtpSale_2.Visible = false;
			this.buttonX1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX1.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.buttonX1.Image = Station_System.Properties.Resources.printer;
			this.buttonX1.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX1.ImageTextSpacing = 5;
			this.buttonX1.Location = new System.Drawing.Point(393, 201);
			this.buttonX1.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.buttonX1.Name = "buttonX1";
			this.buttonX1.Size = new System.Drawing.Size(129, 34);
			this.buttonX1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX1.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX1.TabIndex = 1038;
			this.buttonX1.Text = "طباعة الكل";
			this.buttonX1.Click += new System.EventHandler(buttonX1_Click);
			this.buttonX2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
			this.buttonX2.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
			this.buttonX2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.buttonX2.Image = Station_System.Properties.Resources.printer;
			this.buttonX2.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
			this.buttonX2.ImageTextSpacing = 5;
			this.buttonX2.Location = new System.Drawing.Point(267, 201);
			this.buttonX2.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
			this.buttonX2.Name = "buttonX2";
			this.buttonX2.Size = new System.Drawing.Size(124, 34);
			this.buttonX2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.buttonX2.SymbolColor = System.Drawing.Color.DeepSkyBlue;
			this.buttonX2.TabIndex = 1038;
			this.buttonX2.Text = "طباعة المحدد";
			this.buttonX2.Click += new System.EventHandler(buttonX2_Click);
			this.label3.AutoSize = true;
			this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label3.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new System.Drawing.Point(526, 115);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(80, 25);
			this.label3.TabIndex = 17;
			this.label3.Text = "حسب المورد";
			this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.tableLayoutPanel2.SetColumnSpan(this.cmbMored, 2);
			this.cmbMored.DisplayMember = "Text";
			this.cmbMored.Dock = System.Windows.Forms.DockStyle.Top;
			this.cmbMored.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbMored.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.cmbMored.FormattingEnabled = true;
			this.cmbMored.ItemHeight = 18;
			this.cmbMored.Location = new System.Drawing.Point(269, 115);
			this.cmbMored.Margin = new System.Windows.Forms.Padding(3, 0, 3, 1);
			this.cmbMored.Name = "cmbMored";
			this.cmbMored.Size = new System.Drawing.Size(251, 24);
			this.cmbMored.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmbMored.TabIndex = 1036;
			this.dgvMaterials.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
			this.dgvMaterials.BackgroundColor = System.Drawing.Color.White;
			this.dgvMaterials.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
			dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle.Padding = new System.Windows.Forms.Padding(0, 1, 0, 1);
			dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgvMaterials.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
			this.dgvMaterials.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(0, 1, 0, 1);
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgvMaterials.DefaultCellStyle = dataGridViewCellStyle2;
			this.dgvMaterials.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvMaterials.GridColor = System.Drawing.Color.FromArgb(208, 215, 229);
			this.dgvMaterials.Location = new System.Drawing.Point(3, 244);
			this.dgvMaterials.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
			this.dgvMaterials.Name = "dgvMaterials";
			this.dgvMaterials.Size = new System.Drawing.Size(1168, 458);
			this.dgvMaterials.TabIndex = 15;
			this.superTabItem1.AttachedControl = this.superTabControlPanel1;
			this.superTabItem1.GlobalItem = false;
			this.superTabItem1.Name = "superTabItem1";
			this.superTabItem1.Text = "تقرير حركة المشتريات";
			this.superTabControl1.ControlBox.CloseBox.Name = "";
			this.superTabControl1.ControlBox.MenuBox.Name = "";
			this.superTabControl1.ControlBox.Name = "";
			this.superTabControl1.ControlBox.SubItems.AddRange(new DevComponents.DotNetBar.BaseItem[2]
			{
				this.superTabControl1.ControlBox.CloseBox,
				this.superTabControl1.ControlBox.MenuBox
			});
			this.superTabControl1.Controls.Add(this.superTabControlPanel1);
			this.superTabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.superTabControl1.Location = new System.Drawing.Point(0, 0);
			this.superTabControl1.Name = "superTabControl1";
			this.superTabControl1.ReorderTabsEnabled = true;
			this.superTabControl1.SelectedTabFont = new System.Drawing.Font("Segoe UI Semibold", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.superTabControl1.SelectedTabIndex = 0;
			this.superTabControl1.Size = new System.Drawing.Size(1174, 735);
			this.superTabControl1.TabFont = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.superTabControl1.TabIndex = 1;
			this.superTabControl1.Tabs.AddRange(new DevComponents.DotNetBar.BaseItem[1] { this.superTabItem1 });
			this.superTabControl1.Text = "ربط العمال بالمضخات";
			this.superTabItem3.GlobalItem = false;
			this.superTabItem3.Name = "superTabItem3";
			this.superTabItem3.Text = "تقرير المخزون";
			this.superTabItem2.GlobalItem = false;
			this.superTabItem2.Name = "superTabItem2";
			this.superTabItem2.Text = "تقرير حركة المشتريات";
			this.superTabItem4.GlobalItem = false;
			this.superTabItem4.Name = "superTabItem4";
			this.superTabItem4.Text = "ربط العمال بالمضخات";
			this.chekByBill.AutoSize = true;
			this.chekByBill.Dock = System.Windows.Forms.DockStyle.Top;
			this.chekByBill.Enabled = false;
			this.chekByBill.Location = new System.Drawing.Point(104, 118);
			this.chekByBill.Name = "chekByBill";
			this.chekByBill.Size = new System.Drawing.Size(159, 17);
			this.chekByBill.TabIndex = 1039;
			this.chekByBill.Text = "تجميع بالفاتورة";
			this.chekByBill.UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new System.Drawing.Size(1174, 735);
			base.Controls.Add(this.superTabControl1);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmBuyReports";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
			base.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			base.Load += new System.EventHandler(frmBuyReports_Load);
			this.superTabControlPanel1.ResumeLayout(false);
			this.tableLayoutPanel8.ResumeLayout(false);
			this.tableLayoutPanel2.ResumeLayout(false);
			this.tableLayoutPanel2.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.dgvMaterials).EndInit();
			((System.ComponentModel.ISupportInitialize)this.superTabControl1).EndInit();
			this.superTabControl1.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
