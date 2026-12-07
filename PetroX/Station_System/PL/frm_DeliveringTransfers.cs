using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using Station_System.BL;
using Station_System.Properties;
using dataAcess;

namespace Station_System.PL
{
	public class frm_DeliveringTransfers : dataAcess.BaseForm
	{
		private DataTable dt = new DataTable();

		private cls_getAccounts bl = new cls_getAccounts();

		private DataTable dtFounds = new DataTable();

		private DataTable dtAccounts = new DataTable();

		private Cls_Permissions per = new Cls_Permissions();

		private string result;

		private string Ser = "select * from vewdeliveringtransfers";

		private int x;

		private DataTable dtsd;

		private int agen;

		private int chkx;

		private CurrencyInfo s = new CurrencyInfo(CurrencyInfo.Currencies.SaudiArabia);

		private CultureInfo culturez = new CultureInfo("en-US");

		private int z;

		private string colName;

		private string cellsValue;

		private string cellsNewValues;

		private string rowIndex;

		private DataTable dtsd2;

		private int click = 1;

		private int clickSecond;

		private string agents;

		private string dateType;

		private int xTimer;

		private IContainer components;

		private ComboBoxEx cmb_agents;

		private TextBoxX txt_OutgoingNotes;

		private ComboBoxEx cmb_currency;

		private TextBoxX txt_amount;

		private DateTimePicker dtp_date;

		private TextBoxX txt_general_number;

		private TextBoxX txt_sNumber;

		private ComboBoxEx cmb_incommingAccount;

		private TextBoxX txt_reciveName;

		private TextBoxX txt_agent_comm;

		private TextBoxX txt_inCommingNumber;

		private TextBoxX txt_senderName;

		private TextBoxX txt_incommingNotes;

		private ComboBoxEx cmb_age_com_currency;

		private ComboBoxEx cmb_type;

		private Button btn_add;

		private Button btn_update;

		private Button btn_search;

		private Button btn_Excet;

		private Button btn_delete;

		private Button btn_printall;

		private Button btn_refresh;

		private DateTimePicker dtp2;

		private BalloonTip ballon;

		private ComboBoxEx cmb_source;

		private CheckBoxX chk_byAgent;

		private ComboBoxEx cmb_DeliveringMethod;

		private TextBoxX txt_date;

		private CheckBoxX chkShows;

		private Timer timer1;

		private GroupPanel Gp;

		private Label label12;

		private Button button1;

		private GroupBox groupBox7;

		private PanelEx panelEx2;

		private Label label1;

		private GroupBox groupBox2;

		private GroupBox groupBox6;

		private Label label15;

		private Label label19;

		private GroupBox groupBox5;

		private PanelEx panelEx5;

		private Label label37;

		private Label label38;

		private Label label41;

		private Label label42;

		private Label label43;

		private Label label40;

		private Label label44;

		private GroupBox groupBox4;

		private GroupBox groupBox1;

		private PanelEx panelEx6;

		private Label label29;

		private Label label30;

		private Label label31;

		private Label label34;

		private Label label35;

		private Label label36;

		private GroupBox groupBox3;

		private PanelEx panelEx7;

		private Label label25;

		private Label label26;

		private Label label28;

		private Label label24;

		private Label label23;

		private Label label20;

		private Label label45;

		private Label label5;

		private Label label2;

		private DataGridView dgv_mixTises;

		private TableLayoutPanel tableLayoutPanel1;

		public frm_DeliveringTransfers()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
		}

		public void get_currency_accounts()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			DataTable dataTable = new DataTable();
			dataTable = bl.get_currences("sp_get_currency", "null");
			cmb_age_com_currency.DataSource = dataTable;
			cmb_age_com_currency.DisplayMember = dataTable.Columns[1].ToString();
			cmb_age_com_currency.ValueMember = dataTable.Columns[0].ToString();
			DataTable dataTable2 = new DataTable();
			dataTable2 = bl.getAccounts();
			cmb_agents.DataSource = dataTable2;
			cmb_agents.DisplayMember = dataTable2.Columns[2].ToString();
			cmb_agents.ValueMember = dataTable2.Columns[0].ToString();
			dtFounds = ReferenceData.Accounts("fathernumber=1211 and accountType<>'رئيسي'");
			dtAccounts = ReferenceData.Accounts("fathernumber<>1211 and accountType<>'رئيسي'");
			cmb_agents.DataSource = dtAccounts;
			cmb_agents.DisplayMember = dtAccounts.Columns[2].ToString();
			cmb_agents.ValueMember = dtAccounts.Columns[0].ToString();
			DataTable dataTable3 = new DataTable();
			dataTable3.Columns.Add("type");
			dataTable3.Columns.Add("diplay");
			dataTable3.Rows.Add();
			dataTable3.Rows[0]["type"] = "datetime";
			dataTable3.Rows[0]["diplay"] = "نقد";
			dataTable3.Rows.Add();
			dataTable3.Rows[1]["type"] = "null";
			dataTable3.Rows[1]["diplay"] = "حساب";
			dataTable3.Rows.Add();
			dataTable3.Rows[2]["type"] = "null1";
			dataTable3.Rows[2]["diplay"] = "صادرة";
			dataTable3.Rows.Add();
			dataTable3.Rows[3]["type"] = "null2";
			dataTable3.Rows[3]["diplay"] = "غير مصروفة";
			cmb_DeliveringMethod.DataSource = dataTable3;
			cmb_DeliveringMethod.DisplayMember = "diplay";
			cmb_DeliveringMethod.SelectedIndex = 3;
			cmb_DeliveringMethod.Text = "غير مصروفة";
			clear();
			getFirstTransfers();
			dgv_CellSize();
			clear();
		}

		private void frm_DeliveringTransfers_Load(object sender, EventArgs e)
		{
			applayPermissions.getFormPermission(this);
			dtp_date.Format = DateTimePickerFormat.Custom;
			dtp_date.CustomFormat = "dd/MM/yyyy";
			dtp2.Format = DateTimePickerFormat.Custom;
			dtp2.CustomFormat = "dd/MM/yyyy";
			get_currency_accounts();
			cmb_agents.Name = "cmb_to_account";
			cmb_incommingAccount.Name = "cmb_from_account";
		}

		private void btn_Excet_Click(object sender, EventArgs e)
		{
			Close();
		}

		public void dgv_CellSize()
		{
			dgv_mixTises.Columns[0].Visible = false;
			dgv_mixTises.Columns[1].Width = 55;
			dgv_mixTises.Columns[2].Width = 55;
			dgv_mixTises.Columns[3].Width = 55;
			dgv_mixTises.Columns[4].Width = 85;
			dgv_mixTises.Columns[5].Width = 140;
			dgv_mixTises.Columns[6].Width = 140;
			dgv_mixTises.Columns[7].Width = 140;
			dgv_mixTises.Columns[8].Width = 75;
			dgv_mixTises.Columns[9].Width = 55;
			dgv_mixTises.Columns[10].Width = 77;
			dgv_mixTises.Columns[11].Width = 55;
			dgv_mixTises.Columns[13].Width = 120;
			dgv_mixTises.Columns[14].Width = 130;
			dgv_mixTises.Columns[15].Width = 70;
			dgv_mixTises.Columns[16].Width = 50;
			dgv_mixTises.Columns[17].Width = 50;
			dgv_mixTises.Columns[20].Width = 150;
		}

		public void clear()
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			txt_agent_comm.Text = "";
			txt_amount.Text = "";
			txt_general_number.Text = "";
			txt_incommingNotes.Text = "";
			txt_inCommingNumber.Text = "";
			txt_OutgoingNotes.Text = "";
			txt_reciveName.Text = "";
			txt_senderName.Text = "";
			txt_sNumber.Text = "";
			cmb_agents.Text = "";
			dataAcess.Presentation.NativeInputState.Focus(cmb_agents);
			cmb_currency.Text = "";
			cmb_incommingAccount.Text = "";
			txt_date.Text = "";
			cmb_source.Text = "";
			cmb_type.Text = "";
			cmb_DeliveringMethod.Text = "غير مصروفة";
			cmb_age_com_currency.Text = "";
			if (cmb_currency.Items.Count > 0)
			{
				cmb_currency.SelectedIndex = 0;
			}
			if (cmb_age_com_currency.Items.Count > 0)
			{
				cmb_age_com_currency.SelectedIndex = 0;
			}
		}

		public void getTransfers()
		{
			chk();
			dgv_mixTises.DataSource = Requests.getData("select * from vewdeliveringtransfers where " + dateType + agents + " ");
			dgv_CellSize();
			dgv_mixTises.ClearSelection();
			clear();
		}

		public void getFirstTransfers()
		{
			dgv_mixTises.DataSource = Requests.getData("select * from vewdeliveringtransfers where [طريقة الصرف]=N'غير مصروفة' ");
			dgv_mixTises.ClearSelection();
		}

        private void SaveDelivery(bool edit)
        {
            long transfer = Convert.ToInt64(txt_general_number.Text);
            long existing = 0;
            if (edit)
            {
                var found = Requests.getData("SELECT ID FROM dbo.tblEntries WHERE DocType=N'صرف حوالة' AND DocID=" + transfer);
                if (found.Rows.Count != 1) throw new InvalidOperationException("تعذر تحديد قيد صرف الحوالة.");
                existing = Convert.ToInt64(found.Rows[0][0]);
            }
            var parameters = new System.Collections.Generic.List<System.Data.SqlClient.SqlParameter>();
            void Set(string name,object value) => parameters.Add(new System.Data.SqlClient.SqlParameter(name,value));
            Set("@transfer",transfer);
            Set("@agent",Convert.ToInt64(cmb_agents.SelectedValue));
            Set("@principal",Convert.ToDouble(txt_amount.Text));
            Set("@commission",string.IsNullOrWhiteSpace(txt_agent_comm.Text) ? 0d : Convert.ToDouble(txt_agent_comm.Text));
            Set("@currencyName",cmb_currency.Text);
            Set("@feeCurrency",Convert.ToInt64(cmb_age_com_currency.SelectedValue));
            Set("@combined",cmb_age_com_currency.Text.Contains(cmb_currency.Text));
            Set("@transferDate",dtp_date.Value.Date);
            Set("@entered",DateTime.Now);
            Set("@operator",Convert.ToInt64(clsSettings.userID));
            Set("@memo","صرف حوالة رقم " + transfer + " :" + cmb_source.Text + " بأسم : " + txt_reciveName.Text + " من : " + txt_senderName.Text + " عن طريق " + cmb_incommingAccount.Text);
            Set("@incoming",cmb_incommingAccount.Text);
            Set("@receiver",txt_reciveName.Text);
            Set("@sender",txt_senderName.Text);
            Set("@payMode",cmb_DeliveringMethod.Text);
            Set("@outNote",txt_OutgoingNotes.Text);

            const string lines = @"DECLARE @currency bigint,@rate float,@feeRate float,@total float;
                SELECT TOP(1) @currency=ID,@rate=ExchangePrice FROM dbo.tblCurrencies WHERE CurrencyName LIKE '%'+@currencyName+'%' ORDER BY ID;
                SELECT @feeRate=ExchangePrice FROM dbo.tblCurrencies WHERE ID=@feeCurrency;
                IF @rate IS NULL OR (@commission<>0 AND @feeRate IS NULL) RAISERROR(N'تعذر تحديد عملة الحوالة أو العمولة.',16,1);
                SET @total=@principal+CASE WHEN @combined=1 THEN @commission ELSE 0 END;
                DECLARE @lines TABLE(Amount float,CurrencyID bigint,Equiv float,AccountID bigint,Note nvarchar(max));
                INSERT @lines VALUES(@total,@currency,@total*@rate,@agent,@memo),(-@principal,@currency,-@principal*@rate,25,N'عن طريق الوكيل '+@incoming);
                IF @commission<>0 BEGIN
                    IF @combined=0 INSERT @lines VALUES(@commission,@feeCurrency,@commission*@feeRate,@agent,N'عمولة '+@memo);
                    INSERT @lines VALUES(-@commission,@feeCurrency,-@commission*@feeRate,64,N'عمولة وكيل');
                END;";
            string header = edit ? @"SET @id=@entry;
                IF NOT EXISTS(SELECT 1 FROM dbo.tblEntries WHERE ID=@id AND DocID=@transfer AND DocType=N'صرف حوالة') RAISERROR(N'تغير قيد الحوالة، أعد فتحه.',16,1);
                DELETE dbo.tblEntriesDetails WHERE ParentID=@id;" : @"
                IF EXISTS(SELECT 1 FROM dbo.tblEntries WITH(UPDLOCK,HOLDLOCK) WHERE DocType=N'صرف حوالة' AND DocID=@transfer)
                    RAISERROR(N'قد تم صرف هذه الحوالة مسبقاً.',16,1);
                INSERT dbo.tblEntries VALUES(@transfer+1,@transfer+3,N'صرف حوالة',@transfer,@transferDate,'',@operator,1,'null',@entered,YEAR(@transferDate));
                SET @id=SCOPE_IDENTITY();";
            string sql = lines + "DECLARE @id bigint;" + header + @"
                INSERT dbo.tblEntriesDetails SELECT @id,Amount,CurrencyID,Equiv,AccountID,Note,1,@operator,@entered FROM @lines;
                UPDATE dbo.tblTransfers SET ReceiverName=@receiver,SenderName=@sender,OutgoingNumber=@id,OutgoingAccountID=@agent,
                    OutgoingAmount=@principal,OutgoingCurrencyID=@currency,OutgoingCommission=@commission,OutgoingCommissionCurrencyID=@feeCurrency,
                    OutgoingDate=@transferDate,OutgoingNotes=@outNote,OutgoingPay=@payMode,OutgoingTime=@entered,OutgoingUserID=@operator,
                    OutgoingEntryID=@id,OutgoingBillNumber=@transfer+1 WHERE ID=@transfer;
                IF @@ROWCOUNT<>1 RAISERROR(N'تعذر العثور على الحوالة.',16,1);";
            AccountCeilingPosting.ExecuteBatch(sql,existing,lines + "INSERT #PetroXDebits SELECT @entry,AccountID,-CONVERT(decimal(38,16),Equiv) FROM @lines WHERE Amount<0;",parameters.ToArray());
        }

        public void DeliverTransfer()
        {
            try
            {
                SaveDelivery(false);
                getTransfers();
                xTimer = 0;
                timer1.Start();
            }
            catch(Exception ex) { MessageBox.Show(ex.Message,"صرف حوالة",MessageBoxButtons.OK,MessageBoxIcon.Warning); }
        }

		private void btn_add_Click(object sender, EventArgs e)
		{
			if (txt_agent_comm.Text != "0" && txt_agent_comm.Text != "")
			{
				chkx = 1;
				if (cmb_age_com_currency.Text != "" && cmb_age_com_currency.SelectedIndex > -1)
				{
					chkx = 0;
				}
				else
				{
					chkx = 1;
				}
			}
			else
			{
				chkx = 0;
			}
			if (chkx == 0)
			{
				if (x != 0)
				{
					return;
				}
				agen = 0;
				if (cmb_agents.SelectedIndex <= -1 || cmb_agents.Text.Equals(""))
				{
					MessageBox.Show(" لايمكن اضافة بدون تحديد حساب القبض ", "صرف حوالة واردة", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					dataAcess.Presentation.NativeInputState.Focus(cmb_agents);
					return;
				}
				cmb_agents.Name = "cmb_to_account";
				if (bl.checkAccountProteced(cmb_agents))
				{
					dtsd = new DataTable();
					dtsd = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + dtp_date.Value.Date.ToString("M/d/yyyy") + "' ORDER BY tblLockProsesses. id DESC");
					if (dtsd.Rows.Count > 0)
					{
						MessageBox.Show(" لايمكن الاضافة بهذا التاريخ بسبب قيود اقفال العمليات  ", "صرف حوالة واردة", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						return;
					}
					if (cmb_DeliveringMethod.Text != "غير مصروفة")
					{
						DeliverTransfer();
						return;
					}
					MessageBox.Show("يجب تحديد طريقة الصرف", "صرف حوالة واردة", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					dataAcess.Presentation.NativeInputState.Focus(cmb_DeliveringMethod);
				}
			}
			else
			{
				MessageBox.Show("يجب تحديد عملة العمولة ", "صرف حوالة واردة", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				dataAcess.Presentation.NativeInputState.Focus(cmb_age_com_currency);
			}
		}

		public void tooltipShow(object text)
		{
			TextBox textBox = (TextBox)text;
			try
			{
				if (dataAcess.Presentation.NativeInputState.Focused(textBox))
				{
					if (textBox.Text != "")
					{
						CurrencyInfo currency = new CurrencyInfo(CurrencyInfo.Currencies.SaudiArabia);
						ToWord toWord = new ToWord(Convert.ToDecimal(textBox.Text), currency);
						ballon.SetBalloonCaption(textBox, toWord.ConvertToArabic().ToString());
						ballon.SetBalloonText(textBox, $"{Convert.ToDouble(textBox.Text):n0}");
						ballon.ShowBalloon(textBox);
					}
					else
					{
						ballon.CloseBalloon();
					}
				}
				else
				{
					ballon.CloseBalloon();
				}
			}
			catch
			{
			}
		}

		private void txt_amount_TextChanged(object sender, EventArgs e)
		{
			tooltipShow(txt_amount);
		}

		public void select()
		{
			try
			{
				if (dgv_mixTises.CurrentRow.Index != dgv_mixTises.Rows.Count - 1)
				{
					txt_sNumber.Text = dgv_mixTises.CurrentRow.Cells[0].Value.ToString();
					txt_general_number.Text = dgv_mixTises.CurrentRow.Cells[1].Value.ToString();
					cmb_type.Text = dgv_mixTises.CurrentRow.Cells[2].Value.ToString();
					txt_inCommingNumber.Text = dgv_mixTises.CurrentRow.Cells[3].Value.ToString();
					txt_date.Text = dgv_mixTises.CurrentRow.Cells[4].Value.ToString();
					cmb_incommingAccount.Text = dgv_mixTises.CurrentRow.Cells[5].Value.ToString();
					txt_reciveName.Text = dgv_mixTises.CurrentRow.Cells[6].Value.ToString();
					txt_senderName.Text = dgv_mixTises.CurrentRow.Cells[7].Value.ToString();
					txt_amount.Text = dgv_mixTises.CurrentRow.Cells[8].Value.ToString();
					cmb_currency.Text = dgv_mixTises.CurrentRow.Cells[9].Value.ToString();
					cmb_DeliveringMethod.Text = dgv_mixTises.CurrentRow.Cells[10].Value.ToString();
					cmb_source.Text = dgv_mixTises.CurrentRow.Cells[11].Value.ToString();
					txt_OutgoingNotes.Text = dgv_mixTises.CurrentRow.Cells[13].Value.ToString();
					txt_incommingNotes.Text = dgv_mixTises.CurrentRow.Cells[14].Value.ToString();
					if (dgv_mixTises.CurrentRow.Cells[10].Value.ToString() != "غير مصروفة")
					{
						btn_delete.Enabled = true;
						btn_update.Enabled = true;
					}
					else
					{
						btn_delete.Enabled = false;
						btn_update.Enabled = false;
					}
					cmb_agents.Text = dgv_mixTises.CurrentRow.Cells[20].Value.ToString();
					txt_agent_comm.Text = dgv_mixTises.CurrentRow.Cells[25].Value.ToString();
					if (dgv_mixTises.CurrentRow.Cells[26].Value.ToString() != "")
					{
						cmb_age_com_currency.Text = dgv_mixTises.CurrentRow.Cells[26].Value.ToString();
					}
					else
					{
						cmb_age_com_currency.Text = cmb_age_com_currency.GetItemText(cmb_age_com_currency.Items[0]);
						cmb_age_com_currency.SelectedIndex = 0;
					}
				}
				else
				{
					clear();
					btn_delete.Enabled = false;
					btn_update.Enabled = false;
				}
				if (chkShows.Checked)
				{
					btn_add.Enabled = false;
				}
				else
				{
					btn_add.Enabled = true;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void dgv_mixTises_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (z == 0 && dgv_mixTises.Rows.Count > 1)
			{
				select();
				z = 1;
			}
		}

		public void getColumnsName()
		{
			colName = dgv_mixTises.Columns[0].HeaderText.ToString();
			cellsValue = dgv_mixTises.CurrentRow.Cells[0].Value.ToString();
			cellsNewValues = "";
			for (int i = 1; i < dgv_mixTises.Columns.Count; i++)
			{
				colName = colName + "," + dgv_mixTises.Columns[i].HeaderText.ToString();
				cellsValue = cellsValue + "," + dgv_mixTises.CurrentRow.Cells[i].Value;
			}
		}

		public void getNewValue()
		{
			try
			{
				for (int i = 0; i < dgv_mixTises.Rows.Count - 1; i++)
				{
					if (!dgv_mixTises.Rows[i].Cells[1].Value.ToString().Equals(txt_general_number.Text))
					{
						continue;
					}
					dtsd = new DataTable();
					dtsd = gets();
					rowIndex = dgv_mixTises.Rows[i].Cells[0].Value.ToString();
					cellsNewValues = dgv_mixTises.Rows[i].Cells[0].Value.ToString();
					if (dtsd.Rows.Count > 0)
					{
						for (int j = 1; j < dgv_mixTises.Columns.Count; j++)
						{
							dgv_mixTises.Rows[i].Cells[j].Value = dtsd.Rows[0][j];
							cellsNewValues = cellsNewValues + "  ,   " + dtsd.Rows[0][j];
						}
					}
					else
					{
						MessageBox.Show("not");
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public void DeleteTransfer()
		{
			try
			{
				agen = 0;
				result = "0";
				result = Program.dal.ExecuteCommandCustom("delete from tblentries where doctype='صرف حوالة' and docid=" + txt_general_number.Text + " ");
				if (result == "1")
				{
					agen++;
				}
				result = "0";
				txt_OutgoingNotes.Text = "";
				result = Program.dal.ExecuteCommandCustom("update tbltransfers set  outgoingnumber=0,outgoingAccountid=DEFAULT,outgoingAmount='" + txt_OutgoingNotes.Text + "',outgoingcurrencyid=DEFAULT,outgoingcommission='" + txt_OutgoingNotes.Text + "',outgoingcommissioncurrencyid=DEFAULT,outgoingdate='" + txt_OutgoingNotes.Text + "',outgoingnotes='" + txt_OutgoingNotes.Text + "',incomingnotes=N'تم تقييم الحوالة من قبل :" + clsSettings.userName + " بأمر من :مدير النظام ',outgoingpay=N'غير مصروفة',outgoingtime='" + txt_OutgoingNotes.Text + "',outgoinguserid=DEFAULT,outgoingentryid=0,outgoingbillnumber=DEFAULT where id=" + txt_general_number.Text);
				if (result == "1")
				{
					agen++;
				}
				if (result == "1")
				{
					getColumnsName();
					Program.dal.insertAll_intoHistory(rowIndex, "الغاء صرف حوالة", "صرف حوالة", colName, cellsValue, "", DateTime.Now.ToString("M/d/yyyy", culturez), clsSettings.userID.ToString(), DateTime.Now.ToString());
					getTransfers();
					MessageBox.Show("تمت العملية بنجاح", "الغاء صرف حوالة", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				else
				{
					MessageBox.Show("خطأ في صرف الحوالة", "خطأ" + agen, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void btn_delete_Click(object sender, EventArgs e)
		{
			if (x != 0)
			{
				return;
			}
			agen = 0;
			if (cmb_agents.SelectedIndex > -1)
			{
				cmb_agents.Name = "cmb_to_account";
				if (bl.checkAccountProteced(cmb_agents))
				{
					dtsd = new DataTable();
					dtsd = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + dgv_mixTises.CurrentRow.Cells[23].Value?.ToString() + "' ORDER BY tblLockProsesses. id DESC");
					if (dtsd.Rows.Count > 0)
					{
						MessageBox.Show(" لايمكن الاضافة بهذا التاريخ بسبب قيود اقفال العمليات  ", "صرف حوالة واردة", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
					else if (dgv_mixTises.CurrentRow.Cells[10].Value.ToString() != "غير مصروفة")
					{
						DeleteTransfer();
					}
				}
			}
			else
			{
				MessageBox.Show(" لايمكن اضافة بدون تحديد حساب القبض ", "صرف حوالة واردة", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				dataAcess.Presentation.NativeInputState.Focus(cmb_agents);
			}
		}

		private void btn_refresh_Click(object sender, EventArgs e)
		{
			using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
			getTransfers();
			clear();
		}

		private void button1_Click(object sender, EventArgs e)
		{
		}

		private void button2_Click(object sender, EventArgs e)
		{
		}

		private void chk_hide_CheckedChanged(object sender, EventArgs e)
		{
			getTransfers();
		}

		private void txt_OutgoingNumber_Leave(object sender, EventArgs e)
		{
			((TextBox)sender).BackColor = Color.White;
			ballon.CloseBalloon();
		}

		private void txt_OutgoingNumber_Enter(object sender, EventArgs e)
		{
			TextBox textBox = (TextBox)sender;
			textBox.BackColor = Color.LightSkyBlue;
			textBox.SelectAll();
		}

		private void cmb_type_Leave(object sender, EventArgs e)
		{
			((ComboBox)sender).BackColor = Color.White;
		}

		private void cmb_type_Enter(object sender, EventArgs e)
		{
			ComboBox comboBox = (ComboBox)sender;
			comboBox.BackColor = Color.LightSkyBlue;
		}

		private void txt_amount_KeyPress(object sender, KeyPressEventArgs e)
		{
			TextBox textBox = (TextBox)sender;
			if (!char.IsControl(e.KeyChar))
			{
				if (char.IsDigit(e.KeyChar) || e.KeyChar == '.')
				{
					ballon.CloseBalloon();
					return;
				}
				e.Handled = true;
				ballon.SetBalloonCaption(textBox, "ارقام فقط !!");
				ballon.SetBalloonText(textBox, "لايمكن اضافة حروف في هذا الحقل");
				ballon.ShowBalloon(textBox);
				dataAcess.Presentation.NativeInputState.Focus(textBox);
			}
		}

		private void txt_agent_comm_TextChanged(object sender, EventArgs e)
		{
			tooltipShow(txt_agent_comm);
		}

		private void btn_printall_Click(object sender, EventArgs e)
		{
		}

		private void btn_search_Click(object sender, EventArgs e)
		{
			new frm_Searsh(dgv_mixTises, Ser, Text).ShowDialog();
		}

		private void btn_update_Click(object sender, EventArgs e)
		{
			dtsd = new DataTable();
			dtsd2 = new DataTable();
			dtsd = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + dgv_mixTises.CurrentRow.Cells[23].Value?.ToString() + "' ORDER BY tblLockProsesses. id DESC");
			dtsd2 = Requests.getData("select id,lockdate from tblLockProsesses where lockdate>='" + dtp_date.Value.ToString("M/d/yyyy") + "' ORDER BY tblLockProsesses. id DESC");
			if (dtsd.Rows.Count <= 0 && dtsd2.Rows.Count <= 0)
			{
				if (dgv_mixTises.CurrentRow.Cells[10].Value.ToString() == "غير مصروفة")
				{
					MessageBox.Show(" لايمكن تعديل غير مصروفة  ", "تعديل  ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else if (events.DetectDateTimeFormat(dgv_mixTises.CurrentRow.Cells[23].Value, culturez).ToString("M/d/yyyy") != dtp_date.Value.ToString("M/d/yyyy"))
				{
					if (MessageBox.Show("سيتم استبدال بيانات الحوالة  \n هل  تريد المتابعة؟", "تعديل حوالة واردة", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
					{
						if (!(txt_agent_comm.Text != "0") || !(txt_agent_comm.Text != ""))
						{
							edit();
							return;
						}
						if (cmb_age_com_currency.Text != "" && cmb_age_com_currency.SelectedIndex > -1)
						{
							edit();
							return;
						}
						MessageBox.Show("يجب تحديد عملة العمولة ", "تعديل حوالة واردة", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						dataAcess.Presentation.NativeInputState.Focus(cmb_age_com_currency);
					}
				}
				else if (!(txt_agent_comm.Text != "0") || !(txt_agent_comm.Text != ""))
				{
					edit();
				}
				else if (cmb_age_com_currency.Text != "" && cmb_age_com_currency.SelectedIndex > -1)
				{
					edit();
				}
				else
				{
					MessageBox.Show("يجب تحديد عملة العمولة ", "تعديل حوالة واردة", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					dataAcess.Presentation.NativeInputState.Focus(cmb_age_com_currency);
				}
			}
			else
			{
				MessageBox.Show(" لايمكن اتمام عملية التعديل بسبب قيود اقفال العمليات  ", "تعديل حوالة واردة", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		public void edit()
		{
			try
			{
				SaveDelivery(true);
				getColumnsName();
				getNewValue();
				Program.dal.insertAll_intoHistory(rowIndex, "تعديل", "صرف حوالة", colName, cellsValue, cellsNewValues, DateTime.Now.ToString("M/d/yyyy", culturez), clsSettings.userID.ToString(), DateTime.Now.ToString());
				MessageBox.Show("تمت العملية بنجاح", "تعديل ", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "حوالة واردة", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		public DataTable gets()
		{
			try
			{
				string query = "select * from vewdeliveringtransfers where id=" + txt_general_number.Text;
				dtsd = new DataTable();
				dtsd = Requests.getData(query);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			return dtsd;
		}

		private void btn_out_Click(object sender, EventArgs e)
		{
		}

		private void frm_DeliveringTransfers_MaximumSizeChanged(object sender, EventArgs e)
		{
		}

		private void frm_DeliveringTransfers_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		private void cmb_incommingAccount_Click(object sender, EventArgs e)
		{
			try
			{
				if (click == 2 && clickSecond == Convert.ToInt16(DateTime.Now.Second))
				{
					click = 1;
					new frm_SearshAccount(((ComboBox)sender).Text, sender).ShowDialog();
				}
				else
				{
					click = 2;
					clickSecond = Convert.ToInt16(DateTime.Now.Second);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public void chk()
		{
			if (chk_byAgent.Checked && cmb_incommingAccount.Text != "")
			{
				agents = " and [الوكيل]='" + cmb_incommingAccount.Text + "' ";
			}
			else
			{
				agents = "";
			}
			if (chkShows.Checked)
			{
				dateType = "  [تاريخ الصرف]='" + dtp2.Value.Date.ToString("M/d/yyyy") + "' and [طريقة الصرف]<>N'غير مصروفة' ";
			}
			else
			{
				dateType = " [طريقة الصرف]=N'غير مصروفة' ";
			}
		}

		private void dgv_mixTises_SelectionChanged(object sender, EventArgs e)
		{
			if (z == 1)
			{
				select();
			}
		}

		private void cmb_age_com_currency_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void groupBox1_Enter(object sender, EventArgs e)
		{
		}

		private void dgv_mixTises_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		private void cmb_DeliveringMethod_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void groupBox7_Enter(object sender, EventArgs e)
		{
		}

		private void chk_byUser_CheckedChanged(object sender, EventArgs e)
		{
			getTransfers();
		}

		private void chk_byAgent_CheckedChanged(object sender, EventArgs e)
		{
			getTransfers();
		}

		private void txt_senderTell_TextChanged(object sender, EventArgs e)
		{
		}

		private void panelEx1_Click(object sender, EventArgs e)
		{
		}

		private void chkShows_CheckedChanged(object sender, EventArgs e)
		{
			if (chkShows.Checked)
			{
				dtp2.Visible = true;
				btn_add.Enabled = false;
			}
			else
			{
				btn_add.Enabled = true;
				dtp2.Visible = false;
			}
			dgv_mixTises.ClearSelection();
			getTransfers();
		}

		private void timer1_Tick(object sender, EventArgs e)
		{
			if (xTimer < 4)
			{
				if (!Gp.Visible)
				{
					Gp.Visible = true;
				}
				else
				{
					Gp.Visible = false;
				}
			}
			else
			{
				Gp.Visible = false;
				timer1.Stop();
			}
			xTimer++;
		}

		private void txt_general_number_TextChanged(object sender, EventArgs e)
		{
			if (txt_general_number.Text == "")
			{
				btn_add.Enabled = false;
			}
			else
			{
				btn_add.Enabled = true;
			}
		}

		private void cmb_DeliveringMethod_SelectedValueChanged(object sender, EventArgs e)
		{
			if (cmb_DeliveringMethod.SelectedIndex == 0)
			{
				cmb_agents.DataSource = dtFounds;
				cmb_agents.DisplayMember = dtFounds.Columns[2].ToString();
				cmb_agents.ValueMember = dtFounds.Columns[0].ToString();
			}
			else if (cmb_DeliveringMethod.SelectedIndex == 3)
			{
				cmb_agents.DataSource = null;
				cmb_agents.Text = "";
			}
			else
			{
				cmb_agents.DataSource = dtAccounts;
				cmb_agents.DisplayMember = dtAccounts.Columns[2].ToString();
				cmb_agents.ValueMember = dtAccounts.Columns[0].ToString();
			}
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
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
			this.cmb_agents = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.txt_OutgoingNotes = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.cmb_currency = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.txt_amount = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.cmb_source = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.cmb_incommingAccount = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.txt_inCommingNumber = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.txt_incommingNotes = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.cmb_type = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.txt_sNumber = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.txt_reciveName = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.txt_agent_comm = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.txt_senderName = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.cmb_age_com_currency = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.Gp = new DevComponents.DotNetBar.Controls.GroupPanel();
			this.label12 = new System.Windows.Forms.Label();
			this.dtp_date = new System.Windows.Forms.DateTimePicker();
			this.cmb_DeliveringMethod = new DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.chkShows = new DevComponents.DotNetBar.Controls.CheckBoxX();
			this.chk_byAgent = new DevComponents.DotNetBar.Controls.CheckBoxX();
			this.dtp2 = new System.Windows.Forms.DateTimePicker();
			this.btn_add = new System.Windows.Forms.Button();
			this.btn_update = new System.Windows.Forms.Button();
			this.btn_search = new System.Windows.Forms.Button();
			this.btn_Excet = new System.Windows.Forms.Button();
			this.btn_delete = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.btn_printall = new System.Windows.Forms.Button();
			this.btn_refresh = new System.Windows.Forms.Button();
			this.txt_general_number = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.txt_date = new DevComponents.DotNetBar.Controls.TextBoxX();
			this.ballon = new DevComponents.DotNetBar.BalloonTip();
			this.timer1 = new System.Windows.Forms.Timer(this.components);
			this.groupBox7 = new System.Windows.Forms.GroupBox();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.label1 = new System.Windows.Forms.Label();
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			this.groupBox6 = new System.Windows.Forms.GroupBox();
			this.label15 = new System.Windows.Forms.Label();
			this.label19 = new System.Windows.Forms.Label();
			this.groupBox5 = new System.Windows.Forms.GroupBox();
			this.panelEx5 = new DevComponents.DotNetBar.PanelEx();
			this.label37 = new System.Windows.Forms.Label();
			this.label38 = new System.Windows.Forms.Label();
			this.label41 = new System.Windows.Forms.Label();
			this.label42 = new System.Windows.Forms.Label();
			this.label43 = new System.Windows.Forms.Label();
			this.label40 = new System.Windows.Forms.Label();
			this.label44 = new System.Windows.Forms.Label();
			this.groupBox4 = new System.Windows.Forms.GroupBox();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.panelEx6 = new DevComponents.DotNetBar.PanelEx();
			this.label29 = new System.Windows.Forms.Label();
			this.label30 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.label31 = new System.Windows.Forms.Label();
			this.label34 = new System.Windows.Forms.Label();
			this.label35 = new System.Windows.Forms.Label();
			this.label36 = new System.Windows.Forms.Label();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.panelEx7 = new DevComponents.DotNetBar.PanelEx();
			this.label25 = new System.Windows.Forms.Label();
			this.label26 = new System.Windows.Forms.Label();
			this.label28 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label24 = new System.Windows.Forms.Label();
			this.label23 = new System.Windows.Forms.Label();
			this.label20 = new System.Windows.Forms.Label();
			this.label45 = new System.Windows.Forms.Label();
			this.dgv_mixTises = new System.Windows.Forms.DataGridView();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.Gp.SuspendLayout();
			this.groupBox7.SuspendLayout();
			this.groupBox2.SuspendLayout();
			this.groupBox6.SuspendLayout();
			this.groupBox5.SuspendLayout();
			this.groupBox4.SuspendLayout();
			this.groupBox1.SuspendLayout();
			this.groupBox3.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dgv_mixTises).BeginInit();
			this.tableLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
			this.cmb_agents.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_agents.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_agents.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_agents.DisplayMember = "Text";
			this.cmb_agents.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_agents.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_agents.FocusHighlightEnabled = true;
			this.cmb_agents.Font = new System.Drawing.Font("Tahoma", 8f);
			this.cmb_agents.FormattingEnabled = true;
			this.cmb_agents.ItemHeight = 22;
			this.cmb_agents.Location = new System.Drawing.Point(24, 114);
			this.cmb_agents.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.cmb_agents.Name = "cmb_agents";
			this.cmb_agents.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_agents.Size = new System.Drawing.Size(433, 28);
			this.cmb_agents.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_agents.TabIndex = 14;
			this.cmb_agents.Enter += new System.EventHandler(cmb_type_Enter);
			this.cmb_agents.Leave += new System.EventHandler(cmb_type_Leave);
			this.txt_OutgoingNotes.Border.Class = "TextBoxBorder";
			this.txt_OutgoingNotes.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_OutgoingNotes.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_OutgoingNotes.FocusHighlightEnabled = true;
			this.txt_OutgoingNotes.Font = new System.Drawing.Font("Tahoma", 8f);
			this.txt_OutgoingNotes.Location = new System.Drawing.Point(24, 188);
			this.txt_OutgoingNotes.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txt_OutgoingNotes.Multiline = true;
			this.txt_OutgoingNotes.Name = "txt_OutgoingNotes";
			this.txt_OutgoingNotes.PreventEnterBeep = true;
			this.txt_OutgoingNotes.Size = new System.Drawing.Size(434, 31);
			this.txt_OutgoingNotes.TabIndex = 17;
			this.txt_OutgoingNotes.Enter += new System.EventHandler(txt_OutgoingNumber_Enter);
			this.txt_OutgoingNotes.Leave += new System.EventHandler(txt_OutgoingNumber_Leave);
			this.cmb_currency.DisabledBackColor = System.Drawing.Color.White;
			this.cmb_currency.DisplayMember = "Text";
			this.cmb_currency.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_currency.Enabled = false;
			this.cmb_currency.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_currency.FocusHighlightEnabled = true;
			this.cmb_currency.Font = new System.Drawing.Font("Tahoma", 8f);
			this.cmb_currency.FormattingEnabled = true;
			this.cmb_currency.ItemHeight = 25;
			this.cmb_currency.Location = new System.Drawing.Point(22, 117);
			this.cmb_currency.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.cmb_currency.Name = "cmb_currency";
			this.cmb_currency.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_currency.Size = new System.Drawing.Size(172, 31);
			this.cmb_currency.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_currency.TabIndex = 8;
			this.cmb_currency.Enter += new System.EventHandler(cmb_type_Enter);
			this.cmb_currency.Leave += new System.EventHandler(cmb_type_Leave);
			this.txt_amount.Border.Class = "TextBoxBorder";
			this.txt_amount.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_amount.Enabled = false;
			this.txt_amount.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_amount.FocusHighlightEnabled = true;
			this.txt_amount.Font = new System.Drawing.Font("Tahoma", 8f);
			this.txt_amount.Location = new System.Drawing.Point(202, 117);
			this.txt_amount.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txt_amount.Multiline = true;
			this.txt_amount.Name = "txt_amount";
			this.txt_amount.PreventEnterBeep = true;
			this.txt_amount.Size = new System.Drawing.Size(262, 31);
			this.txt_amount.TabIndex = 7;
			this.txt_amount.TextChanged += new System.EventHandler(txt_amount_TextChanged);
			this.txt_amount.Enter += new System.EventHandler(txt_OutgoingNumber_Enter);
			this.txt_amount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_amount.Leave += new System.EventHandler(txt_OutgoingNumber_Leave);
			this.cmb_source.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_source.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_source.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_source.DisplayMember = "Text";
			this.cmb_source.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_source.Enabled = false;
			this.cmb_source.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_source.FocusHighlightEnabled = true;
			this.cmb_source.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_source.FormattingEnabled = true;
			this.cmb_source.ItemHeight = 22;
			this.cmb_source.Location = new System.Drawing.Point(24, 156);
			this.cmb_source.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.cmb_source.Name = "cmb_source";
			this.cmb_source.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_source.Size = new System.Drawing.Size(178, 28);
			this.cmb_source.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_source.TabIndex = 4;
			this.cmb_source.Enter += new System.EventHandler(cmb_type_Enter);
			this.cmb_source.Leave += new System.EventHandler(cmb_type_Leave);
			this.cmb_incommingAccount.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_incommingAccount.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_incommingAccount.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_incommingAccount.DisplayMember = "Text";
			this.cmb_incommingAccount.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_incommingAccount.Enabled = false;
			this.cmb_incommingAccount.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_incommingAccount.FocusHighlightEnabled = true;
			this.cmb_incommingAccount.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_incommingAccount.FormattingEnabled = true;
			this.cmb_incommingAccount.ItemHeight = 22;
			this.cmb_incommingAccount.Location = new System.Drawing.Point(24, 119);
			this.cmb_incommingAccount.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.cmb_incommingAccount.Name = "cmb_incommingAccount";
			this.cmb_incommingAccount.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_incommingAccount.Size = new System.Drawing.Size(433, 28);
			this.cmb_incommingAccount.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_incommingAccount.TabIndex = 2;
			this.cmb_incommingAccount.Click += new System.EventHandler(cmb_incommingAccount_Click);
			this.cmb_incommingAccount.Enter += new System.EventHandler(cmb_type_Enter);
			this.cmb_incommingAccount.Leave += new System.EventHandler(cmb_type_Leave);
			this.txt_inCommingNumber.Border.Class = "TextBoxBorder";
			this.txt_inCommingNumber.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_inCommingNumber.Enabled = false;
			this.txt_inCommingNumber.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_inCommingNumber.FocusHighlightEnabled = true;
			this.txt_inCommingNumber.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txt_inCommingNumber.Location = new System.Drawing.Point(24, 82);
			this.txt_inCommingNumber.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txt_inCommingNumber.Multiline = true;
			this.txt_inCommingNumber.Name = "txt_inCommingNumber";
			this.txt_inCommingNumber.PreventEnterBeep = true;
			this.txt_inCommingNumber.Size = new System.Drawing.Size(178, 31);
			this.txt_inCommingNumber.TabIndex = 20;
			this.txt_inCommingNumber.TabStop = false;
			this.txt_inCommingNumber.Enter += new System.EventHandler(txt_OutgoingNumber_Enter);
			this.txt_inCommingNumber.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_inCommingNumber.Leave += new System.EventHandler(txt_OutgoingNumber_Leave);
			this.txt_incommingNotes.Border.Class = "TextBoxBorder";
			this.txt_incommingNotes.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_incommingNotes.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_incommingNotes.FocusHighlightEnabled = true;
			this.txt_incommingNotes.Font = new System.Drawing.Font("Tahoma", 8f);
			this.txt_incommingNotes.Location = new System.Drawing.Point(22, 243);
			this.txt_incommingNotes.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txt_incommingNotes.Multiline = true;
			this.txt_incommingNotes.Name = "txt_incommingNotes";
			this.txt_incommingNotes.PreventEnterBeep = true;
			this.txt_incommingNotes.Size = new System.Drawing.Size(442, 31);
			this.txt_incommingNotes.TabIndex = 11;
			this.txt_incommingNotes.Enter += new System.EventHandler(txt_OutgoingNumber_Enter);
			this.txt_incommingNotes.Leave += new System.EventHandler(txt_OutgoingNumber_Leave);
			this.cmb_type.DisabledBackColor = System.Drawing.Color.White;
			this.cmb_type.DisplayMember = "Text";
			this.cmb_type.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_type.Enabled = false;
			this.cmb_type.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_type.FocusHighlightEnabled = true;
			this.cmb_type.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.cmb_type.FormattingEnabled = true;
			this.cmb_type.ItemHeight = 25;
			this.cmb_type.Location = new System.Drawing.Point(287, 82);
			this.cmb_type.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.cmb_type.Name = "cmb_type";
			this.cmb_type.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_type.Size = new System.Drawing.Size(170, 31);
			this.cmb_type.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_type.TabIndex = 1;
			this.cmb_type.Enter += new System.EventHandler(cmb_type_Enter);
			this.cmb_type.Leave += new System.EventHandler(cmb_type_Leave);
			this.txt_sNumber.Border.Class = "TextBoxBorder";
			this.txt_sNumber.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_sNumber.Enabled = false;
			this.txt_sNumber.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_sNumber.FocusHighlightEnabled = true;
			this.txt_sNumber.Font = new System.Drawing.Font("Tahoma", 8f);
			this.txt_sNumber.Location = new System.Drawing.Point(318, 75);
			this.txt_sNumber.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txt_sNumber.Multiline = true;
			this.txt_sNumber.Name = "txt_sNumber";
			this.txt_sNumber.PreventEnterBeep = true;
			this.txt_sNumber.Size = new System.Drawing.Size(139, 31);
			this.txt_sNumber.TabIndex = 9;
			this.txt_sNumber.TabStop = false;
			this.txt_sNumber.Enter += new System.EventHandler(txt_OutgoingNumber_Enter);
			this.txt_sNumber.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_sNumber.Leave += new System.EventHandler(txt_OutgoingNumber_Leave);
			this.txt_reciveName.Border.Class = "TextBoxBorder";
			this.txt_reciveName.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_reciveName.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_reciveName.FocusHighlightEnabled = true;
			this.txt_reciveName.Font = new System.Drawing.Font("Tahoma", 8f);
			this.txt_reciveName.Location = new System.Drawing.Point(22, 160);
			this.txt_reciveName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txt_reciveName.Multiline = true;
			this.txt_reciveName.Name = "txt_reciveName";
			this.txt_reciveName.PreventEnterBeep = true;
			this.txt_reciveName.Size = new System.Drawing.Size(442, 31);
			this.txt_reciveName.TabIndex = 9;
			this.txt_reciveName.Enter += new System.EventHandler(txt_OutgoingNumber_Enter);
			this.txt_reciveName.Leave += new System.EventHandler(txt_OutgoingNumber_Leave);
			this.txt_agent_comm.Border.Class = "TextBoxBorder";
			this.txt_agent_comm.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_agent_comm.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_agent_comm.FocusHighlightEnabled = true;
			this.txt_agent_comm.Font = new System.Drawing.Font("Tahoma", 8f);
			this.txt_agent_comm.Location = new System.Drawing.Point(318, 151);
			this.txt_agent_comm.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txt_agent_comm.Multiline = true;
			this.txt_agent_comm.Name = "txt_agent_comm";
			this.txt_agent_comm.PreventEnterBeep = true;
			this.txt_agent_comm.Size = new System.Drawing.Size(139, 31);
			this.txt_agent_comm.TabIndex = 15;
			this.txt_agent_comm.TextChanged += new System.EventHandler(txt_agent_comm_TextChanged);
			this.txt_agent_comm.Enter += new System.EventHandler(txt_OutgoingNumber_Enter);
			this.txt_agent_comm.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_agent_comm.Leave += new System.EventHandler(txt_OutgoingNumber_Leave);
			this.txt_senderName.Border.Class = "TextBoxBorder";
			this.txt_senderName.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_senderName.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_senderName.FocusHighlightEnabled = true;
			this.txt_senderName.Font = new System.Drawing.Font("Tahoma", 8f);
			this.txt_senderName.Location = new System.Drawing.Point(22, 202);
			this.txt_senderName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txt_senderName.Multiline = true;
			this.txt_senderName.Name = "txt_senderName";
			this.txt_senderName.PreventEnterBeep = true;
			this.txt_senderName.Size = new System.Drawing.Size(442, 31);
			this.txt_senderName.TabIndex = 10;
			this.txt_senderName.Enter += new System.EventHandler(txt_OutgoingNumber_Enter);
			this.txt_senderName.Leave += new System.EventHandler(txt_OutgoingNumber_Leave);
			this.cmb_age_com_currency.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_age_com_currency.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_age_com_currency.DisabledBackColor = System.Drawing.Color.FromArgb(128, 255, 128);
			this.cmb_age_com_currency.DisplayMember = "Text";
			this.cmb_age_com_currency.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_age_com_currency.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_age_com_currency.FocusHighlightEnabled = true;
			this.cmb_age_com_currency.Font = new System.Drawing.Font("Tahoma", 8f);
			this.cmb_age_com_currency.FormattingEnabled = true;
			this.cmb_age_com_currency.ItemHeight = 22;
			this.cmb_age_com_currency.Location = new System.Drawing.Point(24, 151);
			this.cmb_age_com_currency.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.cmb_age_com_currency.Name = "cmb_age_com_currency";
			this.cmb_age_com_currency.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_age_com_currency.Size = new System.Drawing.Size(154, 28);
			this.cmb_age_com_currency.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_age_com_currency.TabIndex = 16;
			this.cmb_age_com_currency.SelectedIndexChanged += new System.EventHandler(cmb_age_com_currency_SelectedIndexChanged);
			this.cmb_age_com_currency.Enter += new System.EventHandler(cmb_type_Enter);
			this.cmb_age_com_currency.Leave += new System.EventHandler(cmb_type_Leave);
			this.Gp.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.Gp.CanvasColor = System.Drawing.SystemColors.Control;
			this.Gp.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
			this.Gp.Controls.Add(this.label12);
			this.Gp.DisabledBackColor = System.Drawing.Color.Empty;
			this.Gp.Location = new System.Drawing.Point(430, 240);
			this.Gp.Margin = new System.Windows.Forms.Padding(4);
			this.Gp.Name = "Gp";
			this.Gp.Size = new System.Drawing.Size(366, 68);
			this.Gp.Style.BackColor = System.Drawing.Color.DarkRed;
			this.Gp.Style.BackColor2 = System.Drawing.Color.DarkRed;
			this.Gp.Style.BackColorGradientAngle = 255;
			this.Gp.Style.BackColorGradientType = DevComponents.DotNetBar.eGradientType.Radial;
			this.Gp.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid;
			this.Gp.Style.BorderBottomWidth = 1;
			this.Gp.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.Gp.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid;
			this.Gp.Style.BorderLeftWidth = 1;
			this.Gp.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid;
			this.Gp.Style.BorderRightWidth = 1;
			this.Gp.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
			this.Gp.Style.BorderTopWidth = 1;
			this.Gp.Style.CornerDiameter = 15;
			this.Gp.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded;
			this.Gp.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center;
			this.Gp.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.Gp.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near;
			this.Gp.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.Gp.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.Gp.TabIndex = 113;
			this.Gp.Visible = false;
			this.label12.BackColor = System.Drawing.Color.DarkRed;
			this.label12.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label12.Font = new System.Drawing.Font("Tahoma", 11f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.label12.ForeColor = System.Drawing.Color.White;
			this.label12.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label12.Location = new System.Drawing.Point(0, 0);
			this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label12.Name = "label12";
			this.label12.Size = new System.Drawing.Size(350, 52);
			this.label12.TabIndex = 0;
			this.label12.Text = "تمت عملية صرف الحوالة بنجاح";
			this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.dtp_date.Font = new System.Drawing.Font("Tahoma", 9f);
			this.dtp_date.Location = new System.Drawing.Point(22, 72);
			this.dtp_date.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.dtp_date.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp_date.Name = "dtp_date";
			this.dtp_date.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp_date.Size = new System.Drawing.Size(174, 29);
			this.dtp_date.TabIndex = 6;
			this.dtp_date.TabStop = false;
			this.cmb_DeliveringMethod.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmb_DeliveringMethod.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmb_DeliveringMethod.DisabledBackColor = System.Drawing.Color.White;
			this.cmb_DeliveringMethod.DisplayMember = "Text";
			this.cmb_DeliveringMethod.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmb_DeliveringMethod.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.cmb_DeliveringMethod.FocusHighlightEnabled = true;
			this.cmb_DeliveringMethod.Font = new System.Drawing.Font("Tahoma", 8f);
			this.cmb_DeliveringMethod.FormattingEnabled = true;
			this.cmb_DeliveringMethod.ItemHeight = 22;
			this.cmb_DeliveringMethod.Location = new System.Drawing.Point(24, 78);
			this.cmb_DeliveringMethod.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.cmb_DeliveringMethod.Name = "cmb_DeliveringMethod";
			this.cmb_DeliveringMethod.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmb_DeliveringMethod.Size = new System.Drawing.Size(154, 28);
			this.cmb_DeliveringMethod.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.cmb_DeliveringMethod.TabIndex = 13;
			this.cmb_DeliveringMethod.SelectedIndexChanged += new System.EventHandler(cmb_DeliveringMethod_SelectedIndexChanged);
			this.cmb_DeliveringMethod.SelectedValueChanged += new System.EventHandler(cmb_DeliveringMethod_SelectedValueChanged);
			this.cmb_DeliveringMethod.Enter += new System.EventHandler(cmb_type_Enter);
			this.cmb_DeliveringMethod.Leave += new System.EventHandler(cmb_type_Leave);
			this.chkShows.AutoSize = true;
			this.chkShows.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.chkShows.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.chkShows.Location = new System.Drawing.Point(230, 119);
			this.chkShows.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.chkShows.Name = "chkShows";
			this.chkShows.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.chkShows.Size = new System.Drawing.Size(172, 24);
			this.chkShows.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.chkShows.TabIndex = 568;
			this.chkShows.Text = "عرض المصروفة بتاريخ";
			this.chkShows.TextColor = System.Drawing.Color.Black;
			this.chkShows.CheckedChanged += new System.EventHandler(chkShows_CheckedChanged);
			this.chk_byAgent.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.chk_byAgent.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.chk_byAgent.Location = new System.Drawing.Point(453, 114);
			this.chk_byAgent.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.chk_byAgent.Name = "chk_byAgent";
			this.chk_byAgent.Size = new System.Drawing.Size(132, 33);
			this.chk_byAgent.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
			this.chk_byAgent.TabIndex = 568;
			this.chk_byAgent.Text = "عرض بالوكيل";
			this.chk_byAgent.TextColor = System.Drawing.Color.Black;
			this.chk_byAgent.CheckedChanged += new System.EventHandler(chk_byAgent_CheckedChanged);
			this.dtp2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.dtp2.Location = new System.Drawing.Point(10, 116);
			this.dtp2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.dtp2.MinDate = global::dataAcess.dataTypes.LegacyDatePickerMinimum;
			this.dtp2.Name = "dtp2";
			this.dtp2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.dtp2.Size = new System.Drawing.Size(213, 27);
			this.dtp2.TabIndex = 564;
			this.dtp2.TabStop = false;
			this.dtp2.Visible = false;
			this.btn_add.Enabled = false;
			this.btn_add.Font = new System.Drawing.Font("Tahoma", 7f);
			this.btn_add.Image = Station_System.Properties.Resources.OK1;
			this.btn_add.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_add.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_add.Location = new System.Drawing.Point(454, 16);
			this.btn_add.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.btn_add.Name = "btn_add";
			this.btn_add.Size = new System.Drawing.Size(139, 46);
			this.btn_add.TabIndex = 19;
			this.btn_add.TabStop = false;
			this.btn_add.Text = "صرف الحوالة";
			this.btn_add.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_add.UseVisualStyleBackColor = true;
			this.btn_add.Click += new System.EventHandler(btn_add_Click);
			this.btn_update.Enabled = false;
			this.btn_update.Font = new System.Drawing.Font("Tahoma", 7f);
			this.btn_update.Image = Station_System.Properties.Resources.Save1;
			this.btn_update.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_update.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_update.Location = new System.Drawing.Point(308, 16);
			this.btn_update.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.btn_update.Name = "btn_update";
			this.btn_update.Size = new System.Drawing.Size(146, 46);
			this.btn_update.TabIndex = 20;
			this.btn_update.TabStop = false;
			this.btn_update.Text = "تعـــديل";
			this.btn_update.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_update.UseVisualStyleBackColor = true;
			this.btn_update.Click += new System.EventHandler(btn_update_Click);
			this.btn_search.Font = new System.Drawing.Font("Tahoma", 7f);
			this.btn_search.Image = Station_System.Properties.Resources.Zoom;
			this.btn_search.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_search.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_search.Location = new System.Drawing.Point(454, 63);
			this.btn_search.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.btn_search.Name = "btn_search";
			this.btn_search.Size = new System.Drawing.Size(139, 46);
			this.btn_search.TabIndex = 23;
			this.btn_search.TabStop = false;
			this.btn_search.Text = "بحــــث";
			this.btn_search.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_search.UseVisualStyleBackColor = true;
			this.btn_search.Click += new System.EventHandler(btn_search_Click);
			this.btn_Excet.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.btn_Excet.Font = new System.Drawing.Font("Tahoma", 7f);
			this.btn_Excet.Image = Station_System.Properties.Resources.Exit;
			this.btn_Excet.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_Excet.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_Excet.Location = new System.Drawing.Point(3, 63);
			this.btn_Excet.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.btn_Excet.Name = "btn_Excet";
			this.btn_Excet.Size = new System.Drawing.Size(139, 46);
			this.btn_Excet.TabIndex = 26;
			this.btn_Excet.TabStop = false;
			this.btn_Excet.Text = "خـــروج";
			this.btn_Excet.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_Excet.UseVisualStyleBackColor = true;
			this.btn_Excet.Click += new System.EventHandler(btn_Excet_Click);
			this.btn_delete.Enabled = false;
			this.btn_delete.Font = new System.Drawing.Font("Tahoma", 7f);
			this.btn_delete.Image = Station_System.Properties.Resources.No1;
			this.btn_delete.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_delete.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_delete.Location = new System.Drawing.Point(142, 16);
			this.btn_delete.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.btn_delete.Name = "btn_delete";
			this.btn_delete.Size = new System.Drawing.Size(166, 46);
			this.btn_delete.TabIndex = 20;
			this.btn_delete.TabStop = false;
			this.btn_delete.Text = "الغاء صرف الحوالة";
			this.btn_delete.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_delete.UseVisualStyleBackColor = true;
			this.btn_delete.Click += new System.EventHandler(btn_delete_Click);
			this.button1.Enabled = false;
			this.button1.Font = new System.Drawing.Font("Tahoma", 7f);
			this.button1.Image = Station_System.Properties.Resources.Print1;
			this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button1.Location = new System.Drawing.Point(142, 63);
			this.button1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(166, 46);
			this.button1.TabIndex = 25;
			this.button1.TabStop = false;
			this.button1.Text = "طباعة السند";
			this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(btn_printall_Click);
			this.btn_printall.Enabled = false;
			this.btn_printall.Font = new System.Drawing.Font("Tahoma", 7f);
			this.btn_printall.Image = Station_System.Properties.Resources.Print1;
			this.btn_printall.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_printall.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_printall.Location = new System.Drawing.Point(308, 63);
			this.btn_printall.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.btn_printall.Name = "btn_printall";
			this.btn_printall.Size = new System.Drawing.Size(146, 46);
			this.btn_printall.TabIndex = 24;
			this.btn_printall.TabStop = false;
			this.btn_printall.Text = "طباعة الكل";
			this.btn_printall.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_printall.UseVisualStyleBackColor = true;
			this.btn_printall.Click += new System.EventHandler(btn_printall_Click);
			this.btn_refresh.Font = new System.Drawing.Font("Tahoma", 7f);
			this.btn_refresh.Image = Station_System.Properties.Resources.Sync1;
			this.btn_refresh.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_refresh.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_refresh.Location = new System.Drawing.Point(3, 16);
			this.btn_refresh.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.btn_refresh.Name = "btn_refresh";
			this.btn_refresh.Size = new System.Drawing.Size(139, 46);
			this.btn_refresh.TabIndex = 22;
			this.btn_refresh.TabStop = false;
			this.btn_refresh.Text = "تحديث";
			this.btn_refresh.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_refresh.UseVisualStyleBackColor = true;
			this.btn_refresh.Click += new System.EventHandler(btn_refresh_Click);
			this.txt_general_number.Border.Class = "TextBoxBorder";
			this.txt_general_number.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_general_number.Enabled = false;
			this.txt_general_number.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_general_number.FocusHighlightEnabled = true;
			this.txt_general_number.Font = new System.Drawing.Font("Tahoma", 8f);
			this.txt_general_number.Location = new System.Drawing.Point(202, 72);
			this.txt_general_number.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txt_general_number.Multiline = true;
			this.txt_general_number.Name = "txt_general_number";
			this.txt_general_number.PreventEnterBeep = true;
			this.txt_general_number.Size = new System.Drawing.Size(262, 31);
			this.txt_general_number.TabIndex = 158;
			this.txt_general_number.TabStop = false;
			this.txt_general_number.TextChanged += new System.EventHandler(txt_general_number_TextChanged);
			this.txt_general_number.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_date.Border.Class = "TextBoxBorder";
			this.txt_date.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
			this.txt_date.Enabled = false;
			this.txt_date.FocusHighlightColor = System.Drawing.Color.LightGreen;
			this.txt_date.FocusHighlightEnabled = true;
			this.txt_date.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.txt_date.Location = new System.Drawing.Point(287, 153);
			this.txt_date.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txt_date.Multiline = true;
			this.txt_date.Name = "txt_date";
			this.txt_date.PreventEnterBeep = true;
			this.txt_date.Size = new System.Drawing.Size(170, 31);
			this.txt_date.TabIndex = 3;
			this.txt_date.TabStop = false;
			this.txt_date.Enter += new System.EventHandler(txt_OutgoingNumber_Enter);
			this.txt_date.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txt_amount_KeyPress);
			this.txt_date.Leave += new System.EventHandler(txt_OutgoingNumber_Leave);
			this.ballon.AutoCloseTimeOut = 15;
			this.ballon.CaptionImage = Station_System.Properties.Resources.Info;
			this.ballon.DefaultBalloonWidth = 60;
			this.ballon.MinimumBalloonWidth = 40;
			this.ballon.ShowAlways = true;
			this.ballon.ShowBalloonOnFocus = true;
			this.timer1.Interval = 600;
			this.timer1.Tick += new System.EventHandler(timer1_Tick);
			this.groupBox7.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.groupBox7.Controls.Add(this.Gp);
			this.groupBox7.Controls.Add(this.panelEx2);
			this.groupBox7.Controls.Add(this.label1);
			this.groupBox7.Controls.Add(this.groupBox2);
			this.groupBox7.Controls.Add(this.groupBox4);
			this.groupBox7.Font = new System.Drawing.Font("Tahoma", 7f);
			this.groupBox7.Location = new System.Drawing.Point(355, 3);
			this.groupBox7.Name = "groupBox7";
			this.groupBox7.Size = new System.Drawing.Size(1215, 523);
			this.groupBox7.TabIndex = 247;
			this.groupBox7.TabStop = false;
			this.groupBox7.Enter += new System.EventHandler(groupBox7_Enter);
			this.panelEx2.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.panelEx2.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx2.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.panelEx2.Location = new System.Drawing.Point(3, 20);
			this.panelEx2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.panelEx2.Name = "panelEx2";
			this.panelEx2.Size = new System.Drawing.Size(1209, 40);
			this.panelEx2.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx2.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.panelEx2.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx2.Style.BackgroundImage = Station_System.Properties.Resources.inner;
			this.panelEx2.Style.BackgroundImageAlpha = 0;
			this.panelEx2.Style.BackgroundImagePosition = DevComponents.DotNetBar.eBackgroundImagePosition.Tile;
			this.panelEx2.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx2.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx2.Style.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.panelEx2.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx2.Style.GradientAngle = 200;
			this.panelEx2.Style.UseMnemonic = false;
			this.panelEx2.TabIndex = 245;
			this.panelEx2.Text = "صرف الحوالات الواردة";
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label1.ForeColor = System.Drawing.Color.Black;
			this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label1.Location = new System.Drawing.Point(793, 41);
			this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(65, 17);
			this.label1.TabIndex = 101;
			this.label1.Text = "المجموعة";
			this.groupBox2.Controls.Add(this.groupBox6);
			this.groupBox2.Controls.Add(this.groupBox5);
			this.groupBox2.Location = new System.Drawing.Point(6, 40);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Padding = new System.Windows.Forms.Padding(3, 0, 3, 3);
			this.groupBox2.Size = new System.Drawing.Size(602, 469);
			this.groupBox2.TabIndex = 13;
			this.groupBox2.TabStop = false;
			this.groupBox6.Controls.Add(this.dtp2);
			this.groupBox6.Controls.Add(this.chkShows);
			this.groupBox6.Controls.Add(this.chk_byAgent);
			this.groupBox6.Controls.Add(this.btn_add);
			this.groupBox6.Controls.Add(this.label15);
			this.groupBox6.Controls.Add(this.btn_delete);
			this.groupBox6.Controls.Add(this.btn_search);
			this.groupBox6.Controls.Add(this.btn_update);
			this.groupBox6.Controls.Add(this.btn_Excet);
			this.groupBox6.Controls.Add(this.button1);
			this.groupBox6.Controls.Add(this.label19);
			this.groupBox6.Controls.Add(this.btn_printall);
			this.groupBox6.Controls.Add(this.btn_refresh);
			this.groupBox6.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.groupBox6.Font = new System.Drawing.Font("Tahoma", 7f);
			this.groupBox6.Location = new System.Drawing.Point(3, 311);
			this.groupBox6.Margin = new System.Windows.Forms.Padding(0);
			this.groupBox6.Name = "groupBox6";
			this.groupBox6.Size = new System.Drawing.Size(596, 155);
			this.groupBox6.TabIndex = 18;
			this.groupBox6.TabStop = false;
			this.label15.AutoSize = true;
			this.label15.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label15.ForeColor = System.Drawing.Color.Black;
			this.label15.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label15.Location = new System.Drawing.Point(795, 79);
			this.label15.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label15.Name = "label15";
			this.label15.Size = new System.Drawing.Size(63, 17);
			this.label15.TabIndex = 101;
			this.label15.Text = "الحســاب";
			this.label19.AutoSize = true;
			this.label19.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label19.ForeColor = System.Drawing.Color.Black;
			this.label19.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label19.Location = new System.Drawing.Point(793, 41);
			this.label19.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label19.Name = "label19";
			this.label19.Size = new System.Drawing.Size(65, 17);
			this.label19.TabIndex = 101;
			this.label19.Text = "المجموعة";
			this.groupBox5.Controls.Add(this.dtp_date);
			this.groupBox5.Controls.Add(this.txt_amount);
			this.groupBox5.Controls.Add(this.panelEx5);
			this.groupBox5.Controls.Add(this.label37);
			this.groupBox5.Controls.Add(this.txt_incommingNotes);
			this.groupBox5.Controls.Add(this.txt_senderName);
			this.groupBox5.Controls.Add(this.txt_general_number);
			this.groupBox5.Controls.Add(this.label38);
			this.groupBox5.Controls.Add(this.label41);
			this.groupBox5.Controls.Add(this.label42);
			this.groupBox5.Controls.Add(this.txt_reciveName);
			this.groupBox5.Controls.Add(this.label43);
			this.groupBox5.Controls.Add(this.label40);
			this.groupBox5.Controls.Add(this.label44);
			this.groupBox5.Controls.Add(this.cmb_currency);
			this.groupBox5.Dock = System.Windows.Forms.DockStyle.Top;
			this.groupBox5.Font = new System.Drawing.Font("Tahoma", 7f);
			this.groupBox5.Location = new System.Drawing.Point(3, 17);
			this.groupBox5.Margin = new System.Windows.Forms.Padding(0);
			this.groupBox5.Name = "groupBox5";
			this.groupBox5.Size = new System.Drawing.Size(596, 290);
			this.groupBox5.TabIndex = 5;
			this.groupBox5.TabStop = false;
			this.panelEx5.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx5.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.panelEx5.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx5.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx5.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.panelEx5.Location = new System.Drawing.Point(3, 20);
			this.panelEx5.Margin = new System.Windows.Forms.Padding(3, 6, 3, 4);
			this.panelEx5.Name = "panelEx5";
			this.panelEx5.Size = new System.Drawing.Size(590, 40);
			this.panelEx5.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx5.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.panelEx5.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx5.Style.BackgroundImage = Station_System.Properties.Resources.inner;
			this.panelEx5.Style.BackgroundImageAlpha = 60;
			this.panelEx5.Style.BackgroundImagePosition = DevComponents.DotNetBar.eBackgroundImagePosition.Tile;
			this.panelEx5.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx5.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx5.Style.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.panelEx5.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx5.Style.GradientAngle = 200;
			this.panelEx5.Style.UseMnemonic = false;
			this.panelEx5.TabIndex = 241;
			this.panelEx5.Text = "بيـــــانات الحوالة";
			this.label37.AutoSize = true;
			this.label37.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label37.ForeColor = System.Drawing.Color.Black;
			this.label37.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label37.Location = new System.Drawing.Point(795, 79);
			this.label37.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label37.Name = "label37";
			this.label37.Size = new System.Drawing.Size(63, 17);
			this.label37.TabIndex = 101;
			this.label37.Text = "الحســاب";
			this.label38.AutoSize = true;
			this.label38.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label38.ForeColor = System.Drawing.Color.Black;
			this.label38.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label38.Location = new System.Drawing.Point(793, 41);
			this.label38.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label38.Name = "label38";
			this.label38.Size = new System.Drawing.Size(65, 17);
			this.label38.TabIndex = 101;
			this.label38.Text = "المجموعة";
			this.label41.AutoSize = true;
			this.label41.Font = new System.Drawing.Font("Tahoma", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label41.ForeColor = System.Drawing.Color.Black;
			this.label41.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label41.Location = new System.Drawing.Point(469, 248);
			this.label41.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label41.Name = "label41";
			this.label41.Size = new System.Drawing.Size(68, 19);
			this.label41.TabIndex = 0;
			this.label41.Text = "ملاحظات";
			this.label42.AutoSize = true;
			this.label42.Font = new System.Drawing.Font("Tahoma", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label42.ForeColor = System.Drawing.Color.Black;
			this.label42.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label42.Location = new System.Drawing.Point(469, 207);
			this.label42.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label42.Name = "label42";
			this.label42.Size = new System.Drawing.Size(63, 19);
			this.label42.TabIndex = 0;
			this.label42.Text = "المرسل";
			this.label43.AutoSize = true;
			this.label43.Font = new System.Drawing.Font("Tahoma", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label43.ForeColor = System.Drawing.Color.Black;
			this.label43.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label43.Location = new System.Drawing.Point(469, 166);
			this.label43.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label43.Name = "label43";
			this.label43.Size = new System.Drawing.Size(68, 19);
			this.label43.TabIndex = 0;
			this.label43.Text = "المستلم";
			this.label40.AutoSize = true;
			this.label40.Font = new System.Drawing.Font("Tahoma", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label40.ForeColor = System.Drawing.Color.Black;
			this.label40.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label40.Location = new System.Drawing.Point(469, 79);
			this.label40.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label40.Name = "label40";
			this.label40.Size = new System.Drawing.Size(79, 19);
			this.label40.TabIndex = 0;
			this.label40.Text = "الرقم العام";
			this.label44.AutoSize = true;
			this.label44.Font = new System.Drawing.Font("Tahoma", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label44.ForeColor = System.Drawing.Color.Black;
			this.label44.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label44.Location = new System.Drawing.Point(469, 125);
			this.label44.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label44.Name = "label44";
			this.label44.Size = new System.Drawing.Size(82, 19);
			this.label44.TabIndex = 0;
			this.label44.Text = "ملغ الحوالة";
			this.groupBox4.Controls.Add(this.groupBox1);
			this.groupBox4.Controls.Add(this.groupBox3);
			this.groupBox4.Location = new System.Drawing.Point(605, 40);
			this.groupBox4.Name = "groupBox4";
			this.groupBox4.Padding = new System.Windows.Forms.Padding(3, 0, 3, 3);
			this.groupBox4.Size = new System.Drawing.Size(602, 469);
			this.groupBox4.TabIndex = 0;
			this.groupBox4.TabStop = false;
			this.groupBox1.Controls.Add(this.panelEx6);
			this.groupBox1.Controls.Add(this.label29);
			this.groupBox1.Controls.Add(this.label30);
			this.groupBox1.Controls.Add(this.label5);
			this.groupBox1.Controls.Add(this.label31);
			this.groupBox1.Controls.Add(this.cmb_type);
			this.groupBox1.Controls.Add(this.label34);
			this.groupBox1.Controls.Add(this.label35);
			this.groupBox1.Controls.Add(this.label36);
			this.groupBox1.Controls.Add(this.txt_inCommingNumber);
			this.groupBox1.Controls.Add(this.cmb_incommingAccount);
			this.groupBox1.Controls.Add(this.cmb_source);
			this.groupBox1.Controls.Add(this.txt_date);
			this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
			this.groupBox1.Font = new System.Drawing.Font("Tahoma", 7f);
			this.groupBox1.Location = new System.Drawing.Point(3, 17);
			this.groupBox1.Margin = new System.Windows.Forms.Padding(0);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(596, 205);
			this.groupBox1.TabIndex = 0;
			this.groupBox1.TabStop = false;
			this.groupBox1.Enter += new System.EventHandler(groupBox1_Enter);
			this.panelEx6.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx6.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.panelEx6.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx6.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx6.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.panelEx6.Location = new System.Drawing.Point(3, 20);
			this.panelEx6.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.panelEx6.Name = "panelEx6";
			this.panelEx6.Size = new System.Drawing.Size(590, 40);
			this.panelEx6.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx6.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.panelEx6.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx6.Style.BackgroundImage = Station_System.Properties.Resources.inner;
			this.panelEx6.Style.BackgroundImageAlpha = 60;
			this.panelEx6.Style.BackgroundImagePosition = DevComponents.DotNetBar.eBackgroundImagePosition.Tile;
			this.panelEx6.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx6.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx6.Style.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.panelEx6.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx6.Style.GradientAngle = 200;
			this.panelEx6.Style.UseMnemonic = false;
			this.panelEx6.TabIndex = 241;
			this.panelEx6.Text = "الـــــــــــوارد";
			this.label29.AutoSize = true;
			this.label29.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label29.ForeColor = System.Drawing.Color.Black;
			this.label29.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label29.Location = new System.Drawing.Point(795, 79);
			this.label29.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label29.Name = "label29";
			this.label29.Size = new System.Drawing.Size(63, 17);
			this.label29.TabIndex = 101;
			this.label29.Text = "الحســاب";
			this.label30.AutoSize = true;
			this.label30.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label30.ForeColor = System.Drawing.Color.Black;
			this.label30.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label30.Location = new System.Drawing.Point(793, 41);
			this.label30.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label30.Name = "label30";
			this.label30.Size = new System.Drawing.Size(65, 17);
			this.label30.TabIndex = 101;
			this.label30.Text = "المجموعة";
			this.label5.AutoSize = true;
			this.label5.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label5.ForeColor = System.Drawing.Color.Black;
			this.label5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label5.Location = new System.Drawing.Point(211, 160);
			this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(55, 19);
			this.label5.TabIndex = 0;
			this.label5.Text = "المصدر";
			this.label31.AutoSize = true;
			this.label31.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label31.ForeColor = System.Drawing.Color.Black;
			this.label31.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label31.Location = new System.Drawing.Point(206, 89);
			this.label31.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label31.Name = "label31";
			this.label31.Size = new System.Drawing.Size(71, 19);
			this.label31.TabIndex = 0;
			this.label31.Text = "رقم الوارد";
			this.label34.AutoSize = true;
			this.label34.Font = new System.Drawing.Font("Tahoma", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label34.ForeColor = System.Drawing.Color.Black;
			this.label34.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label34.Location = new System.Drawing.Point(463, 158);
			this.label34.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label34.Name = "label34";
			this.label34.Size = new System.Drawing.Size(50, 19);
			this.label34.TabIndex = 0;
			this.label34.Text = "التاريخ";
			this.label35.AutoSize = true;
			this.label35.Font = new System.Drawing.Font("Tahoma", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label35.ForeColor = System.Drawing.Color.Black;
			this.label35.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label35.Location = new System.Drawing.Point(461, 124);
			this.label35.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label35.Name = "label35";
			this.label35.Size = new System.Drawing.Size(87, 19);
			this.label35.TabIndex = 0;
			this.label35.Text = "اسم الوكيل";
			this.label36.AutoSize = true;
			this.label36.Font = new System.Drawing.Font("Tahoma", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label36.ForeColor = System.Drawing.Color.Black;
			this.label36.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label36.Location = new System.Drawing.Point(461, 89);
			this.label36.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label36.Name = "label36";
			this.label36.Size = new System.Drawing.Size(41, 19);
			this.label36.TabIndex = 0;
			this.label36.Text = "النوع";
			this.groupBox3.Controls.Add(this.panelEx7);
			this.groupBox3.Controls.Add(this.cmb_agents);
			this.groupBox3.Controls.Add(this.txt_OutgoingNotes);
			this.groupBox3.Controls.Add(this.label25);
			this.groupBox3.Controls.Add(this.cmb_age_com_currency);
			this.groupBox3.Controls.Add(this.txt_agent_comm);
			this.groupBox3.Controls.Add(this.label26);
			this.groupBox3.Controls.Add(this.txt_sNumber);
			this.groupBox3.Controls.Add(this.label28);
			this.groupBox3.Controls.Add(this.label2);
			this.groupBox3.Controls.Add(this.label24);
			this.groupBox3.Controls.Add(this.label23);
			this.groupBox3.Controls.Add(this.label20);
			this.groupBox3.Controls.Add(this.label45);
			this.groupBox3.Controls.Add(this.cmb_DeliveringMethod);
			this.groupBox3.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.groupBox3.Font = new System.Drawing.Font("Tahoma", 7f);
			this.groupBox3.Location = new System.Drawing.Point(3, 235);
			this.groupBox3.Margin = new System.Windows.Forms.Padding(0);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Padding = new System.Windows.Forms.Padding(3, 0, 3, 3);
			this.groupBox3.Size = new System.Drawing.Size(596, 231);
			this.groupBox3.TabIndex = 12;
			this.groupBox3.TabStop = false;
			this.panelEx7.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx7.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.panelEx7.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx7.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx7.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.panelEx7.Location = new System.Drawing.Point(3, 17);
			this.panelEx7.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.panelEx7.Name = "panelEx7";
			this.panelEx7.Size = new System.Drawing.Size(590, 40);
			this.panelEx7.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.panelEx7.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.panelEx7.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.panelEx7.Style.BackgroundImage = Station_System.Properties.Resources.inner;
			this.panelEx7.Style.BackgroundImageAlpha = 60;
			this.panelEx7.Style.BackgroundImagePosition = DevComponents.DotNetBar.eBackgroundImagePosition.Tile;
			this.panelEx7.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.panelEx7.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.panelEx7.Style.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.panelEx7.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.panelEx7.Style.GradientAngle = 200;
			this.panelEx7.Style.UseMnemonic = false;
			this.panelEx7.TabIndex = 245;
			this.panelEx7.Text = "بيانات الصرف";
			this.label25.AutoSize = true;
			this.label25.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label25.ForeColor = System.Drawing.Color.Black;
			this.label25.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label25.Location = new System.Drawing.Point(795, 76);
			this.label25.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label25.Name = "label25";
			this.label25.Size = new System.Drawing.Size(63, 17);
			this.label25.TabIndex = 101;
			this.label25.Text = "الحســاب";
			this.label26.AutoSize = true;
			this.label26.Font = new System.Drawing.Font("Tahoma", 7f);
			this.label26.ForeColor = System.Drawing.Color.Black;
			this.label26.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label26.Location = new System.Drawing.Point(793, 38);
			this.label26.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label26.Name = "label26";
			this.label26.Size = new System.Drawing.Size(65, 17);
			this.label26.TabIndex = 101;
			this.label26.Text = "المجموعة";
			this.label28.AutoSize = true;
			this.label28.Font = new System.Drawing.Font("Tahoma", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label28.ForeColor = System.Drawing.Color.Black;
			this.label28.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label28.Location = new System.Drawing.Point(461, 195);
			this.label28.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label28.Name = "label28";
			this.label28.Size = new System.Drawing.Size(84, 19);
			this.label28.TabIndex = 0;
			this.label28.Text = "ملاحظــــات";
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Tahoma", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label2.ForeColor = System.Drawing.Color.Black;
			this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label2.Location = new System.Drawing.Point(184, 155);
			this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(96, 19);
			this.label2.TabIndex = 0;
			this.label2.Text = "عملة العمولة";
			this.label24.AutoSize = true;
			this.label24.Font = new System.Drawing.Font("Tahoma", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label24.ForeColor = System.Drawing.Color.Black;
			this.label24.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label24.Location = new System.Drawing.Point(461, 157);
			this.label24.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label24.Name = "label24";
			this.label24.Size = new System.Drawing.Size(93, 19);
			this.label24.TabIndex = 0;
			this.label24.Text = "عمولة الصادر";
			this.label23.AutoSize = true;
			this.label23.Font = new System.Drawing.Font("Tahoma", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label23.ForeColor = System.Drawing.Color.Black;
			this.label23.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label23.Location = new System.Drawing.Point(461, 119);
			this.label23.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label23.Name = "label23";
			this.label23.Size = new System.Drawing.Size(102, 19);
			this.label23.TabIndex = 0;
			this.label23.Text = "حساب الصرف";
			this.label20.AutoSize = true;
			this.label20.Font = new System.Drawing.Font("Tahoma", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label20.ForeColor = System.Drawing.Color.Black;
			this.label20.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label20.Location = new System.Drawing.Point(183, 80);
			this.label20.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label20.Name = "label20";
			this.label20.Size = new System.Drawing.Size(95, 19);
			this.label20.TabIndex = 0;
			this.label20.Text = "طريقة الصرف";
			this.label45.AutoSize = true;
			this.label45.Font = new System.Drawing.Font("Tahoma", 7.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.label45.ForeColor = System.Drawing.Color.Black;
			this.label45.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.label45.Location = new System.Drawing.Point(461, 81);
			this.label45.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label45.Name = "label45";
			this.label45.Size = new System.Drawing.Size(79, 19);
			this.label45.TabIndex = 0;
			this.label45.Text = "رقم السند";
			dataGridViewCellStyle.NullValue = null;
			this.dgv_mixTises.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
			this.dgv_mixTises.BackgroundColor = System.Drawing.SystemColors.Control;
			this.dgv_mixTises.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
			this.dgv_mixTises.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle2.BackColor = System.Drawing.Color.LightSkyBlue;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_mixTises.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
			this.dgv_mixTises.ColumnHeadersHeight = 33;
			dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle3.NullValue = null;
			dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dgv_mixTises.DefaultCellStyle = dataGridViewCellStyle3;
			this.dgv_mixTises.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgv_mixTises.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
			this.dgv_mixTises.EnableHeadersVisualStyles = false;
			this.dgv_mixTises.Location = new System.Drawing.Point(4, 534);
			this.dgv_mixTises.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.dgv_mixTises.Name = "dgv_mixTises";
			this.dgv_mixTises.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
			dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(3, 56, 148);
			dataGridViewCellStyle4.Font = new System.Drawing.Font("Tahoma", 8f);
			dataGridViewCellStyle4.ForeColor = System.Drawing.Color.White;
			dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgv_mixTises.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
			dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle5.NullValue = null;
			this.dgv_mixTises.RowsDefaultCellStyle = dataGridViewCellStyle5;
			this.dgv_mixTises.Size = new System.Drawing.Size(1916, 324);
			this.dgv_mixTises.TabIndex = 212;
			this.dgv_mixTises.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_mixTises_CellClick);
			this.dgv_mixTises.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv_mixTises_CellContentClick);
			this.dgv_mixTises.SelectionChanged += new System.EventHandler(dgv_mixTises_SelectionChanged);
			this.tableLayoutPanel1.ColumnCount = 1;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Controls.Add(this.dgv_mixTises, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.groupBox7, 0, 0);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 2;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1924, 863);
			this.tableLayoutPanel1.TabIndex = 277;
			base.AcceptButton = this.btn_add;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = Station_System.Properties.Settings.Default.backColor;
			base.ClientSize = new System.Drawing.Size(1924, 863);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			base.Name = "frm_DeliveringTransfers";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "الحوالات الواردة";
			base.TopMost = true;
			base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			base.MaximumSizeChanged += new System.EventHandler(frm_DeliveringTransfers_MaximumSizeChanged);
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_DeliveringTransfers_FormClosing);
			base.Load += new System.EventHandler(frm_DeliveringTransfers_Load);
			this.Gp.ResumeLayout(false);
			this.groupBox7.ResumeLayout(false);
			this.groupBox7.PerformLayout();
			this.groupBox2.ResumeLayout(false);
			this.groupBox6.ResumeLayout(false);
			this.groupBox6.PerformLayout();
			this.groupBox5.ResumeLayout(false);
			this.groupBox5.PerformLayout();
			this.groupBox4.ResumeLayout(false);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.dgv_mixTises).EndInit();
			this.tableLayoutPanel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
