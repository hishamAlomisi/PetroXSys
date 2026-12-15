using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Station_System.BL;
using Station_System.PL;
using dataAcess;
using dataAcess.Properties;

namespace Station_System.DAL
{
	internal class DataAccessLayer
	{
		public static DataTable dtCurrencies;

		private double madens;

		private CurrencyInfo s = new CurrencyInfo(CurrencyInfo.Currencies.SaudiArabia);

		public string ExchangeNameA = dataAcess.Properties.Settings.Default.arabicName;

		public string ExchangeNameE = dataAcess.Properties.Settings.Default.englishName;

		public string AddressA = dataAcess.Properties.Settings.Default.arabicAddress;

		public string AddressE = dataAcess.Properties.Settings.Default.englishAddress;

		public string Tell = dataAcess.Properties.Settings.Default.tell;

		private DataGridView dgv_currency = new DataGridView();

		private int number = 77528;

		private ContextMenuStrip m = new ContextMenuStrip();


		private DataTable dtResult = new DataTable();

		public ToolStripMenuItem update = new ToolStripMenuItem();

		public ToolStripMenuItem exchangeMoney = new ToolStripMenuItem();

		public ToolStripSeparator toolStripSeparator3 = new ToolStripSeparator();

		public int SelectedRowID;

		private double Amounts;

		private double Amounts2;

		public static void getSize(Form frm, int theW, int theH, Size theSize)
		{
			int width = frm_container.get_container.Size.Width;
			int height = frm_container.get_container.Size.Height;
			frm.Size = new Size(theW * width / 100, theH * height / 100);
		}

		public static void getSalseFrmSize(Form frm, Size theSize)
		{
			int width = frm_container.get_container.Size.Width;
			int height = frm_container.get_container.Size.Height;
			frm.Size = new Size(72 * width / 100, 82 * height / 100);
		}

		public static void getSalseFrmSize_Custom(Form frm, int Width, int Height)
		{
			frm.Size = new Size(82 * Width / 100, 92 * Height / 100);
		}

		public static void getSalseFrmSize2(Form frm)
		{
		}

		public string FormatNumber<T>(T number, int maxDecimals = 4)
		{
			return dataAcess.DisplayNumbers.Format(Convert.ToDecimal(number));
		}

		public DataAccessLayer(string ss)
		{
			try
			{
				dtCurrencies = new DataTable();
				menuDefult();
				dtCurrencies = ReferenceData.Read(ReferenceKind.Currencies, "select * from tblCurrencies");
				Program.TestConnection = 11;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public bool CheckNet()
		{
			int Description;
			return InternetGetConnectedState(out Description, 0);
		}

		public void ContextMenu(DataGridView dgv_currencys, int num, int x, int y)
		{
			number = num;
			dgv_currency = dgv_currencys;
			if (dgv_currency.GetCellCount(DataGridViewElementStates.Selected) > 0)
			{
				if (NativeGridCommands.AttachLegacy(dgv_currency,m)) return;
				m.Show(dgv_currency, new Point(x, y));
			}
		}

		public CurrencyInfo Currencys(string currencysName)
		{
			if (currencysName.Contains("دولار"))
			{
				s = new CurrencyInfo(CurrencyInfo.Currencies.USA);
			}
			else if (currencysName.Contains("سعودي"))
			{
				s = new CurrencyInfo(CurrencyInfo.Currencies.SaudiArabia);
			}
			else if (currencysName.Contains("يمني"))
			{
				s = new CurrencyInfo(CurrencyInfo.Currencies.yemen);
			}
			else if (currencysName.Contains("فضة"))
			{
				s = new CurrencyInfo(CurrencyInfo.Currencies.Silver);
			}
			else
			{
				s = new CurrencyInfo(CurrencyInfo.Currencies.Empty);
			}
			return s;
		}

		public DataTable getCurrencies()
		{
			return dtCurrencies;
		}

		public string insertAll_intoHistory(string docid, string optype, string doctype, string columnsName, string description, string descriptionNew, string thedate, string userid, string entryTime)
		{
			if (!BusinessDate.TryRead(thedate, out DateTime date))
				return "تاريخ سجل الحركة غير صالح.";
			return Requests.AddHistory(docid, optype, doctype, columnsName, description, descriptionNew, date, userid, entryTime);
		}

		[DllImport("wininet.dll")]
		private static extern bool InternetGetConnectedState(out int Description, int ReservedValue);

		public void menuDefult()
		{
			ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem();
			ToolStripMenuItem toolStripMenuItem2 = new ToolStripMenuItem();
			ToolStripSeparator toolStripSeparator = new ToolStripSeparator();
			ToolStripMenuItem toolStripMenuItem3 = new ToolStripMenuItem();
			ToolStripSeparator toolStripSeparator2 = new ToolStripSeparator();
			ToolStripMenuItem toolStripMenuItem4 = new ToolStripMenuItem();
			ToolStripMenuItem toolStripMenuItem5 = new ToolStripMenuItem();
			ToolStripMenuItem toolStripMenuItem6 = new ToolStripMenuItem();
			m.Font = new Font("Segoe UI", 9f);
			m.ImageScalingSize = new Size(22, 22);
			m.Items.AddRange(new ToolStripItem[11]
			{
				toolStripMenuItem, toolStripMenuItem2, toolStripSeparator, toolStripMenuItem3, toolStripSeparator2, toolStripMenuItem4, toolStripMenuItem5, toolStripMenuItem6, toolStripSeparator3, update,
				exchangeMoney
			});
			m.LayoutStyle = ToolStripLayoutStyle.Table;
			m.Name = "m";
			m.RenderMode = ToolStripRenderMode.System;
			m.RightToLeft = RightToLeft.Yes;
			m.Size = new Size(354, 166);
			toolStripMenuItem.Margin = new Padding(0, 2, 0, 0);
			toolStripMenuItem.Name = "copy";
			toolStripMenuItem.ShortcutKeyDisplayString = "Ctrl + C";
			toolStripMenuItem.ShortcutKeys = Keys.C | Keys.Control;
			toolStripMenuItem.Size = new Size(353, 28);
			toolStripMenuItem.Text = "نســــــخ";
			toolStripMenuItem.Click += selectcol;
			toolStripMenuItem2.Margin = new Padding(0, 2, 0, 0);
			toolStripMenuItem2.Name = "setcolor";
			toolStripMenuItem2.ShortcutKeyDisplayString = "Space  or  Ctrl+D";
			toolStripMenuItem2.Size = new Size(353, 28);
			toolStripMenuItem2.Text = "وضع علامة للصف";
			toolStripMenuItem2.Click += selectcol;
			toolStripSeparator.AutoSize = false;
			toolStripSeparator.Name = "toolStripSeparator1";
			toolStripSeparator.Size = new Size(350, 6);
			toolStripMenuItem3.Margin = new Padding(0, 2, 0, 0);
			toolStripMenuItem3.Name = "sum";
			toolStripMenuItem3.ShortcutKeyDisplayString = "Ctrl+S";
			toolStripMenuItem3.ShortcutKeys = Keys.S | Keys.Control;
			toolStripMenuItem3.Size = new Size(353, 28);
			toolStripMenuItem3.Text = "اجمالي المحــــــدد";
			toolStripMenuItem3.Click += selectcol;
			toolStripSeparator2.Name = "toolStripSeparator2";
			toolStripSeparator2.Size = new Size(350, 6);
			toolStripMenuItem4.Margin = new Padding(0, 2, 0, 0);
			toolStripMenuItem4.Name = "rowIndex";
			toolStripMenuItem4.Size = new Size(353, 28);
			toolStripMenuItem4.Text = "عرض رقم الصـــــف";
			toolStripMenuItem4.Click += selectcol;
			toolStripMenuItem5.Margin = new Padding(0, 2, 0, 0);
			toolStripMenuItem5.Name = "colIndex";
			toolStripMenuItem5.Size = new Size(353, 28);
			toolStripMenuItem5.Text = "عرض رقم العمــــود";
			toolStripMenuItem5.Click += selectcol;
			toolStripMenuItem6.Margin = new Padding(0, 2, 0, 0);
			toolStripMenuItem6.Name = "selectFullCol";
			toolStripMenuItem6.Size = new Size(353, 28);
			toolStripMenuItem.ShortcutKeyDisplayString = "Ctrl + A";
			toolStripMenuItem.ShortcutKeys = Keys.A | Keys.Control;
			toolStripMenuItem6.Text = "تحديد العمود بالكامل";
			toolStripMenuItem6.Click += selectcol;
			update.Margin = new Padding(0, 2, 0, 0);
			update.Name = "update";
			update.Size = new Size(353, 28);
			update.Text = "تعديل المستند";
			update.Click += selectcol;
			exchangeMoney.Margin = new Padding(0, 2, 0, 0);
			exchangeMoney.Name = "exchangeMoney";
			exchangeMoney.Size = new Size(353, 28);
			exchangeMoney.Text = "مصارفة المبلغ";
			exchangeMoney.Click += selectcol;
		}

		public DataTable select_dataSpacial(string storage_procedure, SqlParameter[] param)
		{
			DataTable dataTable = new DataTable();
			try
			{
				SqlConnection connection = new SqlConnection("Server=" + dataAcess.Properties.Settings.Default.server + ";database=master;Integrated Security=" + dataAcess.Properties.Settings.Default.databaseAuth);
				SqlCommand sqlCommand = new SqlCommand
				{
					CommandType = CommandType.StoredProcedure,
					CommandText = storage_procedure,
					Connection = connection
				};
				if (param != null)
				{
					sqlCommand.Parameters.AddRange(param);
				}
				new SqlDataAdapter(sqlCommand).Fill(dataTable);
			}
			catch (Exception ex)
			{
				dataTable.Columns.Add("err");
				dataTable.Columns.Add("err2");
				dataTable.Rows.Add();
				dataTable.Rows[0][0] = ex.Message;
				dataTable.Rows[0][1] = "err";
			}
			finally
			{
			}
			return dataTable;
		}

		private void selectcol(object sender, EventArgs e)
		{
			Amounts = 0.0;
			Amounts2 = 0.0;
			ToolStripMenuItem toolStripMenuItem = (ToolStripMenuItem)sender;
			if (toolStripMenuItem.Name == "sum")
			{
				sumCells(number, dgv_currency);
			}
			else if (toolStripMenuItem.Name == "colIndex")
			{
				MessageBox.Show(dgv_currency.CurrentCell.ColumnIndex.ToString(), "رقم العمود", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else if (toolStripMenuItem.Name == "rowIndex")
			{
				MessageBox.Show(dgv_currency.CurrentCell.RowIndex.ToString(), "رقم الصف", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else if (toolStripMenuItem.Name == "copy")
			{
				Clipboard.SetText(dgv_currency.CurrentCell.Value.ToString());
			}
			else if (toolStripMenuItem.Name == "setcolor")
			{
				if (dgv_currency.Rows[dgv_currency.CurrentCell.RowIndex].DefaultCellStyle.BackColor == Color.Yellow)
				{
					dgv_currency.Rows[dgv_currency.CurrentCell.RowIndex].DefaultCellStyle.BackColor = Color.White;
				}
				else
				{
					dgv_currency.Rows[dgv_currency.CurrentCell.RowIndex].DefaultCellStyle.BackColor = Color.Yellow;
				}
			}
			else if (toolStripMenuItem.Name == "selectFullCol")
			{
				for (int i = 0; i < dgv_currency.Rows.Count - 1; i++)
				{
					if (dgv_currency.Rows[i].DefaultCellStyle.BackColor != Color.LightSkyBlue && dgv_currency.Rows[i].DefaultCellStyle.BackColor != Color.Black)
					{
						dgv_currency.Rows[i].Cells[dgv_currency.CurrentCell.ColumnIndex].Selected = true;
					}
				}
			}
			else if (toolStripMenuItem.Name == "update")
			{
				openDocuments(dgv_currency, SelectedRowID);
			}
			else if (toolStripMenuItem.Name == "exchangeMoney")
			{
				int rowIndex = dgv_currency.CurrentCell.RowIndex;
				if (dgv_currency.Rows[SelectedRowID].Cells[0].FormattedValue.ToString().Trim() != string.Empty)
				{
					Amounts = double.Parse(dgv_currency.Rows[SelectedRowID].Cells[0].FormattedValue.ToString());
					if (!dataAcess.BranchPermissions.CheckOpen("frm_sell_currencies")) return;
					frm_sell_currencies frm_sell_currencies = new frm_sell_currencies(dgv_currency.Rows[SelectedRowID].Cells["العملة"].FormattedValue.ToString().Trim(), Amounts, dgv_currency.Rows[SelectedRowID].Cells[3].FormattedValue.ToString().Trim());
					frm_sell_currencies.StartPosition = FormStartPosition.CenterScreen;
					frm_sell_currencies.WindowState = FormWindowState.Normal;
					frm_sell_currencies.Size = new Size(frm_container.get_container.Size.Width - 10 * frm_container.get_container.Size.Width / 100, frm_container.get_container.Size.Height - 50);
					frm_sell_currencies.ShowDialog();
				}
				else if (dgv_currency.Rows[SelectedRowID].Cells[1].FormattedValue.ToString().Trim() != string.Empty)
				{
					Amounts2 = double.Parse(dgv_currency.Rows[SelectedRowID].Cells[1].FormattedValue.ToString());
					if (!dataAcess.BranchPermissions.CheckOpen("frm_buy_currencies")) return;
					frm_buy_currencies frm_buy_currencies = new frm_buy_currencies(dgv_currency.Rows[SelectedRowID].Cells["العملة"].FormattedValue.ToString().Trim(), Amounts2, dgv_currency.Rows[SelectedRowID].Cells[3].FormattedValue.ToString().Trim());
					frm_buy_currencies.StartPosition = FormStartPosition.CenterScreen;
					frm_buy_currencies.WindowState = FormWindowState.Normal;
					frm_buy_currencies.Size = new Size(frm_container.get_container.Size.Width - 10 * frm_container.get_container.Size.Width / 100, frm_container.get_container.Size.Height - 50);
					frm_buy_currencies.ShowDialog();
				}
			}
		}

		public string ExecuteCommandCustom(string query, ReferenceKind? updatedReference = null)
		{
			string text = Requests.setDataWithTransaction(query);
			if (!(text.ToLower() == "ok"))
			{
				return text;
			}
			else if (updatedReference.HasValue) ReferenceData.Invalidate(updatedReference.Value);
			return "1";
		}

		public string ExecuteCommandWithoutTransaction(string query)
		{
			string text = Requests.SetData(query);
			if (!(text.ToLower() == "ok"))
			{
				return text;
			}
			return "1";
		}

		public void openDocuments(DataGridView dgv_currency1, int SelectedRowID1)
		{
			if (SelectedRowID1 < 0 || SelectedRowID1 >= dgv_currency1.Rows.Count) return;
			if (dataAcess.Presentation.StatementDocuments.OpenRequested != null &&
				dataAcess.Presentation.StatementDocuments.FromRow(dgv_currency1.Rows[SelectedRowID1]) != null)
			{
				if (!dataAcess.Presentation.StatementDocuments.Open(dgv_currency1.Rows[SelectedRowID1]))
					dataAcess.msg.errorMsg("تعذر فتح المستند المحدد. تحقق من نوع المستند وصلاحية عرضه.");
				return;
			}
			if (!dgv_currency1.Columns.Contains("المستند"))
			{
				return;
			}
			Form form = new Form();
			if (dgv_currency1.Rows[SelectedRowID1].Cells["المستند"].FormattedValue.ToString().Trim() == "بيع عملة")
			{
				if (!dataAcess.BranchPermissions.CheckOpen("frm_sell_currencies")) return;
				form = new frm_sell_currencies(dgv_currency1.Rows[SelectedRowID1].Cells["رقمه"].FormattedValue.ToString().Trim());
			}
			else if (dgv_currency1.Rows[SelectedRowID1].Cells["المستند"].FormattedValue.ToString().Trim() == "قيد بسيط")
			{
				if (!dataAcess.BranchPermissions.CheckOpen("frm_SimpleTies")) return;
				form = new frm_SimpleTies(dgv_currency1.Rows[SelectedRowID1].Cells["رقمه"].FormattedValue.ToString().Trim());
			}
			else if (dgv_currency1.Rows[SelectedRowID1].Cells["المستند"].FormattedValue.ToString().Trim() == "قبض عملاء")
			{
				if (!dataAcess.BranchPermissions.CheckOpen("frm_RecivingFound")) return;
				form = new frm_RecivingFound(dgv_currency1.Rows[SelectedRowID1].Cells["رقمه"].FormattedValue.ToString().Trim());
			}
			else if (dgv_currency1.Rows[SelectedRowID1].Cells["المستند"].FormattedValue.ToString().Trim() == "صرف عملاء")
			{
				if (!dataAcess.BranchPermissions.CheckOpen("frm_SpeandingFound")) return;
				form = new frm_SpeandingFound(dgv_currency1.Rows[SelectedRowID1].Cells["رقمه"].FormattedValue.ToString().Trim());
			}
			else
			{
				if (!(dgv_currency1.Rows[SelectedRowID1].Cells["المستند"].FormattedValue.ToString().Trim() == "شراء عملة"))
				{
					return;
				}
				if (!dataAcess.BranchPermissions.CheckOpen("frm_buy_currencies")) return;
				form = new frm_buy_currencies(dgv_currency1.Rows[SelectedRowID1].Cells["رقمه"].FormattedValue.ToString().Trim());
			}
			form.StartPosition = FormStartPosition.CenterScreen;
			form.WindowState = FormWindowState.Normal;
			form.Size = new Size(frm_container.get_container.Size.Width - 10 * frm_container.get_container.Size.Width / 100, frm_container.get_container.Size.Height - 50);
			form.ShowDialog();
		}

		public void sumCells(int type, DataGridView dgv_currency1)
		{
			try
			{
				if (type == 77528)
				{
					return;
				}
				CultureInfo provider = new CultureInfo("en-US");
				madens = 0.0;
				int cellCount = dgv_currency1.GetCellCount(DataGridViewElementStates.Selected);
				ListBox listBox = new ListBox();
				int num = 0;
				int num2;
				if (cellCount <= 0 || type <= -1)
				{
					num2 = dgv_currency1.Rows.Count - 1;
				}
				else
				{
					for (int num3 = cellCount - 1; num3 >= 0; num3--)
					{
						for (int i = 0; i < listBox.Items.Count; i++)
						{
							if (listBox.Items[i].Equals(dgv_currency1.SelectedCells[num3].RowIndex.ToString()))
							{
								num++;
							}
						}
						if (num <= 0)
						{
							listBox.Items.Add(dgv_currency1.SelectedCells[num3].RowIndex.ToString());
						}
						else
						{
							num = 0;
						}
					}
					num2 = listBox.Items.Count;
				}
				for (int j = 0; j < num2; j++)
				{
					int num4 = ((cellCount <= 0 || type <= -1) ? j : Convert.ToInt32(listBox.Items[j]));
					if (num4 < dgv_currency1.Rows.Count - 1 && dgv_currency1.Rows[num4].DefaultCellStyle.BackColor != Color.LightSkyBlue && dgv_currency1.Rows[num4].DefaultCellStyle.BackColor != Color.Black && !dgv_currency1.Rows[num4].Cells[type].Value.Equals(" ") && !dgv_currency1.Rows[num4].Cells[type].Value.Equals("") && !dgv_currency1.Rows[num4].Cells[type].Value.Equals("0"))
					{
						madens += double.Parse(dgv_currency1.Rows[num4].Cells[type].Value.ToString(), provider);
					}
				}
				new messageBoxForm(madens).ShowDialog();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}
	}
}
