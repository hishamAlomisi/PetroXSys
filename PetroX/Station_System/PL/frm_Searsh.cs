using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using Station_System.BL;
using Station_System.Properties;
using dataAcess;

namespace Station_System.PL
{
	public class frm_Searsh : dataAcess.BaseForm
	{
		private DataGridView dgvR;

		private DataTable dtSearsh = new DataTable();

		private DataTable dtSearshAll;

		private DataTable dtSeaQalab = new DataTable();

		private DataTable showTypes;

		private string ser;

		private string header;

		private DateTimePicker dtp;

		private DateTimePicker dtpv = new DateTimePicker();

		private ComboBox cmb_currency;

		private ComboBox cShow;

		private DataTable dtCurrency = new DataTable();

		private int RowDate = 100;

		private int RowCurrency = 100;

		private int RowCurrency2 = 100;

		private int RowCurrency3 = 100;

		private int FinalAccount = 100;

		private int AccountIndedx = 100;

		private int AccountIndedx2 = 100;

		private DataTable accounts = new DataTable();

		private DataTable dtCurrency2 = new DataTable();

		private DataTable accounts2 = new DataTable();

		private DataTable dtCurrency3 = new DataTable();

		private DataTable DtFinal = new DataTable();

		private ComboBox cmbAccounts;

		private cls_getAccounts bl = new cls_getAccounts();

		private string text;

		private int count;

		private int RowIndex;

		private IContainer components;

		private DataGridView dgv_Searsh;

		private Button btn_add;

		private Button button5;

		private PanelEx pnlHeader;

		private GroupBox groupBox1;

		private Button button1;

		private TableLayoutPanel tableLayoutPanel1;

		private TableLayoutPanel tableLayoutPanel2;

		public frm_Searsh(DataGridView dgv, string searsh, string FrmName)
		{
			ser = searsh;
			dgvR = dgv;
			header = "بحث في " + FrmName;
			InitializeComponent();
			layoutSettings.checkTableLay(this);
		}

		private void dgtest_CellClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		public void setDateTim(int Col, int Row)
		{
			dtp = new DateTimePicker();
			dtp.Format = DateTimePickerFormat.Custom;
			dtp.CustomFormat = "dd/MM/yyyy";
			if (BusinessDate.TryRead(dgv_Searsh.Rows[Row].Cells[Col].Value, out var selected)) dtp.Value = selected;
			dgv_Searsh.Controls.Add(dtp);
			Rectangle cellDisplayRectangle = dgv_Searsh.GetCellDisplayRectangle(Col, Row, cutOverflow: true);
			dtp.Size = new Size(cellDisplayRectangle.Width, cellDisplayRectangle.Height);
			dtp.Location = new Point(cellDisplayRectangle.X, cellDisplayRectangle.Y);
			dtp.CloseUp += dtp_CloseUp;
			dtp.TextChanged += dtp_OnTextChange;
			dtp.Leave += dtp_leav;
			dgv_Searsh.Rows[RowDate].Cells[1].Value = BusinessDate.Display(dtp.Value);
			dtp.Visible = true;
		}

		public void setComboBox(int Col, int Row, DataTable dt)
		{
			cmb_currency = new ComboBox();
			cmb_currency.DataSource = dt;
			cmb_currency.DisplayMember = dt.Columns[1].ToString();
			cmb_currency.ValueMember = dt.Columns[0].ToString();
			dgv_Searsh.Controls.Add(cmb_currency);
			cmb_currency.Name = Row.ToString();
			Rectangle cellDisplayRectangle = dgv_Searsh.GetCellDisplayRectangle(Col, Row, cutOverflow: true);
			cmb_currency.Size = new Size(cellDisplayRectangle.Width, cellDisplayRectangle.Height);
			cmb_currency.Location = new Point(cellDisplayRectangle.X, cellDisplayRectangle.Y);
			cmb_currency.TextChanged += cmb_currency2_OnTextChange;
			cmb_currency.Leave += cmb_currency_leav;
			dgv_Searsh.Rows[Convert.ToInt16(cmb_currency.Name)].Cells[1].Value = cmb_currency.Text;
			cmb_currency.Visible = true;
		}

		public void setComboBox2(int Col, int Row, DataTable dt)
		{
			cShow = new ComboBox();
			cShow.DataSource = dt;
			cShow.DisplayMember = dt.Columns[0].ToString();
			cShow.ValueMember = dt.Columns[1].ToString();
			cShow.DropDownStyle = ComboBoxStyle.DropDownList;
			dgv_Searsh.Controls.Add(cShow);
			cShow.Name = Row.ToString();
			Rectangle cellDisplayRectangle = dgv_Searsh.GetCellDisplayRectangle(Col, Row, cutOverflow: true);
			cShow.Size = new Size(cellDisplayRectangle.Width, cellDisplayRectangle.Height);
			cShow.Location = new Point(cellDisplayRectangle.X, cellDisplayRectangle.Y);
			cShow.TextChanged += cmb_currency_OnTextChange;
			cShow.SelectedValueChanged += cShow_Onselect;
			cShow.Visible = true;
		}

		private void dtp_leav(object sender, EventArgs e)
		{
			dtp.Visible = false;
			dgv_Searsh.Rows[RowDate].Cells[1].Value = BusinessDate.Display(dtp.Value);
		}

		private void cShow_Onselect(object sender, EventArgs e)
		{
			ComboBox comboBox = (ComboBox)sender;
			dgv_Searsh.Rows[Convert.ToInt16(comboBox.Name)].Cells[3].Value = comboBox.SelectedValue.ToString();
		}

		private void cmb_currency_leav(object sender, EventArgs e)
		{
			ComboBox comboBox = (ComboBox)sender;
			comboBox.Visible = false;
			if (comboBox.Text == "")
			{
				dgv_Searsh.Rows[Convert.ToInt16(comboBox.Name)].Cells[1].Value = "";
			}
			else
			{
				dgv_Searsh.Rows[Convert.ToInt16(comboBox.Name)].Cells[1].Value = comboBox.Text;
			}
		}

		private void cmb_currency_OnTextChange(object sender, EventArgs e)
		{
			ComboBox comboBox = (ComboBox)sender;
			dgv_Searsh.Rows[Convert.ToInt16(comboBox.Name)].Cells[3].Value = comboBox.SelectedValue.ToString();
		}

		private void cmb_currency2_OnTextChange(object sender, EventArgs e)
		{
			ComboBox comboBox = (ComboBox)sender;
			if (comboBox.Text == "")
			{
				dgv_Searsh.Rows[Convert.ToInt16(comboBox.Name)].Cells[1].Value = "";
			}
			else
			{
				dgv_Searsh.Rows[Convert.ToInt16(comboBox.Name)].Cells[1].Value = comboBox.Text;
			}
		}

		private void dtp_OnTextChange(object sender, EventArgs e)
		{
			dgv_Searsh.Rows[RowDate].Cells[1].Value = BusinessDate.Display(dtp.Value);
		}

		private void dtp_CloseUp(object sender, EventArgs e)
		{
		}

		public void shown()
		{
			getP();
			dgv_Searsh.DataSource = dtSearsh;
			RefreshSearchSource();
			dgv_Searsh.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgv_Searsh.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgv_Searsh.Columns[0].DefaultCellStyle.BackColor = Color.LightSkyBlue;
			dgv_Searsh.Columns[0].ReadOnly = true;
			dgv_Searsh.Columns[1].ReadOnly = false;
			dgv_Searsh.Columns[1].Width = 200;
			dgv_Searsh.Columns[0].Width = 100;
			dgv_Searsh.Columns[2].Visible = false;
			for (int i = 0; i < dgv_Searsh.Rows.Count; i++)
			{
				if (dgv_Searsh.Rows[i].Cells[2].Value.ToString().Contains("System.String"))
				{
					setShowType();
					setComboBox2(3, i, showTypes);
				}
				else
				{
					setShowNumbers();
					setComboBox2(3, i, showTypes);
				}
			}
		}

		private void frm_Searsh_Shown(object sender, EventArgs e)
		{
			dataAcess.Presentation.AccountDirectoryUpdates.Watch(this, RefreshSearchSource);
			dtSearsh.Columns.Add("اسم الحقل");
			dtSearsh.Columns.Add("كلمة البحث");
			dtSearsh.Columns.Add(" البحث");
			dtSearsh.Columns.Add("اسلوب البحث");
			shown();
		}

		private void RefreshSearchSource()
		{
			bool accountDirectory = ser == "proc";
			Form screen = dgvR.FindForm();
			bool includeBranch = dataAcess.Presentation.BranchRecordScreen.IsRecordGrid(screen, dgvR);
			using (dataAcess.Presentation.BranchRecordScreen.Use(screen, includeBranch, includeReferenceRecords: accountDirectory))
				dtSearshAll = accountDirectory ? frm_accounts.ReadDirectoryRecords() : Requests.getData(ser);
			using (BranchDataScope.UseReferenceData())
			{
				accounts = accountDirectory ? frm_accounts.ReadDirectoryRecords() : bl.getAccounts();
				accounts2 = myData.cloneDataTable(accounts);
			}
		}

		public void setAccountComboBox(int Col, int Row, DataTable dt)
		{
			cmbAccounts = new ComboBox();
			cmbAccounts.DataSource = dt;
			cmbAccounts.DisplayMember = dt.Columns[2].ToString();
			cmbAccounts.ValueMember = dt.Columns[0].ToString();
			dgv_Searsh.Controls.Add(cmbAccounts);
			cmbAccounts.Name = Row.ToString();
			Rectangle cellDisplayRectangle = dgv_Searsh.GetCellDisplayRectangle(Col, Row, cutOverflow: true);
			cmbAccounts.Size = new Size(cellDisplayRectangle.Width, cellDisplayRectangle.Height);
			cmbAccounts.Location = new Point(cellDisplayRectangle.X, cellDisplayRectangle.Y);
			cmbAccounts.AutoCompleteMode = AutoCompleteMode.Append;
			cmbAccounts.AutoCompleteSource = AutoCompleteSource.ListItems;
			cmbAccounts.TextChanged += cmbAccounts_OnTextChange;
			cmbAccounts.Leave += cmbAccounts_leav;
			cmbAccounts.SelectedValueChanged += cmbAccount_Onselect;
			if (Convert.ToInt16(cmbAccounts.Name) != 0)
			{
				dgv_Searsh.Rows[Convert.ToInt16(cmbAccounts.Name)].Cells[1].Value = cmbAccounts.Text;
			}
			cmbAccounts.Visible = true;
		}

		private void cmbAccount_Onselect(object sender, EventArgs e)
		{
			ComboBox comboBox = (ComboBox)sender;
			dgv_Searsh.Rows[Convert.ToInt16(comboBox.Name)].Cells[1].Value = comboBox.Text;
		}

		private void cmbAccounts_leav(object sender, EventArgs e)
		{
			ComboBox comboBox = (ComboBox)sender;
			comboBox.Visible = false;
			if (comboBox.Text == "")
			{
				dgv_Searsh.Rows[Convert.ToInt16(comboBox.Name)].Cells[1].Value = "";
			}
			else
			{
				dgv_Searsh.Rows[Convert.ToInt16(comboBox.Name)].Cells[1].Value = comboBox.Text;
			}
		}

		private void cmbAccounts_OnTextChange(object sender, EventArgs e)
		{
			ComboBox comboBox = (ComboBox)sender;
			if (comboBox.Text == "")
			{
				dgv_Searsh.Rows[Convert.ToInt16(comboBox.Name)].Cells[1].Value = "";
			}
			else
			{
				dgv_Searsh.Rows[Convert.ToInt16(comboBox.Name)].Cells[1].Value = comboBox.Text;
			}
		}

		public void setShowType()
		{
			showTypes = new DataTable();
			showTypes.Columns.Add("dis");
			showTypes.Columns.Add("values");
			showTypes.Rows.Add("يساوي", "=");
			showTypes.Rows.Add("لايساوي", "<>");
			showTypes.Rows.Add("يحتوي", "like");
			showTypes.Rows.Add("لايحتوي", "not like");
			DtFinal = new DataTable();
			DtFinal.Columns.Add("id");
			DtFinal.Columns.Add("dis");
			DtFinal.Columns.Add("accountname");
			DtFinal.Rows.Add("0", "", "الميزانية العمومية");
			DtFinal.Rows.Add("1", "", "حساب الأرباح والخسائر");
			DtFinal.Rows.Add("2", "", "حساب المتاجرة");
		}

		public void setShowNumbers()
		{
			showTypes = new DataTable();
			showTypes.Columns.Add("dis");
			showTypes.Columns.Add("values");
			showTypes.Rows.Add("يساوي", "=");
			showTypes.Rows.Add("لايساوي", "<>");
			showTypes.Rows.Add("اكبر من", ">");
			showTypes.Rows.Add("اصغر من", "<");
			showTypes.Rows.Add("اكبر ويساوي", ">=");
			showTypes.Rows.Add("اصغر ويساوي", "<=");
		}

		public void getP()
		{
			FinalAccount = 100;
			RowDate = 100;
			RowCurrency = 100;
			AccountIndedx = 100;
			RowCurrency2 = 100;
			RowCurrency3 = 100;
			setShowType();
			dtSearsh.Clear();
			foreach (DataGridViewColumn column in dgvR.Columns)
			{
				string name = column.HeaderText;
				if (dataAcess.Presentation.BranchRecordScreen.IsMetadataColumn(name) ||
					dataAcess.Presentation.BranchRecordScreen.IsMetadataColumn(column.DataPropertyName)) continue;
				int i = dtSearsh.Rows.Count;
				dtSearsh.Rows.Add(name, "", (column.ValueType ?? typeof(string)).ToString(), showTypes.Rows[0][1].ToString());
				if (name.Contains("تاريخ"))
				{
					RowDate = i;
				}
				else if (name.Contains("عملة"))
				{
					if (RowCurrency == 100)
					{
						RowCurrency = i;
						dtCurrency = ReferenceData.Read(ReferenceKind.Currencies, "select * from tblCurrencies");
					}
					else if (RowCurrency2 == 100)
					{
						RowCurrency2 = i;
						dtCurrency2 = ReferenceData.Read(ReferenceKind.Currencies, "select * from tblCurrencies");
					}
					else
					{
						RowCurrency3 = i;
						dtCurrency3 = ReferenceData.Read(ReferenceKind.Currencies, "select * from tblCurrencies");
					}
				}
				else if (name.Contains("حساب") || name.Contains("وكيل"))
				{
					if (AccountIndedx == 100)
					{
						AccountIndedx = i;
					}
					else if (AccountIndedx2 == 100)
					{
						AccountIndedx2 = i;
					}
					if (name.Contains("الحساب الختامي"))
					{
						FinalAccount = i;
					}
				}
			}
		}

		private void btn_add_Click(object sender, EventArgs e)
		{
			sershSubmit();
		}

		public void sershSubmit()
		{
			try
			{
				text = "";
				count = 0;
				for (int i = 0; i < dgv_Searsh.Rows.Count; i++)
				{
					if (!(dgv_Searsh.Rows[i].Cells[1].Value.ToString() != ""))
					{
						continue;
					}
					count++;
					if (dtSearshAll.Columns[i].DataType == typeof(DateTime))
					{
						DateTime day = BusinessDate.Read(dgv_Searsh.Rows[i].Cells[1].Value);
						text += (text.Length == 0 ? "" : " AND ") + "[" + dtSearshAll.Columns[i].ColumnName + "] " +
							dgv_Searsh.Rows[i].Cells[3].Value + " #" + day.ToString("MM/dd/yyyy", System.Globalization.CultureInfo.InvariantCulture) + "#";
						continue;
					}
					if (dgv_Searsh.Rows[i].Cells[2].Value.ToString().Contains("System.String"))
					{
						if (!dgv_Searsh.Rows[i].Cells[3].Value.ToString().Contains("=") && !dgv_Searsh.Rows[i].Cells[3].Value.ToString().Contains("<>"))
						{
							if (text == "")
							{
								text = string.Concat(" [", dtSearshAll.Columns[i].ColumnName, "] ", dgv_Searsh.Rows[i].Cells[3].Value, " '%", dgv_Searsh.Rows[i].Cells[1].Value, "%' ");
							}
							else
							{
								text = string.Concat(text, " AND [", dtSearshAll.Columns[i].ColumnName, "] ", dgv_Searsh.Rows[i].Cells[3].Value, " '%", dgv_Searsh.Rows[i].Cells[1].Value, "%'");
							}
						}
						else if (text == "")
						{
							text = string.Concat(" [", dtSearshAll.Columns[i].ColumnName, "] ", dgv_Searsh.Rows[i].Cells[3].Value, " '", dgv_Searsh.Rows[i].Cells[1].Value.ToString(), "' ");
						}
						else
						{
							text = string.Concat(text, " AND [", dtSearshAll.Columns[i].ColumnName, "] ", dgv_Searsh.Rows[i].Cells[3].Value, " '", dgv_Searsh.Rows[i].Cells[1].Value.ToString(), "'");
						}
					}
					else if (text == "")
					{
						text = string.Concat(" [", dtSearshAll.Columns[i].ColumnName, "] ", dgv_Searsh.Rows[i].Cells[3].Value, " ", dgv_Searsh.Rows[i].Cells[1].Value, " ");
					}
					else
					{
						text = string.Concat(text, " AND [", dtSearshAll.Columns[i].ColumnName, "]", dgv_Searsh.Rows[i].Cells[3].Value, " ", dgv_Searsh.Rows[i].Cells[1].Value);
					}
				}
				if (count > 0)
				{
					DataRow[] source = dtSearshAll.Select(text);
					dtSeaQalab = source.CopyToDataTable();
					dgvR.DataSource = dtSeaQalab;
				}
				else
				{
					MessageBox.Show("لم تقم بتعبئة بيانات البحث", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
			catch
			{
				MessageBox.Show("لاتوجد عناصر تطابق سجل بحثك", "بحث", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		private void frm_Searsh_Load(object sender, EventArgs e)
		{
			pnlHeader.Text = header;
		}

		private void dgv_LockProsess_SelectionChanged(object sender, EventArgs e)
		{
		}

		private void groupBox1_Enter(object sender, EventArgs e)
		{
		}

		private void button1_Click(object sender, EventArgs e)
		{
		}

		private void button5_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void dgv_Searsh_CellEnter(object sender, DataGridViewCellEventArgs e)
		{
			if (RowDate != 100 && e.RowIndex == RowDate)
			{
				setDateTim(1, RowDate);
			}
			if (RowCurrency != 100 || RowCurrency2 != 100 || RowCurrency3 != 100)
			{
				if (e.RowIndex == RowCurrency)
				{
					setComboBox(1, RowCurrency, dtCurrency);
				}
				else if (e.RowIndex == RowCurrency2)
				{
					setComboBox(1, RowCurrency2, dtCurrency2);
				}
				else if (e.RowIndex == RowCurrency3)
				{
					setComboBox(1, RowCurrency3, dtCurrency3);
				}
			}
			if (e.ColumnIndex == 3)
			{
				RowIndex = e.RowIndex;
			}
			if (AccountIndedx != 100 && e.RowIndex == AccountIndedx)
			{
				setAccountComboBox(1, AccountIndedx, accounts);
			}
			if (AccountIndedx2 != 100 && e.RowIndex == AccountIndedx2)
			{
				setAccountComboBox(1, AccountIndedx2, accounts2);
			}
			if (FinalAccount != 100 && e.RowIndex == FinalAccount)
			{
				setAccountComboBox(1, FinalAccount, DtFinal);
			}
		}

		private void dgv_Searsh_CellLeave(object sender, DataGridViewCellEventArgs e)
		{
			if (dgv_Searsh.Rows[e.RowIndex].Cells[1].Value.ToString() == "")
			{
				dgv_Searsh.CurrentCell.Style = dgv_Searsh.Rows[0].Cells[1].Style;
			}
			if (e.RowIndex == RowCurrency || e.RowIndex == RowCurrency2 || e.RowIndex == RowCurrency3)
			{
				cmb_currency.Visible = false;
			}
			else if (e.RowIndex == RowDate)
			{
				dtp.Visible = false;
			}
			else if (e.RowIndex == AccountIndedx || e.RowIndex == AccountIndedx2 || e.RowIndex == FinalAccount)
			{
				cmbAccounts.Visible = false;
			}
		}

		private void button1_Click_1(object sender, EventArgs e)
		{
			shown();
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
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
			this.dgv_Searsh = new System.Windows.Forms.DataGridView();
			this.btn_add = new System.Windows.Forms.Button();
			this.button5 = new System.Windows.Forms.Button();
			this.pnlHeader = new DevComponents.DotNetBar.PanelEx();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.button1 = new System.Windows.Forms.Button();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
			((System.ComponentModel.ISupportInitialize)this.dgv_Searsh).BeginInit();
			this.groupBox1.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			this.tableLayoutPanel2.SuspendLayout();
			base.SuspendLayout();
			this.dgv_Searsh.AllowUserToAddRows = false;
			this.dgv_Searsh.AllowUserToDeleteRows = false;
			this.dgv_Searsh.AllowUserToOrderColumns = true;
			dataGridViewCellStyle.NullValue = null;
			this.dgv_Searsh.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
			this.dgv_Searsh.BackgroundColor = System.Drawing.SystemColors.Control;
			this.dgv_Searsh.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.Disable;
			this.dgv_Searsh.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle2.BackColor = System.Drawing.Color.LightSkyBlue;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_Searsh.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
			this.dgv_Searsh.ColumnHeadersHeight = 28;
			dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle3.NullValue = null;
			dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dgv_Searsh.DefaultCellStyle = dataGridViewCellStyle3;
			this.dgv_Searsh.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgv_Searsh.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
			this.dgv_Searsh.EnableHeadersVisualStyles = false;
			this.dgv_Searsh.Location = new System.Drawing.Point(3, 4);
			this.dgv_Searsh.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dgv_Searsh.Name = "dgv_Searsh";
			this.dgv_Searsh.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.dgv_Searsh.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle4.BackColor = System.Drawing.Color.LightSkyBlue;
			dataGridViewCellStyle4.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_Searsh.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
			this.dgv_Searsh.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
			dataGridViewCellStyle5.Font = new System.Drawing.Font("Tahoma", 7.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle5.NullValue = null;
			this.dgv_Searsh.RowsDefaultCellStyle = dataGridViewCellStyle5;
			this.dgv_Searsh.Size = new System.Drawing.Size(574, 413);
			this.dgv_Searsh.TabIndex = 5;
			this.dgv_Searsh.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgtest_CellClick);
			this.dgv_Searsh.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_Searsh_CellEnter);
			this.dgv_Searsh.CellLeave += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_Searsh_CellLeave);
			this.dgv_Searsh.SelectionChanged += new System.EventHandler(dgv_LockProsess_SelectionChanged);
			this.btn_add.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.btn_add.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_add.Image = Station_System.Properties.Resources.Zoom;
			this.btn_add.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_add.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_add.Location = new System.Drawing.Point(441, 4);
			this.btn_add.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_add.Name = "btn_add";
			this.btn_add.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.btn_add.Size = new System.Drawing.Size(130, 39);
			this.btn_add.TabIndex = 2;
			this.btn_add.Text = "بحــــــــــث";
			this.btn_add.UseVisualStyleBackColor = true;
			this.btn_add.Click += new System.EventHandler(btn_add_Click);
			this.button5.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.button5.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button5.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button5.Image = Station_System.Properties.Resources.Exit;
			this.button5.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button5.Location = new System.Drawing.Point(3, 4);
			this.button5.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button5.Name = "button5";
			this.button5.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.button5.Size = new System.Drawing.Size(150, 39);
			this.button5.TabIndex = 4;
			this.button5.Text = "خــــــــــروج";
			this.button5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button5.UseVisualStyleBackColor = true;
			this.button5.Click += new System.EventHandler(button5_Click);
			this.pnlHeader.CanvasColor = System.Drawing.SystemColors.Control;
			this.pnlHeader.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.pnlHeader.DisabledBackColor = System.Drawing.Color.Empty;
			this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlHeader.Font = new System.Drawing.Font("Tahoma", 7f);
			this.pnlHeader.Location = new System.Drawing.Point(0, 0);
			this.pnlHeader.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.pnlHeader.Name = "pnlHeader";
			this.pnlHeader.Size = new System.Drawing.Size(606, 34);
			this.pnlHeader.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.pnlHeader.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.pnlHeader.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.pnlHeader.Style.BackgroundImage = Station_System.Properties.Resources.inner;
			this.pnlHeader.Style.BackgroundImageAlpha = 0;
			this.pnlHeader.Style.BackgroundImagePosition = DevComponents.DotNetBar.eBackgroundImagePosition.Tile;
			this.pnlHeader.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.pnlHeader.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.pnlHeader.Style.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.pnlHeader.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.pnlHeader.Style.GradientAngle = 90;
			this.pnlHeader.Style.UseMnemonic = false;
			this.pnlHeader.TabIndex = 155;
			this.pnlHeader.Text = "بحـــث";
			this.groupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.groupBox1.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
			this.groupBox1.Controls.Add(this.tableLayoutPanel1);
			this.groupBox1.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			this.groupBox1.Location = new System.Drawing.Point(10, 31);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.groupBox1.Size = new System.Drawing.Size(586, 504);
			this.groupBox1.TabIndex = 12;
			this.groupBox1.TabStop = false;
			this.groupBox1.Enter += new System.EventHandler(groupBox1_Enter);
			this.button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.button1.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button1.Image = Station_System.Properties.Resources.Refresh1;
			this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button1.Location = new System.Drawing.Point(220, 4);
			this.button1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button1.Name = "button1";
			this.button1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.button1.Size = new System.Drawing.Size(150, 39);
			this.button1.TabIndex = 2;
			this.button1.Text = "تحـــــــــديث";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click_1);
			this.tableLayoutPanel1.ColumnCount = 1;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20f));
			this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.dgv_Searsh, 0, 0);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 25);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 2;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 88.62276f));
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.37725f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(580, 476);
			this.tableLayoutPanel1.TabIndex = 6;
			this.tableLayoutPanel2.ColumnCount = 3;
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 136f));
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.49116f));
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 49.50884f));
			this.tableLayoutPanel2.Controls.Add(this.btn_add, 0, 0);
			this.tableLayoutPanel2.Controls.Add(this.button1, 1, 0);
			this.tableLayoutPanel2.Controls.Add(this.button5, 2, 0);
			this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 424);
			this.tableLayoutPanel2.Name = "tableLayoutPanel2";
			this.tableLayoutPanel2.RowCount = 1;
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
			this.tableLayoutPanel2.Size = new System.Drawing.Size(574, 49);
			this.tableLayoutPanel2.TabIndex = 7;
			base.AcceptButton = this.btn_add;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.CancelButton = this.button5;
			base.ClientSize = new System.Drawing.Size(606, 541);
			base.Controls.Add(this.pnlHeader);
			base.Controls.Add(this.groupBox1);
			this.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_Searsh";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.Load += new System.EventHandler(frm_Searsh_Load);
			base.Shown += new System.EventHandler(frm_Searsh_Shown);
			((System.ComponentModel.ISupportInitialize)this.dgv_Searsh).EndInit();
			this.groupBox1.ResumeLayout(false);
			this.tableLayoutPanel1.ResumeLayout(false);
			this.tableLayoutPanel2.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
