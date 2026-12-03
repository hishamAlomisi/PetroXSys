using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using Station_System.BL;
using Station_System.PL.stationSystem;
using Station_System.Properties;
using Station_System.Settings;
using dataAcess;
using dataAcess.Properties;
using dataAcess.forms;
using special_layout;

namespace Station_System.PL
{
	public partial class frm_container : dataAcess.BaseForm
	{
		public delegate void adds();

		private sealed class SearchDropDown : ToolStripDropDown, IMessageFilter
		{
			private readonly Control input;

			private bool filtering;

			internal SearchDropDown(Control input)
			{
				this.input = input;
				base.AutoClose = false;
			}

			protected override void OnVisibleChanged(EventArgs e)
			{
				base.OnVisibleChanged(e);
				if (base.Visible && !filtering)
				{
					Application.AddMessageFilter(this);
					filtering = true;
				}
				else if (!base.Visible)
				{
					RemoveFilter();
				}
			}

			public bool PreFilterMessage(ref Message message)
			{
				if (!base.Visible)
				{
					return false;
				}
				if ((message.Msg == 513 || message.Msg == 516 || message.Msg == 519 || message.Msg == 523 || message.Msg == 161 || message.Msg == 164 || message.Msg == 167 || message.Msg == 171) && !IsWithin(base.Handle, message.HWnd) && !IsWithin(input.Handle, message.HWnd))
				{
					Close(ToolStripDropDownCloseReason.CloseCalled);
				}
				return false;
			}

			private static bool IsWithin(IntPtr root, IntPtr child)
			{
				return root == child || IsChild(root, child);
			}

			private void RemoveFilter()
			{
				if (filtering)
				{
					Application.RemoveMessageFilter(this);
					filtering = false;
				}
			}

			protected override void Dispose(bool disposing)
			{
				if (disposing)
				{
					RemoveFilter();
				}
				base.Dispose(disposing);
			}

			[DllImport("user32.dll")]
			private static extern bool IsChild(IntPtr parent, IntPtr child);
		}

		private static frm_container frms;

		private int checks;

		private int checkDates;

		private static string[] valuess = new string[3] { "Button", "ToolStripMenuItem", "DateTimePicker" };

		public string txtTest = "";

		private cls_login bl = new cls_login();

		private string[] ments = new string[6];

		private DataTable Backups;

		private DialogResult r;

		private string result;

		private newDataBase nn = new newDataBase();

		private string fileName;

		private string sourcePath;

		private string targetPath;

		private string str1 = "h";

		private List<Form> ChildFormList = new List<Form>();

		private string check;

		private string t_name;

		private TextBox t_test = new TextBox();

		private string menu_text;

		private int times;

		private PetroXHeader petroxHeader;

		private IContainer components;

		public StatusStrip lbl_user_name;

		public ToolStripStatusLabel labl_user;

		private ToolStripStatusLabel lbl_database;

		private SaveFileDialog saveFileDialog1;

		private OpenFileDialog openFileDialog1;

		private ToolStripStatusLabel lablDate;

		private ToolStripStatusLabel lablTime;

		private ToolStripStatusLabel lblServerName;

		private ToolStripStatusLabel lblBranch;

		public Timer timer1;

		private TabItem tabItem2;

		private TabItem tabItem1;

		private TableLayoutPanel tableLayoutPanel1;

		private ToolStripMenuItem ts5;

		public ToolStripMenuItem دليلالحساباتToolStripMenuItem;

		private ToolStripMenuItem toolStripMenuItem15;

		private ToolStripSeparator toolStripSeparator11;

		private ToolStripMenuItem toolStripMenuItem16;

		private ToolStripMenuItem toolStripMenuItem17;

		private ToolStripSeparator toolStripSeparator12;

		private ToolStripMenuItem toolStripMenuItem5;

		private ToolStripMenuItem مجموعاتالحساباتToolStripMenuItem;

		private ToolStripSeparator toolStripSeparator15;

		private ToolStripMenuItem دليلالصناديقToolStripMenuItem;

		private ToolStripMenuItem جردالصناديقToolStripMenuItem;

		private ToolStripMenuItem ts3;

		public ToolStripMenuItem شراءالعملاتToolStripMenuItem;

		public ToolStripMenuItem بيعالعملاتToolStripMenuItem;

		private ToolStripMenuItem تقاريرالبيعوالشراءToolStripMenuItem;

		private ToolStripSeparator toolStripSeparator4;

		private ToolStripMenuItem toolStripMenuItem13;

		private ToolStripMenuItem بيعالعملاتالنقديةToolStripMenuItem;

		private ToolStripMenuItem تقاريربيعوشراءالعملاتالنقديةToolStripMenuItem;

		private ToolStripSeparator toolStripSeparator5;

		private ToolStripMenuItem دليلالعملاتToolStripMenuItem;

		private ToolStripMenuItem ts2;

		public ToolStripMenuItem سندقبضعملاءToolStripMenuItem;

		public ToolStripMenuItem سندصرفعملاءToolStripMenuItem;

		public ToolStripMenuItem multiReceiptToolStripMenuItem;

		private ToolStripSeparator toolStripSeparator6;

		public ToolStripMenuItem القيودالبسيطةToolStripMenuItem;

		public ToolStripMenuItem القيودالمزدوجةToolStripMenuItem;

		private ToolStripSeparator toolStripSeparator7;

		private ToolStripMenuItem رصيدافتتاحيToolStripMenuItem;

		private ToolStripMenuItem تقاريرالسنداتToolStripMenuItem;

		private ToolStripMenuItem ts6;

		public ToolStripMenuItem كشفحسابToolStripMenuItem;

		private ToolStripMenuItem اليــــــوميةToolStripMenuItem;

		private ToolStripMenuItem نقديةالصندوقToolStripMenuItem;

		private ToolStripMenuItem تقريردفترالاستاذالعامToolStripMenuItem;

		private ToolStripMenuItem تقريرالأرصدةالشهريةللحساباتToolStripMenuItem;

		private ToolStripSeparator toolStripSeparator13;

		private ToolStripMenuItem toolStripMenuItem2;

		private ToolStripSeparator toolStripSeparator14;

		private ToolStripMenuItem تقريركشفحسابتجميعحسبالفروعToolStripMenuItem;

		private ToolStripMenuItem تقريرفوارقصرفالعملاتToolStripMenuItem;

		private ToolStripMenuItem ts7;

		private ToolStripMenuItem ميزانالمراجعةToolStripMenuItem;

		private ToolStripSeparator toolStripSeparator10;

		public ToolStripMenuItem قيودالاقفالToolStripMenuItem;

		private ToolStripMenuItem قائمةالمركزالماليToolStripMenuItem;

		private ToolStripSeparator toolStripSeparator9;

		public ToolStripMenuItem فوارقصرفالعملاتToolStripMenuItem;

		public ToolStripMenuItem قيودالإقفالToolStripMenuItem;

		private ToolStripSeparator toolStripSeparator21;

		private ToolStripMenuItem مخططالاحصائياتلحركةالحساباتToolStripMenuItem;

		private ToolStripMenuItem ts8;

		private ToolStripMenuItem ادارةالفروعToolStripMenuItem;

		private ToolStripMenuItem دليلمجموعاتالمستخدمينToolStripMenuItem;

		private ToolStripMenuItem دليلالمستخدمينToolStripMenuItem;

		private ToolStripMenuItem الصلاحياتToolStripMenuItem;

		private ToolStripMenuItem toolStripMenuItem18;

		private ToolStripSeparator toolStripSeparator16;

		private ToolStripMenuItem تغييركلمةالمرورToolStripMenuItem;

		private ToolStripMenuItem تسجيلالخروجToolStripMenuItem;

		private ToolStripMenuItem toolStripMenuItem4;

		private ToolStripMenuItem toolStripMenuItem20;

		private ToolStripMenuItem معلوماتشخصيةToolStripMenuItem;

		private ToolStripMenuItem قفلالعملياتToolStripMenuItem;

		private ToolStripMenuItem ts9;

		private ToolStripMenuItem الاعداداتالعامةللنظامToolStripMenuItem;

		private ToolStripMenuItem الاعداداتToolStripMenuItem;

		private ToolStripMenuItem اعداداتالفروعToolStripMenuItem;

		private ToolStripMenuItem عرضالمكوناتToolStripMenuItem;

		private ToolStripMenuItem تحديثالبياناتToolStripMenuItem;

		private ToolStripMenuItem sQLQUERYToolStripMenuItem;

		private ToolStripMenuItem toolStripMenuItem7;

		private ToolStripMenuItem تحديثالبياناتToolStripMenuItem1;

		private ToolStripMenuItem dashBourdToolStripMenuItem;

		private ToolStripMenuItem toolStripMenuItem3;

		private ToolStripMenuItem tS_new;

		private ToolStripMenuItem tS_open;

		private ToolStripMenuItem tS_Save;

		private ToolStripSeparator lin1;

		private ToolStripMenuItem tS_Backup;

		private ToolStripMenuItem tS_restor;

		private ToolStripSeparator toolStripSeparator2;

		private ToolStripMenuItem ts_Db;

		private ToolStripMenuItem serverType;

		private ToolStripSeparator toolStripSeparator3;

		private ToolStripMenuItem انهــــاءToolStripMenuItem;

		private ToolStripMenuItem تستToolStripMenuItem;

		public MenuStrip menuStrip2;

		public CustomTabControl customTabControl1;

		private ToolStripMenuItem sssToolStripMenuItem;

		private ToolStripMenuItem dssdToolStripMenuItem;

		private ToolStripMenuItem المحطاتToolStripMenuItem;

		private ToolStripMenuItem العملياتاليوميةToolStripMenuItem;

		private ToolStripMenuItem فاتورةالمشترياتوالتوريدToolStripMenuItem;

		private ToolStripMenuItem الخدماتToolStripMenuItem;

		private ToolStripMenuItem تهيئةنظامالمحطاتToolStripMenuItem;

		private ToolStripMenuItem tanksSetupToolStripMenuItem;

		private ToolStripMenuItem tankTransferToolStripMenuItem;

		private ToolStripMenuItem tankConsumptionStartToolStripMenuItem;

		private ToolStripMenuItem tankQuantityReportToolStripMenuItem;

		private ToolStripMenuItem تقاريرالمحطةToolStripMenuItem;

		private ToolStripMenuItem تقريرحركةالمبيعاتToolStripMenuItem;

		private ToolStripMenuItem تقريرحركةالمشترياتToolStripMenuItem;

		private ToolStripMenuItem تقريرالمخزونToolStripMenuItem;

		private ToolStripSeparator toolStripSeparator1;

		private ToolStripMenuItem فاتورةتوريدمشتقاتنفطيةToolStripMenuItem;

		private ToolStripMenuItem فاتورةصرفمشتقاتToolStripMenuItem;

		private ToolStripSeparator toolStripSeparator8;

		private ToolStripMenuItem تقريرعامالحركةاليوميةToolStripMenuItem;

		private ToolStripMenuItem فاتورةشراءمشتقاتنفطيةToolStripMenuItem;

		private ToolStripMenuItem شاشةالمبيعات3ToolStripMenuItem;

		private ToolStripMenuItem فاتورةمرتجعمبيعاتToolStripMenuItem;

		private ToolStripMenuItem fffToolStripMenuItem;

		private ToolStripMenuItem اشعاراتتغييراسعاربيعالمشتقاتToolStripMenuItem;

		private ToolStripMenuItem تقريراجوروتكاليفشراءالمشتقاتToolStripMenuItem;

		private ToolStripMenuItem شاشةتسويةالمخزونToolStripMenuItem;

		private ToolStripSeparator toolStripSeparator17;

		private ToolStripMenuItem رصيدافتتاحيمشتقاتنفطيةToolStripMenuItem;

		private ToolStripSeparator toolStripSeparator18;

		private ToolStripMenuItem الأماناتToolStripMenuItem;

		private ToolStripMenuItem اضافةكميةاماناتجديدةToolStripMenuItem;

		private ToolStripMenuItem صرفكميةمنالاماناتToolStripMenuItem;

		private ToolStripMenuItem تقاريرالاماناتToolStripMenuItem;

		private ToolStripDropDown screenSearchPopup;

		private ListBox screenSearchResults;

		private HashSet<string> searchableScreenNames;

		private ToolStripMenuItem basicSystemSettingsToolStripMenuItem;

		private ToolStripMenuItem accountNotificationsToolStripMenuItem;

		private ToolStripMenuItem dashboardItemsToolStripMenuItem;
		private ToolStripMenuItem dashboardPermissionsToolStripMenuItem;

		public static frm_container get_container
		{
			get
			{
				if (frms == null)
				{
					frms = new frm_container();
					frms.FormClosed += frm_formclosed;
				}
				return frms;
			}
		}

		private void TankConsumptionStartToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (sender is ToolStripMenuItem toolStripMenuItem && toolStripMenuItem.Enabled && toolStripMenuItem.Available && المحطاتToolStripMenuItem.Enabled && المحطاتToolStripMenuItem.Available)
			{
				openForm(sender, typeof(frm_TankConsumptionStart));
			}
		}

		private void TankQuantityReportToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (sender is ToolStripMenuItem toolStripMenuItem && toolStripMenuItem.Enabled && toolStripMenuItem.Available && تقاريرالمحطةToolStripMenuItem.Enabled && تقاريرالمحطةToolStripMenuItem.Available)
			{
				openForm(sender, typeof(frm_TankQuantityReport));
			}
		}

		private void TankTransferToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (sender is ToolStripMenuItem toolStripMenuItem && toolStripMenuItem.Enabled && toolStripMenuItem.Available && المحطاتToolStripMenuItem.Enabled && المحطاتToolStripMenuItem.Available)
			{
				openForm(sender, typeof(frm_TankTransfer));
			}
		}

		private void TanksSetupToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (sender is ToolStripMenuItem toolStripMenuItem && toolStripMenuItem.Enabled && toolStripMenuItem.Available && المحطاتToolStripMenuItem.Enabled && المحطاتToolStripMenuItem.Available)
			{
				openForm(sender, typeof(frm_TanksSetup));
			}
		}

		private void getPerFirst()
		{
			if (cls_events.dtPerm == null || cls_events.dtPerm.Columns.Count <= 0)
			{
				cls_events.dtPerm = new DataTable();
				cls_events.dtPerm.Columns.Add("ObjectName");
				cls_events.dtPerm.Columns.Add("TheValues");
				cls_events.dtPerm.Columns.Add("objectArabic");
				cls_events.dtPerm.Columns.Add("valueArabic");
				cls_events.dtPerm.Columns.Add("thecode");
				cls_events.dtPerm.Columns.Add("images");
			}
			getFormsConrtols(this, "الصفحة الرئيسية");
		}

		private void getFormsConrtols(Control frm, string text)
		{
			checks = 0;
			checkDates = 0;
			List<object> list = new List<object>();
			GetAllControl(frm, list);
			foreach (object item in list)
			{
				string text2 = item.GetType().GetProperty("Name", BindingFlags.Instance | BindingFlags.Public).GetValue(item)
					.ToString();
				string text3 = item.GetType().GetProperty("Text", BindingFlags.Instance | BindingFlags.Public).GetValue(item)
					.ToString();
				text3 = text3.Replace("ـ", "");
				if (text3.Contains("ضافة") || text3.Contains("جديد") || text3.Contains("حذف") || text3.Trim() == "تعديل")
				{
					checks++;
				}
				if (item.GetType() == typeof(ToolStripMenuItem) || item.GetType().ToString().Contains("DateTimePicker") || (!text3.Contains("خروج") && !text3.Contains("تحديث") && !text3.Contains("بحث") && !text3.Contains("عرض") && text3.Trim() != ""))
				{
					if (item.GetType().ToString().Contains("DateTimePicker"))
					{
						checkDates++;
						continue;
					}
					cls_events.dtPerm.Rows.Add(frm.Name, text2, text, text3, item.GetType().ToString(), text3.Contains("طباعة") ? "5" : ((text3.Contains("حذف") || text3.Contains("لغاء")) ? "2" : (text3.Contains("تعديل") ? "3" : ((text3.Contains("ضافة") || text3.Contains("جديد") || text3.Contains("ضافه") || text3.Contains("حفظ")) ? "1" : "6"))));
				}
			}
			if (checkDates <= 0 || checks <= 0)
			{
				return;
			}
			foreach (object item2 in list)
			{
				string text4 = item2.GetType().GetProperty("Name", BindingFlags.Instance | BindingFlags.Public).GetValue(item2)
					.ToString();
				if ((item2.GetType() == typeof(DateTimePicker) || item2.GetType().ToString().Contains("DateTimePicker")) && !text4.ToLower().Contains("show"))
				{
					cls_events.dtPerm.Rows.Add(frm.Name, text4, text, "استخدام تاريخ مختلف", item2.GetType().ToString(), "4");
				}
			}
		}

		public static void getMenuControls(ToolStripMenuItem c, List<object> list)
		{
			foreach (ToolStripMenuItem item in c.DropDownItems.OfType<ToolStripMenuItem>())
			{
				list.Add(item);
				if (item.DropDownItems.Count > 0)
				{
					getMenuControls(item, list);
				}
			}
		}

		private static void GetAllControl(Control c, List<object> list)
		{
			try
			{
				foreach (object control2 in c.Controls)
				{
					Control control = (Control)control2;
					string text = control.GetType().ToString();
					string[] array = valuess;
					foreach (string value in array)
					{
						if (text.Contains(value))
						{
							list.Add(control);
							break;
						}
					}
					if (control.GetType() == typeof(MenuStrip))
					{
						foreach (ToolStripMenuItem item in ((MenuStrip)control).Items.OfType<ToolStripMenuItem>())
						{
							list.Add(item);
							if (item.DropDownItems.Count > 0)
							{
								getMenuControls(item, list);
							}
						}
					}
					else if (control.Controls.Count > 0)
					{
						GetAllControl(control, list);
					}
				}
			}
			catch
			{
			}
		}

		private static void frm_formclosed(object sender, FormClosedEventArgs e)
		{
			frms = null;
		}

		private string getCPUID()
		{
			cls_encryption cls_encryption = new cls_encryption();
			return cls_encryption.getPWD(cls_encryption.getCPUID());
		}

		public frm_container()
		{
			InitializeComponent();
			InitializeAccountConfigurationMenus();
			if (!PetroXBrand.IsDesignMode(this))
			{
				InitializePetroXSearch();
				layoutSettings.checkTableLay(this);
				Control.CheckForIllegalCrossThreadCalls = false;
				frms = this;
				Application.EnableVisualStyles();
				getValues();
			}
		}

		public frm_container(int user_id, string user_name, string groupID)
		{
			InitializeComponent();
			InitializeAccountConfigurationMenus();
			if (!PetroXBrand.IsDesignMode(this))
			{
				InitializePetroXSearch();
				layoutSettings.checkTableLay(this);
				Control.CheckForIllegalCrossThreadCalls = false;
				frms = this;
				Application.EnableVisualStyles();
				getValues();
			}
		}

		private void InitializeAccountConfigurationMenus()
		{
			dashboardItemsToolStripMenuItem = new ToolStripMenuItem { Name = "dashboardItemsToolStripMenuItem", Text = "تهيئة عناصر الإحصائية" };
			dashboardPermissionsToolStripMenuItem = new ToolStripMenuItem { Name = "dashboardPermissionsToolStripMenuItem", Text = "صلاحيات الإحصائية" };
			dashboardItemsToolStripMenuItem.Click += delegate { if (dashboardItemsToolStripMenuItem.Enabled && dashboardItemsToolStripMenuItem.Available && ts9.Enabled && ts9.Available) openForm(dashboardItemsToolStripMenuItem, typeof(frm_DashboardItems)); };
			dashboardPermissionsToolStripMenuItem.Click += delegate { if (dashboardPermissionsToolStripMenuItem.Enabled && dashboardPermissionsToolStripMenuItem.Available && ts9.Enabled && ts9.Available) openForm(dashboardPermissionsToolStripMenuItem, typeof(frm_DashboardPermissions)); };
			DashboardConfigurationRepository.Changed += DashboardConfigurationChanged;
			basicSystemSettingsToolStripMenuItem = new ToolStripMenuItem
			{
				Name = "basicSystemSettingsToolStripMenuItem",
				Text = "التهيئة الأساسية للنظام"
			};
			basicSystemSettingsToolStripMenuItem.Click += delegate
			{
				if (basicSystemSettingsToolStripMenuItem.Enabled && basicSystemSettingsToolStripMenuItem.Available && ts9.Enabled && ts9.Available)
					openForm(basicSystemSettingsToolStripMenuItem, typeof(frm_BasicSystemSettings));
			};
			ts9.DropDownItems.Insert(0, basicSystemSettingsToolStripMenuItem);
            var displaySettingsMenu = new ToolStripMenuItem
            {
                Name = "displaySettingsToolStripMenuItem",
                Text = "إعدادات العرض"
            };
            displaySettingsMenu.Click += delegate
            {
                if (displaySettingsMenu.Enabled && displaySettingsMenu.Available && ts9.Enabled && ts9.Available)
                    openForm(displaySettingsMenu, typeof(frm_DisplaySettings));
            };
            ts9.DropDownItems.Insert(1, displaySettingsMenu);
			ts9.DropDownItems.Insert(2, dashboardItemsToolStripMenuItem);
			ts9.DropDownItems.Insert(3, dashboardPermissionsToolStripMenuItem);
			accountNotificationsToolStripMenuItem = new ToolStripMenuItem
			{
				Name = "accountNotificationsToolStripMenuItem",
				Text = "إشعارات الحسابات"
			};
			accountNotificationsToolStripMenuItem.Click += delegate
			{
				if (accountNotificationsToolStripMenuItem.Enabled && accountNotificationsToolStripMenuItem.Available && ts5.Enabled && ts5.Available)
					openForm(accountNotificationsToolStripMenuItem, typeof(frm_AccountNotifications));
			};
			ts5.DropDownItems.Insert(2, accountNotificationsToolStripMenuItem);
			petroxHeader.RefreshSubmenuIcons();
		}

		private void FRM_Load(object sender, EventArgs e)
		{
		}

		public void openForm(object sender, Type frmType)
		{
			bool dashboardConfiguration = frmType == typeof(frm_DashboardItems) || frmType == typeof(frm_DashboardPermissions) || frmType == typeof(frm_DashboardAccounts);
			if (dashboardConfiguration && !DashboardConfigurationRepository.IsAdministrator())
			{
				msg.errorMsg("هذه الشاشة متاحة لمدير النظام وأعضاء مجموعة مدراء النظام فقط.");
				return;
			}
			bool requiresBranchAccounts = !dashboardConfiguration && frmType != typeof(frm_BasicSystemSettings) && frmType != typeof(frm_AccountNotifications) && frmType != typeof(frm_DisplaySettings);
			if (requiresBranchAccounts && Station_System.Properties.Settings.Default.firstAccount <= 0)
			{
				getInit();
			}
			if (requiresBranchAccounts && Station_System.Properties.Settings.Default.firstAccount <= 0)
			{
				MessageBox.Show("يجب تعيين حسابات الفوارق لهذا الفرع \n\nيرجى مراجعة الادارة لتعيين الحسابات ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			string name = sender is Button button ? button.Text : ((ToolStripMenuItem)sender).Text;
			if (customTabControl1.SelectFormTab(name, frmType)) return;
			IEnumerable<Type> source = from t in frmType.Assembly.GetTypes()
				where t.FullName == frmType.FullName
				select t;
			if (source.Count() > 0)
			{
				Form form = (Form)Activator.CreateInstance(source.First());
				form.WindowState = FormWindowState.Normal;
				applayPermissions.getFormPermission(form);
                form.AccessibleName=name;
                PetroXDisplay.Apply(form);
				customTabControl1.addNewTab(this, name, form);
			}
			else
			{
				msg.errorMsg("لايمكن العثور على النافذة المطلوبة");
			}
		}

		public void دليلالحساباتToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frm_accounts));
		}

		private void toolStripMenuItem2_Click(object sender, EventArgs e)
		{
		}

		private void toolStripMenuItem6_Click(object sender, EventArgs e)
		{
			new frmConnectDataBase().ShowDialog();
		}

		private void getValues()
		{
			if (dataTypes.getInt(clsSettings.userID) <= 0)
			{
				ts_Db.Enabled = false;
				ts2.Enabled = false;
				ts3.Enabled = false;
				ts5.Enabled = false;
				ts6.Enabled = false;
				ts7.Enabled = false;
				ts8.Enabled = false;
				ts9.Enabled = false;
				tS_Backup.Enabled = false;
				tS_restor.Enabled = false;
				ts_Db.Enabled = false;
				toolStripMenuItem4.Enabled = false;
				ts_Db.Enabled = false;
			}
			checkServer(Station_System.Properties.Settings.Default.ServerType);
			bl.getBranchaccountsList(Program.groupUser_id.ToString());
			lbl_database.Text = lbl_database.Text + " " + dataAcess.Properties.Settings.Default.database;
			labl_user.Text = labl_user.Text + " " + clsSettings.userName;
			if (clsSettings.userGroupName.Contains("مدراء النظام"))
			{
				lblBranch.Text += " المركز الرئيسي";
			}
			else
			{
				lblBranch.Text = lblBranch.Text + " " + clsSettings.userGroupName;
			}
			timer1.Start();
			lblServerName.Text = "الخـــادم: " + dataAcess.Properties.Settings.Default.server;
			get_container.timer1.Interval = 1000;
			ments[0] = "10";
			ments[1] = "20";
			ments[2] = "30";
			ments[3] = "40";
			ments[4] = "50";
			ments[5] = "59";
			if (dataTypes.getInt(clsSettings.userID) <= 0)
			{
				MessageBox.Show("توجد تحديثات جديدة للبيانات \n\nيجب اعادة تشغيل نظام PetroX ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				new frm_login();
				Application.Restart();
			}
			getInit();
		}

		private void getInit()
		{
			bl.getDeffAccounts(Program.groupUser_id.ToString());
			bl.getBranchaccountsList(Program.groupUser_id.ToString());
			Station_System.Properties.Settings.Default.SalseAccountID = "171";
			Station_System.Properties.Settings.Default.theCostSalseAccountID = "172";
			Station_System.Properties.Settings.Default.Save();
		}

		private void frm_container_Load(object sender, EventArgs e)
		{
			if (!PetroXBrand.IsDesignMode(this))
			{
                try
                {
                    var preferences = BasicSystemSettingsRepository.LoadRuntimePreferences();
                    dataAcess.DisplayNumbers.Places = preferences.DisplayDecimalPlaces;
                    dataAcess.Presentation.AccountSearchPreferences.MatchAnywhere = preferences.AccountSearchMatchAnywhere;
                }
                catch (System.Data.SqlClient.SqlException)
                {
                    dataAcess.DisplayNumbers.Places = 3;
                    dataAcess.Presentation.AccountSearchPreferences.MatchAnywhere = true;
                }
                PetroXDisplay.StartSharedSession(this);
			}
		}

		private void دليلالعملاتToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frm_currencies));
		}

		public void شراءالعملاتToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frmBuyCurrencies));
		}

		public void بيعالعملاتToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frmSellCurrencies));
		}

		private void frm_container_ControlRemoved(object sender, ControlEventArgs e)
		{
		}

		private void ChildFormClosed(object sender, FormClosedEventArgs e)
		{
		}

		private void f_Activated(object sender, EventArgs e)
		{
		}

		private void frm_container_MdiChildActivate(object sender, EventArgs e)
		{
		}

		public void frm_container_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (e.CloseReason == CloseReason.WindowsShutDown || base.DialogResult != DialogResult.Cancel)
			{
				return;
			}
			if (MessageBox.Show(this, "هل ترغب في الخروج من البرنامج?", "اغلاق", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
			{
				e.Cancel = true;
				return;
			}
			frms = null;
			if (clsSettings.userGroupName.Contains("مدراء النظام") && Station_System.Properties.Settings.Default.ServerType)
			{
				CloseEvent();
			}
		}

		public void القيودالبسيطةToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frmSimpleTies));
		}

		public void القيودالمزدوجةToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frmMixTies));
		}

		private void رصيدافتتاحيToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frmFirstAmounts));
		}

		public void كشفحسابToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frmAccountsReports));
		}

		private void تقاريرالبيعوالشراءToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frm_SellsAndBuyReports));
		}

		private void ميزانالمراجعةToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(dataAcess.forms.frm_TrialBalance));
		}

		private void قائمةالمركزالماليToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frm_MoniesCenterMenu));
		}

		public void فوارقصرفالعملاتToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frm_ExchangeDefrent));
		}

		public void سندقبضعملاءToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frmRecivingFound));
		}

		public void سندصرفعملاءToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frmSpending));
		}

		public void قيودالإقفالToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frm_ConstLocks));
		}

		private void دليلالصناديقToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frm_DocumentFound));
		}

		private void جردالصناديقToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frm_Document_inventory));
		}

		private void اليــــــوميةToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frm_Daily));
		}

		private void نقديةالصندوقToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frm_FoundAmounts));
		}

		private void تقريرالأرصدةالشهريةللحساباتToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frm_MonthAmounts));
		}

		private void تقريرفوارقصرفالعملاتToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frm_CurrenciesExchDeffReport));
		}

		private void toolStripMenuItem15_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frm_PersonalInfo));
		}

		private void toolStripMenuItem16_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frm_AccountsMatching));
		}

		private void toolStripMenuItem17_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frm_AccountsCeiling));
		}

		public void مجموعاتالحساباتToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frm_AccountsGroups));
		}

		public void دليلمجموعاتالمستخدمينToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frm_UsersGroups));
		}

		private void دليلالمستخدمينToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frm_Users));
		}

		private void تغييركلمةالمرورToolStripMenuItem_Click(object sender, EventArgs e)
		{
			new frm_ChangePassword().ShowDialog();
		}

		private void تسجيلالخروجToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show(this, "هل ترغب في تسجيل الخروج من البرنامج?", "اغلاق", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.No)
			{
				frms = null;
				Application.Exit();
				Environment.Exit(0);
			}
		}

		private void معلوماتشخصيةToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frm_PersonalInfo));
		}

		private void toolStripMenuItem8_Click(object sender, EventArgs e)
		{
			dataBase.createBackUp();
		}

		private void toolStripMenuItem9_Click(object sender, EventArgs e)
		{
			dataBase.restorDataBase();
		}

		private void حفظباسمToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		private void toolStripMenuItem5_Click(object sender, EventArgs e)
		{
			dataBase.specialNewDatabase();
		}

		private void الاعداداتالعامةللنظامToolStripMenuItem_Click(object sender, EventArgs e)
		{
			new frmSettings().ShowDialog();
		}

		public void checkServer(bool tcheck)
		{
			serverType.Checked = tcheck;
			tS_Backup.Visible = tcheck;
			tS_new.Visible = tcheck;
			tS_restor.Visible = tcheck;
			tS_Save.Visible = tcheck;
			lin1.Visible = tcheck;
			Station_System.Properties.Settings.Default.ServerType = tcheck;
			Station_System.Properties.Settings.Default.Save();
		}

		private void serverType_Click(object sender, EventArgs e)
		{
			checkServer(!Station_System.Properties.Settings.Default.ServerType);
		}

		private void toolStripMenuItem20_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frm_Emploies));
		}

		private void toolStripMenuItem7_Click(object sender, EventArgs e)
		{
			new frm_dataBaseName().ShowDialog();
		}

		private void toolStripMenuItem2_Click_1(object sender, EventArgs e)
		{
			openForm(sender, typeof(frm_History));
		}

		private void الصلاحياتToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frm_permissions));
		}

		private void toolStripMenuItem4_Click(object sender, EventArgs e)
		{
		}

		private void الاعداداتToolStripMenuItem_Click(object sender, EventArgs e)
		{
			new frmDakhl().ShowDialog();
		}

		private void frm_container_SizeChanged(object sender, EventArgs e)
		{
		}

		private void frm_container_Paint(object sender, PaintEventArgs e)
		{
		}

		private void frm_container_Deactivate(object sender, EventArgs e)
		{
		}

		private void frm_container_ControlAdded(object sender, ControlEventArgs e)
		{
		}

		private void frm_container_Activated(object sender, EventArgs e)
		{
		}

		private void frm_container_AutoSizeChanged(object sender, EventArgs e)
		{
		}

		private void قفلالعملياتToolStripMenuItem_Click(object sender, EventArgs e)
		{
			new frm_LockProsesses().ShowDialog();
		}

		private void toolStripMenuItem13_Click(object sender, EventArgs e)
		{
		}

		private void بيعالعملاتالنقديةToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		private void تقاريربيعوشراءالعملاتالنقديةToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		public void CloseEvent()
		{
			try
			{
				Backups = new DataTable();
				Backups = Requests.getData("select id from tblBackups where thedate='" + DateTime.Now.ToString("M/d/yyyy") + "'");
				if (Backups.Rows.Count <= 0)
				{
					r = MessageBox.Show("لم تقم اليوم بانشاء نسخة احتياطية \n هل تريد انشاء نسخة احتياطية الان ؟", "تنبيه", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
					if (r == DialogResult.Yes)
					{
						dataBase.createBackUp();
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void انهــــاءToolStripMenuItem_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void toolStripMenuItem5_Click_1(object sender, EventArgs e)
		{
			openForm(sender, typeof(frm_ProtectedAccountException));
		}

		private void ادارةالاصنافToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		private void توريدمنتجاتجديدةToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		private void اعداداتالفروعToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (!clsSettings.userGroupName.Contains("مدراء النظام"))
			{
				MessageBox.Show("ليس لديك الصلاحية للدخول الى هذه  الواجهة", "ادارة الفروع", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else
			{
				openForm(sender, typeof(frm_BranshesAccounts));
			}
		}

		private void dgvBackColor(Form Form)
		{
			IEnumerable<Control> enumerable = Form.Controls.Cast<Control>();
			Type types = typeof(DataGridViewX);
			IEnumerable<Control> source = from c in enumerable.SelectMany((Control ctrl) => Cls_Permissions.GetAll(ctrl, types)).Concat(enumerable)
				where c.GetType() == types
				select c;
			Type types2 = typeof(TableLayoutPanel);
			IEnumerable<Control> source2 = from c in enumerable.SelectMany((Control ctrl) => Cls_Permissions.GetAll(ctrl, types2)).Concat(enumerable)
				where c.GetType() == types2
				select c;
			Type types3 = typeof(GroupBox);
			IEnumerable<Control> source3 = from c in enumerable.SelectMany((Control ctrl) => Cls_Permissions.GetAll(ctrl, types3)).Concat(enumerable)
				where c.GetType() == types3
				select c;
			if (source2.Count() > 0)
			{
				for (int num = 0; num < source2.Count(); num++)
				{
					((TableLayoutPanel)source2.ElementAt(num)).BackColor = Station_System.Properties.Settings.Default.backColor;
				}
			}
			if (source.Count() > 0)
			{
				for (int num2 = 0; num2 < source.Count(); num2++)
				{
					((DataGridViewX)source.ElementAt(num2)).BackgroundColor = Station_System.Properties.Settings.Default.backColor;
				}
			}
			if (source3.Count() > 0)
			{
				for (int num3 = 0; num3 < source3.Count(); num3++)
				{
					((GroupBox)source3.ElementAt(num3)).BackColor = Color.Azure;
				}
			}
		}

		private void الاصنافوالباركودToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		private void تقريركشفحسابتجميعحسبالفروعToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frm_BranchesAccountingReport));
		}

		private void gr1_MouseHover(object sender, EventArgs e)
		{
		}

		private void gr1_Enter(object sender, EventArgs e)
		{
		}

		private void gr1_Leave(object sender, EventArgs e)
		{
		}

		private void lbl10_MouseDown(object sender, MouseEventArgs e)
		{
			timer1.Stop();
		}

		private void lbl10_MouseUp(object sender, MouseEventArgs e)
		{
			timer1.Start();
		}

		private void gr1_DragEnter(object sender, DragEventArgs e)
		{
		}

		private void lbl10_MouseDown(object sender, EventArgs e)
		{
			timer1.Stop();
		}

		private void lbl10_MouseLeave(object sender, EventArgs e)
		{
			timer1.Start();
		}

		private void تحديثالشريطToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		private void جردالمنتجاتوالمخازنToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		public void قيودالاقفالToolStripMenuItem_Click_1(object sender, EventArgs e)
		{
			openForm(sender, typeof(frm_arbahLock));
		}

		private void progressBar1_Click(object sender, EventArgs e)
		{
		}

		private void عرضالمكوناتToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frm_getContent));
		}

		private void الرئيسيةToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		private void frm_container_Shown(object sender, EventArgs e)
		{
			if (!PetroXBrand.IsDesignMode(this))
			{
				times = 500;
				string registingValue = registeryClass.getRegistingValue("daysCount");
				if (dataTypes.getInt(registingValue) <= 5 && msg.questionMsg("سيتم ايقاف النظام بعد " + registingValue + " يوم يرجى اخذ نسخ احتياطية للبيانات والتواصل مع شركة خبراء سوفت لحل المشكلة \n\n  ... شكرا\u064b لحسن تفهمك \nـــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــ\n  " + "\n\n\n\nــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــــ\n" + "اذا كنت تملك رمز التفعيل وترغب في اعادة تفعيل النظام\n-  اضغط على نعم لادخال رمز التفعيل. \n- اضغط لا للمتابعة بدون تفعيل"))
				{
					new frmActiveSys(isActive: true).ShowDialog();
				}
				try { frmMultiReceipt.PrepareDatabase(); }
				catch (Exception exception)
				{
					multiReceiptToolStripMenuItem.Enabled=false;
					multiReceiptToolStripMenuItem.ToolTipText="تعذر تهيئة سند القبض المتعدد: "+exception.Message;
				}
				applayPermissions.getAllPermissions(Program.Perm_groupID.ToString());
				applayPermissions.getFormPermission(this);
				ApplyDashboardPermissions(true);
			}
		}

		private void OpenDashboard()
		{
			ApplyDashboardPermissions(true);
		}

		private void DashboardConfigurationChanged(object sender, EventArgs e)
		{
			if (IsDisposed || Disposing || !IsHandleCreated) return;
			if (InvokeRequired) { BeginInvoke(new Action(delegate { ApplyDashboardPermissions(false); })); return; }
			ApplyDashboardPermissions(false);
		}

		private void ApplyDashboardPermissions(bool selectDashboard)
		{
			bool show = DashboardConfigurationRepository.CanShowDashboard();
			dashBourdToolStripMenuItem.Available = dashBourdToolStripMenuItem.Enabled = show;
			if (!show)
			{
				customTabControl1.RemovePermanentTab();
				return;
			}
			if (customTabControl1.PermanentTab == null)
				customTabControl1.AddPermanentTab("لوحة الإحصائيات", new frm_dashboard(), selectDashboard);
			else if (selectDashboard)
				customTabControl1.SelectedTab = customTabControl1.PermanentTab;
		}

		private void ادارةمجموعاتالاصنافToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		private void ادارةالأصنافوالمنتجاتToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		public void فاتورةالمبيعاتToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		public void فاتورةالمشترياتToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		private void فاتورةرصيدافتتاحيمنتجاتToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		private void فاتورةمردوداتالمبيعاتToolStripMenuItem1_Click(object sender, EventArgs e)
		{
		}

		private void testToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		private void ts9_Click(object sender, EventArgs e)
		{
		}

		private void serverType_CheckedChanged(object sender, EventArgs e)
		{
		}

		private void فاتورةمردوداتالمشترياتToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		public void تقريرالمخازنToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		private void تقريرالأضنافToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		private void تجربةToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		private void تقريردفترالاستاذالعامToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frm_ProfessorNoteBook));
		}

		private void تقريراسعارالأصنافToolStripMenuItem_Click(object sender, EventArgs e)
		{
			MessageBox.Show(Program.Perm_groupID.ToString());
		}

		public void تقريرالفواتيرToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		private void ادارةالفروعToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frm_BranchesGroups));
		}

		private void تقريراسعارالأصنافToolStripMenuItem1_Click(object sender, EventArgs e)
		{
		}

		private void تقريرعملياتالبيعوالشراءاليوميToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		private void sQLQUERYToolStripMenuItem_Click(object sender, EventArgs e)
		{
			new frm_Sql().ShowDialog();
		}

		private void toolStripMenuItem7_Click_1(object sender, EventArgs e)
		{
			new frm_sendToEmail("").ShowDialog();
		}

		private void تحديثالبياناتToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (Program.groupUser_id.ToString() == "" || Program.groupUser_id <= 0 || Program.groupUser_id.ToString().Trim().Length <= 0)
			{
				cls_Messages.Error_M("يجب اعادة تسجيل الدخول قبل عملية تحديث البيانات");
				return;
			}
			getInit();
			dataBase.createAllTables(dataAcess.Properties.Settings.Default.database, showMassages: true);
			if (Station_System.Properties.Settings.Default.firstAccount > 0)
			{
				cls_Messages.Info_M("تمت العملية بنجاح", "تحديث");
			}
		}

		private void تحديثالبياناتToolStripMenuItem1_Click(object sender, EventArgs e)
		{
			getInit();
			cls_Messages.Info_M("تمت العملية بنجاح", "تحديث البيانات");
		}

		private void dashBourdToolStripMenuItem_Click(object sender, EventArgs e)
		{
			OpenDashboard();
		}

		private void ms_borders_Click(object sender, EventArgs e)
		{
		}

		private void تستToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		private void sssToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frmAccounts));
		}

		private void dssdToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frmAccountsReports));
		}

		private void تهيئةنظامالمحطاتToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frmPumps));
		}

		private void العملياتاليوميةToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frmDailySalse2));
		}

		private void الخدماتToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		private void فاتورةالمشترياتوالتوريدToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frmBuies));
		}

		private void تقريرحركةالمبيعاتToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frmReports));
		}

		private void تقريرحركةالمشترياتToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frmBuyReports));
		}

		private void تقريرالمخزونToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frmStoreReport));
		}

		private void فاتورةتوريدمشتقاتنفطيةToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frmImportMaterials));
		}

		private void تقريرعامالحركةاليوميةToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frmGeneralReport));
		}

		private void فاتورةشراءمشتقاتنفطيةToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frmSpecialBuies));
		}

		private void شاشةالمبيعات3ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frmDailySalse3));
		}

		private void فاتورةمرتجعمبيعاتToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frmReturnsMaterials));
		}

		private void اشعاراتتغييراسعاربيعالمشتقاتToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frmChangePrices));
		}

		private void تقريراجوروتكاليفشراءالمشتقاتToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frmAjoorReprt));
		}

		private void شاشةتسويةالمخزونToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frmSettlement));
		}

		private void رصيدافتتاحيمشتقاتنفطيةToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frmFirstAmountMaterials));
		}

		private void اضافةكميةاماناتجديدةToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frmIncomMaterials));
		}

		private void صرفكميةمنالاماناتToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frmSpendMaterial));
		}

		private void تقاريرالاماناتToolStripMenuItem_Click(object sender, EventArgs e)
		{
			openForm(sender, typeof(frmAmanatReport));
		}

		private void fffToolStripMenuItem_Click(object sender, EventArgs e)
		{
			new tss().ShowDialog();
		}

		private void مخططالاحصائياتلحركةالحساباتToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		private void timer1_Tick(object sender, EventArgs e)
		{
			lablDate.Text = "التاريــــخ: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
			ToolStripStatusLabel toolStripStatusLabel = lablTime;
			lablTime.Text = "الوقـــــت : " + DateTime.Now.ToString("T");
			petroxHeader.UpdateClock(DateTime.Now);
		}

		public void checkAmounts()
		{
			DataTable data = Requests.getData("select vewMain.accountName as [اسم الحساب],CONVERT(varchar(64), (CAST(abs(sum(mcamount)) AS decimal(38,18)))) as [المبلغ المبتقي],DATEDIFF(day, max(thed), '" + DateTime.Now.Date.ToString("M/d/yyyy") + "') as [عدد الايام],convert(varchar,max(thed),103) as [تاريخ اخر عملية] from vewMain,tblaccounts where vewMain.accountID=tblaccounts.id and system=0 group by vewMain.accountName having DATEDIFF(day, max(thed), '" + DateTime.Now.Date.ToString("M/d/yyyy") + "')>=" + 30 + " and sum(mcamount)<0");
			if (data.Rows.Count > 0 && data.Columns.Count > 2)
			{
				new frm_madeenShow().ShowDialog();
			}
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing) DashboardConfigurationRepository.Changed -= DashboardConfigurationChanged;
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Station_System.PL.frm_container));
			this.lbl_user_name = new System.Windows.Forms.StatusStrip();
			this.lblServerName = new System.Windows.Forms.ToolStripStatusLabel();
			this.lbl_database = new System.Windows.Forms.ToolStripStatusLabel();
			this.labl_user = new System.Windows.Forms.ToolStripStatusLabel();
			this.lablDate = new System.Windows.Forms.ToolStripStatusLabel();
			this.lablTime = new System.Windows.Forms.ToolStripStatusLabel();
			this.lblBranch = new System.Windows.Forms.ToolStripStatusLabel();
			this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
			this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
			this.timer1 = new System.Windows.Forms.Timer(this.components);
			this.tabItem2 = new DevComponents.DotNetBar.TabItem(this.components);
			this.tabItem1 = new DevComponents.DotNetBar.TabItem(this.components);
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.customTabControl1 = new special_layout.CustomTabControl();
			this.ts5 = new System.Windows.Forms.ToolStripMenuItem();
			this.دليلالحساباتToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem15 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator11 = new System.Windows.Forms.ToolStripSeparator();
			this.toolStripMenuItem16 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem17 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator12 = new System.Windows.Forms.ToolStripSeparator();
			this.toolStripMenuItem5 = new System.Windows.Forms.ToolStripMenuItem();
			this.مجموعاتالحساباتToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator15 = new System.Windows.Forms.ToolStripSeparator();
			this.دليلالصناديقToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.جردالصناديقToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.ts3 = new System.Windows.Forms.ToolStripMenuItem();
			this.شراءالعملاتToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.بيعالعملاتToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.تقاريرالبيعوالشراءToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
			this.toolStripMenuItem13 = new System.Windows.Forms.ToolStripMenuItem();
			this.بيعالعملاتالنقديةToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.تقاريربيعوشراءالعملاتالنقديةToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
			this.دليلالعملاتToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.ts2 = new System.Windows.Forms.ToolStripMenuItem();
			this.سندقبضعملاءToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.سندصرفعملاءToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.multiReceiptToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
			this.القيودالبسيطةToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.القيودالمزدوجةToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
			this.رصيدافتتاحيToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.تقاريرالسنداتToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.ts6 = new System.Windows.Forms.ToolStripMenuItem();
			this.كشفحسابToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.نقديةالصندوقToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.تقريردفترالاستاذالعامToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.تقريرالأرصدةالشهريةللحساباتToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator13 = new System.Windows.Forms.ToolStripSeparator();
			this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator14 = new System.Windows.Forms.ToolStripSeparator();
			this.تقريركشفحسابتجميعحسبالفروعToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.تقريرفوارقصرفالعملاتToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.ts7 = new System.Windows.Forms.ToolStripMenuItem();
			this.ميزانالمراجعةToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator10 = new System.Windows.Forms.ToolStripSeparator();
			this.قيودالاقفالToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.قائمةالمركزالماليToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator9 = new System.Windows.Forms.ToolStripSeparator();
			this.فوارقصرفالعملاتToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.قيودالإقفالToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator21 = new System.Windows.Forms.ToolStripSeparator();
			this.مخططالاحصائياتلحركةالحساباتToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.ts8 = new System.Windows.Forms.ToolStripMenuItem();
			this.ادارةالفروعToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.دليلمجموعاتالمستخدمينToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.دليلالمستخدمينToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.الصلاحياتToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem18 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator16 = new System.Windows.Forms.ToolStripSeparator();
			this.تغييركلمةالمرورToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.تسجيلالخروجToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem20 = new System.Windows.Forms.ToolStripMenuItem();
			this.معلوماتشخصيةToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.قفلالعملياتToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.sssToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.dssdToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.ts9 = new System.Windows.Forms.ToolStripMenuItem();
			this.الاعداداتالعامةللنظامToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.الاعداداتToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.اعداداتالفروعToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.عرضالمكوناتToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.تحديثالبياناتToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.sQLQUERYToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem7 = new System.Windows.Forms.ToolStripMenuItem();
			this.تحديثالبياناتToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
			this.dashBourdToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.fffToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
			this.tS_new = new System.Windows.Forms.ToolStripMenuItem();
			this.tS_open = new System.Windows.Forms.ToolStripMenuItem();
			this.tS_Save = new System.Windows.Forms.ToolStripMenuItem();
			this.lin1 = new System.Windows.Forms.ToolStripSeparator();
			this.tS_Backup = new System.Windows.Forms.ToolStripMenuItem();
			this.tS_restor = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
			this.ts_Db = new System.Windows.Forms.ToolStripMenuItem();
			this.serverType = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
			this.تستToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.menuStrip2 = new System.Windows.Forms.MenuStrip();
			this.petroxHeader = new Station_System.PL.PetroXHeader();
			this.المحطاتToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.شاشةالمبيعات3ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.فاتورةمرتجعمبيعاتToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.شاشةتسويةالمخزونToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.الخدماتToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
			this.فاتورةشراءمشتقاتنفطيةToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.فاتورةتوريدمشتقاتنفطيةToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.فاتورةصرفمشتقاتToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.فاتورةالمشترياتوالتوريدToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator8 = new System.Windows.Forms.ToolStripSeparator();
			this.اشعاراتتغييراسعاربيعالمشتقاتToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator17 = new System.Windows.Forms.ToolStripSeparator();
			this.رصيدافتتاحيمشتقاتنفطيةToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator18 = new System.Windows.Forms.ToolStripSeparator();
			this.العملياتاليوميةToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.تهيئةنظامالمحطاتToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.tanksSetupToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.tankTransferToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.tankConsumptionStartToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.tankQuantityReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.الأماناتToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.اضافةكميةاماناتجديدةToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.صرفكميةمنالاماناتToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.تقاريرالاماناتToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.تقاريرالمحطةToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.تقريرحركةالمبيعاتToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.تقريرحركةالمشترياتToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.تقريرعامالحركةاليوميةToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.تقريرالمخزونToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.تقريراجوروتكاليفشراءالمشتقاتToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.lbl_user_name.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.customTabControl1).BeginInit();
			this.menuStrip2.SuspendLayout();
			base.SuspendLayout();
			this.lbl_user_name.BackColor = System.Drawing.Color.GhostWhite;
			this.lbl_user_name.Font = new System.Drawing.Font("Segoe UI", 9f);
			this.lbl_user_name.ImageScalingSize = new System.Drawing.Size(22, 22);
			this.lbl_user_name.Items.AddRange(new System.Windows.Forms.ToolStripItem[6] { this.lblServerName, this.lbl_database, this.labl_user, this.lablDate, this.lablTime, this.lblBranch });
			this.lbl_user_name.Location = new System.Drawing.Point(0, 486);
			this.lbl_user_name.Name = "lbl_user_name";
			this.lbl_user_name.RenderMode = System.Windows.Forms.ToolStripRenderMode.ManagerRenderMode;
			this.lbl_user_name.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.lbl_user_name.Size = new System.Drawing.Size(1710, 24);
			this.lbl_user_name.TabIndex = 1;
			this.lbl_user_name.Text = "المستخدم:";
			this.lblServerName.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.All;
			this.lblServerName.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
			this.lblServerName.Name = "lblServerName";
			this.lblServerName.Size = new System.Drawing.Size(119, 19);
			this.lblServerName.Text = "الخادم: جاري الاتصال...";
			this.lbl_database.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.All;
			this.lbl_database.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
			this.lbl_database.Margin = new System.Windows.Forms.Padding(7, 3, 0, 2);
			this.lbl_database.Name = "lbl_database";
			this.lbl_database.Size = new System.Drawing.Size(81, 19);
			this.lbl_database.Text = "قاعدة البيانات:";
			this.labl_user.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.All;
			this.labl_user.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
			this.labl_user.Margin = new System.Windows.Forms.Padding(7, 3, 0, 2);
			this.labl_user.Name = "labl_user";
			this.labl_user.Size = new System.Drawing.Size(85, 19);
			this.labl_user.Text = "اسم المستخدم:";
			this.lablDate.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.All;
			this.lablDate.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
			this.lablDate.Margin = new System.Windows.Forms.Padding(7, 3, 0, 2);
			this.lablDate.Name = "lablDate";
			this.lablDate.Size = new System.Drawing.Size(53, 19);
			this.lablDate.Text = "التاريــــخ:";
			this.lablTime.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.All;
			this.lablTime.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
			this.lablTime.Margin = new System.Windows.Forms.Padding(7, 3, 0, 2);
			this.lablTime.Name = "lablTime";
			this.lablTime.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
			this.lablTime.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.lablTime.Size = new System.Drawing.Size(62, 19);
			this.lablTime.Text = "الوقـــــت :";
			this.lblBranch.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.All;
			this.lblBranch.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
			this.lblBranch.Margin = new System.Windows.Forms.Padding(7, 3, 0, 2);
			this.lblBranch.Name = "lblBranch";
			this.lblBranch.Size = new System.Drawing.Size(39, 19);
			this.lblBranch.Text = "الفرع:";
			this.saveFileDialog1.CheckPathExists = false;
			this.saveFileDialog1.OverwritePrompt = false;
			this.saveFileDialog1.RestoreDirectory = true;
			this.openFileDialog1.FileName = "openFileDialog1";
			this.timer1.Enabled = true;
			this.timer1.Interval = 10;
			this.timer1.Tick += new System.EventHandler(timer1_Tick);
			this.tabItem2.Name = "tabItem2";
			this.tabItem2.Text = "tabItem2";
			this.tabItem1.Name = "tabItem1";
			this.tabItem1.Text = "tabItem1";
			this.tableLayoutPanel1.BackgroundImage = PetroXBrand.ContainerBackground;
			this.tableLayoutPanel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.tableLayoutPanel1.ColumnCount = 1;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Controls.Add(this.customTabControl1, 0, 0);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Margin = System.Windows.Forms.Padding.Empty;
			this.tableLayoutPanel1.Padding = System.Windows.Forms.Padding.Empty;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 34);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 1;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1710, 452);
			this.tableLayoutPanel1.TabIndex = 14;
			this.customTabControl1.BackColor = System.Drawing.Color.Transparent;
			this.customTabControl1.ControlBox.CloseBox.Name = "";
			this.customTabControl1.ControlBox.MenuBox.Name = "menu";
			this.customTabControl1.ControlBox.Name = "con";
			this.customTabControl1.ControlBox.SubItems.AddRange(new DevComponents.DotNetBar.BaseItem[2]
			{
				this.customTabControl1.ControlBox.MenuBox,
				this.customTabControl1.ControlBox.CloseBox
			});
			this.customTabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.customTabControl1.Location = System.Drawing.Point.Empty;
			this.customTabControl1.Margin = System.Windows.Forms.Padding.Empty;
			this.customTabControl1.Padding = System.Windows.Forms.Padding.Empty;
			this.customTabControl1.Name = "customTabControl1";
			this.customTabControl1.ReorderTabsEnabled = true;
			this.customTabControl1.SelectedTabFont = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.customTabControl1.SelectedTabIndex = -1;
			this.customTabControl1.Size = new System.Drawing.Size(1704, 432);
			this.customTabControl1.TabFont = new System.Drawing.Font("Tahoma", 8f);
			this.customTabControl1.TabIndex = 0;
			this.customTabControl1.Visible = false;
			this.ts5.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[11]
			{
				this.دليلالحساباتToolStripMenuItem, this.toolStripMenuItem15, this.toolStripSeparator11, this.toolStripMenuItem16, this.toolStripMenuItem17, this.toolStripSeparator12, this.toolStripMenuItem5, this.مجموعاتالحساباتToolStripMenuItem, this.toolStripSeparator15, this.دليلالصناديقToolStripMenuItem,
				this.جردالصناديقToolStripMenuItem
			});
			this.ts5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f);
			this.ts5.Image = Station_System.Properties.Resources.new_accounting64;
			this.ts5.Margin = new System.Windows.Forms.Padding(2, 0, 0, 0);
			this.ts5.Name = "ts5";
			this.ts5.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
			this.ts5.Size = new System.Drawing.Size(118, 30);
			this.ts5.Text = "إدارة الحسابات";
			this.دليلالحساباتToolStripMenuItem.Name = "دليلالحساباتToolStripMenuItem";
			this.دليلالحساباتToolStripMenuItem.Size = new System.Drawing.Size(256, 22);
			this.دليلالحساباتToolStripMenuItem.Text = "دليل الحسابات";
			this.دليلالحساباتToolStripMenuItem.Click += new System.EventHandler(دليلالحساباتToolStripMenuItem_Click);
			this.toolStripMenuItem15.Name = "toolStripMenuItem15";
			this.toolStripMenuItem15.Size = new System.Drawing.Size(256, 22);
			this.toolStripMenuItem15.Text = "معلومات الحسابات";
			this.toolStripMenuItem15.Click += new System.EventHandler(toolStripMenuItem15_Click);
			this.toolStripSeparator11.Name = "toolStripSeparator11";
			this.toolStripSeparator11.Size = new System.Drawing.Size(253, 6);
			this.toolStripMenuItem16.Name = "toolStripMenuItem16";
			this.toolStripMenuItem16.Size = new System.Drawing.Size(256, 22);
			this.toolStripMenuItem16.Text = "مطابقة الارصدة";
			this.toolStripMenuItem16.Click += new System.EventHandler(toolStripMenuItem16_Click);
			this.toolStripMenuItem17.Name = "toolStripMenuItem17";
			this.toolStripMenuItem17.Size = new System.Drawing.Size(256, 22);
			this.toolStripMenuItem17.Text = "تسقيف الحسابات";
			this.toolStripMenuItem17.Click += new System.EventHandler(toolStripMenuItem17_Click);
			this.toolStripSeparator12.Name = "toolStripSeparator12";
			this.toolStripSeparator12.Size = new System.Drawing.Size(253, 6);
			this.toolStripSeparator12.Visible = false;
			this.toolStripMenuItem5.Name = "toolStripMenuItem5";
			this.toolStripMenuItem5.Size = new System.Drawing.Size(256, 22);
			this.toolStripMenuItem5.Text = "استثاء الحسابات المحمية بمجموعات";
			this.toolStripMenuItem5.Click += new System.EventHandler(toolStripMenuItem5_Click_1);
			this.مجموعاتالحساباتToolStripMenuItem.Name = "مجموعاتالحساباتToolStripMenuItem";
			this.مجموعاتالحساباتToolStripMenuItem.Size = new System.Drawing.Size(256, 22);
			this.مجموعاتالحساباتToolStripMenuItem.Text = "مجموعات الحسابات";
			this.مجموعاتالحساباتToolStripMenuItem.Click += new System.EventHandler(مجموعاتالحساباتToolStripMenuItem_Click);
			this.toolStripSeparator15.Name = "toolStripSeparator15";
			this.toolStripSeparator15.Size = new System.Drawing.Size(253, 6);
			this.دليلالصناديقToolStripMenuItem.Name = "دليلالصناديقToolStripMenuItem";
			this.دليلالصناديقToolStripMenuItem.Size = new System.Drawing.Size(256, 22);
			this.دليلالصناديقToolStripMenuItem.Text = "دليل الصناديق";
			this.دليلالصناديقToolStripMenuItem.Click += new System.EventHandler(دليلالصناديقToolStripMenuItem_Click);
			this.جردالصناديقToolStripMenuItem.Name = "جردالصناديقToolStripMenuItem";
			this.جردالصناديقToolStripMenuItem.Size = new System.Drawing.Size(256, 22);
			this.جردالصناديقToolStripMenuItem.Text = "جرد الصناديق";
			this.جردالصناديقToolStripMenuItem.Click += new System.EventHandler(جردالصناديقToolStripMenuItem_Click);
			this.ts3.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[9] { this.شراءالعملاتToolStripMenuItem, this.بيعالعملاتToolStripMenuItem, this.تقاريرالبيعوالشراءToolStripMenuItem, this.toolStripSeparator4, this.toolStripMenuItem13, this.بيعالعملاتالنقديةToolStripMenuItem, this.تقاريربيعوشراءالعملاتالنقديةToolStripMenuItem, this.toolStripSeparator5, this.دليلالعملاتToolStripMenuItem });
			this.ts3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f);
			this.ts3.Image = Station_System.Properties.Resources.new_money64;
			this.ts3.Margin = new System.Windows.Forms.Padding(2, 0, 0, 0);
			this.ts3.Name = "ts3";
			this.ts3.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
			this.ts3.Size = new System.Drawing.Size(136, 30);
			this.ts3.Text = "بيع وشراء العملات";
			this.شراءالعملاتToolStripMenuItem.Name = "شراءالعملاتToolStripMenuItem";
			this.شراءالعملاتToolStripMenuItem.Size = new System.Drawing.Size(238, 22);
			this.شراءالعملاتToolStripMenuItem.Text = "شراء العملات";
			this.شراءالعملاتToolStripMenuItem.Click += new System.EventHandler(شراءالعملاتToolStripMenuItem_Click);
			this.بيعالعملاتToolStripMenuItem.Name = "بيعالعملاتToolStripMenuItem";
			this.بيعالعملاتToolStripMenuItem.Size = new System.Drawing.Size(238, 22);
			this.بيعالعملاتToolStripMenuItem.Text = "بيع العملات";
			this.بيعالعملاتToolStripMenuItem.Click += new System.EventHandler(بيعالعملاتToolStripMenuItem_Click);
			this.تقاريرالبيعوالشراءToolStripMenuItem.Name = "تقاريرالبيعوالشراءToolStripMenuItem";
			this.تقاريرالبيعوالشراءToolStripMenuItem.Size = new System.Drawing.Size(238, 22);
			this.تقاريرالبيعوالشراءToolStripMenuItem.Text = "تقارير البيع والشراء";
			this.تقاريرالبيعوالشراءToolStripMenuItem.Click += new System.EventHandler(تقاريرالبيعوالشراءToolStripMenuItem_Click);
			this.toolStripSeparator4.Name = "toolStripSeparator4";
			this.toolStripSeparator4.Size = new System.Drawing.Size(235, 6);
			this.toolStripSeparator4.Visible = false;
			this.toolStripMenuItem13.Name = "toolStripMenuItem13";
			this.toolStripMenuItem13.Size = new System.Drawing.Size(238, 22);
			this.toolStripMenuItem13.Text = "شراء العملات النقدية";
			this.toolStripMenuItem13.Visible = false;
			this.toolStripMenuItem13.Click += new System.EventHandler(toolStripMenuItem13_Click);
			this.بيعالعملاتالنقديةToolStripMenuItem.Name = "بيعالعملاتالنقديةToolStripMenuItem";
			this.بيعالعملاتالنقديةToolStripMenuItem.Size = new System.Drawing.Size(238, 22);
			this.بيعالعملاتالنقديةToolStripMenuItem.Text = "بيع العملات النقدية";
			this.بيعالعملاتالنقديةToolStripMenuItem.Visible = false;
			this.بيعالعملاتالنقديةToolStripMenuItem.Click += new System.EventHandler(بيعالعملاتالنقديةToolStripMenuItem_Click);
			this.تقاريربيعوشراءالعملاتالنقديةToolStripMenuItem.Name = "تقاريربيعوشراءالعملاتالنقديةToolStripMenuItem";
			this.تقاريربيعوشراءالعملاتالنقديةToolStripMenuItem.Size = new System.Drawing.Size(238, 22);
			this.تقاريربيعوشراءالعملاتالنقديةToolStripMenuItem.Text = "تقارير بيع وشراء العملات النقدية";
			this.تقاريربيعوشراءالعملاتالنقديةToolStripMenuItem.Visible = false;
			this.تقاريربيعوشراءالعملاتالنقديةToolStripMenuItem.Click += new System.EventHandler(تقاريربيعوشراءالعملاتالنقديةToolStripMenuItem_Click);
			this.toolStripSeparator5.Name = "toolStripSeparator5";
			this.toolStripSeparator5.Size = new System.Drawing.Size(235, 6);
			this.toolStripSeparator5.Visible = false;
			this.دليلالعملاتToolStripMenuItem.Name = "دليلالعملاتToolStripMenuItem";
			this.دليلالعملاتToolStripMenuItem.Size = new System.Drawing.Size(238, 22);
			this.دليلالعملاتToolStripMenuItem.Text = "دليل العملات";
			this.دليلالعملاتToolStripMenuItem.Click += new System.EventHandler(دليلالعملاتToolStripMenuItem_Click);
			this.ts2.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.سندقبضعملاءToolStripMenuItem, this.سندصرفعملاءToolStripMenuItem, this.toolStripSeparator6, this.multiReceiptToolStripMenuItem, new ToolStripSeparator { Name="multiReceiptSeparator" }, this.القيودالبسيطةToolStripMenuItem, this.القيودالمزدوجةToolStripMenuItem, this.toolStripSeparator7, this.رصيدافتتاحيToolStripMenuItem, this.تقاريرالسنداتToolStripMenuItem });
			this.multiReceiptToolStripMenuItem.Name = "multiReceiptToolStripMenuItem";
			this.multiReceiptToolStripMenuItem.Text = "سند قبض متعدد";
			this.multiReceiptToolStripMenuItem.Click += delegate { if (multiReceiptToolStripMenuItem.Enabled && multiReceiptToolStripMenuItem.Available) openForm(multiReceiptToolStripMenuItem, typeof(frmMultiReceipt)); };
			this.ts2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f);
			this.ts2.Image = Station_System.Properties.Resources.new_sellMoney64;
			this.ts2.Margin = new System.Windows.Forms.Padding(2, 0, 0, 0);
			this.ts2.Name = "ts2";
			this.ts2.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
			this.ts2.Size = new System.Drawing.Size(91, 30);
			this.ts2.Text = "السندات";
			this.سندقبضعملاءToolStripMenuItem.Name = "سندقبضعملاءToolStripMenuItem";
			this.سندقبضعملاءToolStripMenuItem.Size = new System.Drawing.Size(170, 22);
			this.سندقبضعملاءToolStripMenuItem.Text = "سند قبض عملاء";
			this.سندقبضعملاءToolStripMenuItem.Click += new System.EventHandler(سندقبضعملاءToolStripMenuItem_Click);
			this.سندصرفعملاءToolStripMenuItem.Name = "سندصرفعملاءToolStripMenuItem";
			this.سندصرفعملاءToolStripMenuItem.Size = new System.Drawing.Size(170, 22);
			this.سندصرفعملاءToolStripMenuItem.Text = "سند صرف عملاء";
			this.سندصرفعملاءToolStripMenuItem.Click += new System.EventHandler(سندصرفعملاءToolStripMenuItem_Click);
			this.toolStripSeparator6.Name = "toolStripSeparator6";
			this.toolStripSeparator6.Size = new System.Drawing.Size(167, 6);
			this.القيودالبسيطةToolStripMenuItem.Name = "القيودالبسيطةToolStripMenuItem";
			this.القيودالبسيطةToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F8;
			this.القيودالبسيطةToolStripMenuItem.Size = new System.Drawing.Size(170, 22);
			this.القيودالبسيطةToolStripMenuItem.Text = "القيود البسيطة";
			this.القيودالبسيطةToolStripMenuItem.Click += new System.EventHandler(القيودالبسيطةToolStripMenuItem_Click);
			this.القيودالمزدوجةToolStripMenuItem.Name = "القيودالمزدوجةToolStripMenuItem";
			this.القيودالمزدوجةToolStripMenuItem.Size = new System.Drawing.Size(170, 22);
			this.القيودالمزدوجةToolStripMenuItem.Text = "القيود المزدوجة";
			this.القيودالمزدوجةToolStripMenuItem.Click += new System.EventHandler(القيودالمزدوجةToolStripMenuItem_Click);
			this.toolStripSeparator7.Name = "toolStripSeparator7";
			this.toolStripSeparator7.Size = new System.Drawing.Size(167, 6);
			this.رصيدافتتاحيToolStripMenuItem.Name = "رصيدافتتاحيToolStripMenuItem";
			this.رصيدافتتاحيToolStripMenuItem.Size = new System.Drawing.Size(170, 22);
			this.رصيدافتتاحيToolStripMenuItem.Text = "رصيد افتتاحي";
			this.رصيدافتتاحيToolStripMenuItem.Click += new System.EventHandler(رصيدافتتاحيToolStripMenuItem_Click);
			this.تقاريرالسنداتToolStripMenuItem.Name = "تقاريرالسنداتToolStripMenuItem";
			this.تقاريرالسنداتToolStripMenuItem.Size = new System.Drawing.Size(170, 22);
			this.تقاريرالسنداتToolStripMenuItem.Text = "تقارير السندات";
			this.تقاريرالسنداتToolStripMenuItem.Visible = false;
			this.ts6.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[9] { this.كشفحسابToolStripMenuItem, this.نقديةالصندوقToolStripMenuItem, this.تقريردفترالاستاذالعامToolStripMenuItem, this.تقريرالأرصدةالشهريةللحساباتToolStripMenuItem, this.toolStripSeparator13, this.toolStripMenuItem2, this.toolStripSeparator14, this.تقريركشفحسابتجميعحسبالفروعToolStripMenuItem, this.تقريرفوارقصرفالعملاتToolStripMenuItem });
			this.ts6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f);
			this.ts6.ForeColor = System.Drawing.Color.Black;
			this.ts6.Image = Station_System.Properties.Resources.new_rpt64;
			this.ts6.Margin = new System.Windows.Forms.Padding(2, 0, 0, 0);
			this.ts6.Name = "ts6";
			this.ts6.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
			this.ts6.Size = new System.Drawing.Size(104, 30);
			this.ts6.Text = "تقارير دورية";
			this.كشفحسابToolStripMenuItem.Name = "كشفحسابToolStripMenuItem";
			this.كشفحسابToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F9;
			this.كشفحسابToolStripMenuItem.Size = new System.Drawing.Size(270, 22);
			this.كشفحسابToolStripMenuItem.Text = "تقرير كشف حساب";
			this.كشفحسابToolStripMenuItem.Click += new System.EventHandler(كشفحسابToolStripMenuItem_Click);
			this.نقديةالصندوقToolStripMenuItem.Name = "نقديةالصندوقToolStripMenuItem";
			this.نقديةالصندوقToolStripMenuItem.Size = new System.Drawing.Size(270, 22);
			this.نقديةالصندوقToolStripMenuItem.Text = "نقدية الصناديق";
			this.نقديةالصندوقToolStripMenuItem.Click += new System.EventHandler(نقديةالصندوقToolStripMenuItem_Click);
			this.تقريردفترالاستاذالعامToolStripMenuItem.Name = "تقريردفترالاستاذالعامToolStripMenuItem";
			this.تقريردفترالاستاذالعامToolStripMenuItem.Size = new System.Drawing.Size(270, 22);
			this.تقريردفترالاستاذالعامToolStripMenuItem.Text = "تقرير دفتر الاستاذ العام";
			this.تقريردفترالاستاذالعامToolStripMenuItem.Click += new System.EventHandler(تقريردفترالاستاذالعامToolStripMenuItem_Click);
			this.تقريرالأرصدةالشهريةللحساباتToolStripMenuItem.Name = "تقريرالأرصدةالشهريةللحساباتToolStripMenuItem";
			this.تقريرالأرصدةالشهريةللحساباتToolStripMenuItem.Size = new System.Drawing.Size(270, 22);
			this.تقريرالأرصدةالشهريةللحساباتToolStripMenuItem.Text = "تقرير الأرصدة الشهرية للحسابات";
			this.تقريرالأرصدةالشهريةللحساباتToolStripMenuItem.Click += new System.EventHandler(تقريرالأرصدةالشهريةللحساباتToolStripMenuItem_Click);
			this.toolStripSeparator13.Name = "toolStripSeparator13";
			this.toolStripSeparator13.Size = new System.Drawing.Size(267, 6);
			this.toolStripMenuItem2.Name = "toolStripMenuItem2";
			this.toolStripMenuItem2.Size = new System.Drawing.Size(270, 22);
			this.toolStripMenuItem2.Text = "محفوظات العمليات";
			this.toolStripMenuItem2.Click += new System.EventHandler(toolStripMenuItem2_Click_1);
			this.toolStripSeparator14.Name = "toolStripSeparator14";
			this.toolStripSeparator14.Size = new System.Drawing.Size(267, 6);
			this.تقريركشفحسابتجميعحسبالفروعToolStripMenuItem.Name = "تقريركشفحسابتجميعحسبالفروعToolStripMenuItem";
			this.تقريركشفحسابتجميعحسبالفروعToolStripMenuItem.Size = new System.Drawing.Size(270, 22);
			this.تقريركشفحسابتجميعحسبالفروعToolStripMenuItem.Text = "تقرير كشف حساب تجميع حسب الفروع";
			this.تقريركشفحسابتجميعحسبالفروعToolStripMenuItem.Click += new System.EventHandler(تقريركشفحسابتجميعحسبالفروعToolStripMenuItem_Click);
			this.تقريرفوارقصرفالعملاتToolStripMenuItem.Name = "تقريرفوارقصرفالعملاتToolStripMenuItem";
			this.تقريرفوارقصرفالعملاتToolStripMenuItem.Size = new System.Drawing.Size(270, 22);
			this.تقريرفوارقصرفالعملاتToolStripMenuItem.Text = "تقرير حسابات الفوارق";
			this.تقريرفوارقصرفالعملاتToolStripMenuItem.Click += new System.EventHandler(تقريرفوارقصرفالعملاتToolStripMenuItem_Click);
			this.ts7.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[9] { this.ميزانالمراجعةToolStripMenuItem, this.toolStripSeparator10, this.قيودالاقفالToolStripMenuItem, this.قائمةالمركزالماليToolStripMenuItem, this.toolStripSeparator9, this.فوارقصرفالعملاتToolStripMenuItem, this.قيودالإقفالToolStripMenuItem, this.toolStripSeparator21, this.مخططالاحصائياتلحركةالحساباتToolStripMenuItem });
			this.ts7.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f);
			this.ts7.Image = Station_System.Properties.Resources.new_bill64;
			this.ts7.Margin = new System.Windows.Forms.Padding(2, 0, 0, 0);
			this.ts7.Name = "ts7";
			this.ts7.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
			this.ts7.Size = new System.Drawing.Size(106, 30);
			this.ts7.Text = "تقارير مالية";
			this.ميزانالمراجعةToolStripMenuItem.Name = "ميزانالمراجعةToolStripMenuItem";
			this.ميزانالمراجعةToolStripMenuItem.Size = new System.Drawing.Size(257, 22);
			this.ميزانالمراجعةToolStripMenuItem.Text = "ميزان المراجعة";
			this.ميزانالمراجعةToolStripMenuItem.Click += new System.EventHandler(ميزانالمراجعةToolStripMenuItem_Click);
			this.toolStripSeparator10.Name = "toolStripSeparator10";
			this.toolStripSeparator10.Size = new System.Drawing.Size(254, 6);
			this.قيودالاقفالToolStripMenuItem.Name = "قيودالاقفالToolStripMenuItem";
			this.قيودالاقفالToolStripMenuItem.Size = new System.Drawing.Size(257, 22);
			this.قيودالاقفالToolStripMenuItem.Text = "حساب الأرباح والخسائر";
			this.قيودالاقفالToolStripMenuItem.Click += new System.EventHandler(قيودالاقفالToolStripMenuItem_Click_1);
			this.قائمةالمركزالماليToolStripMenuItem.Name = "قائمةالمركزالماليToolStripMenuItem";
			this.قائمةالمركزالماليToolStripMenuItem.Size = new System.Drawing.Size(257, 22);
			this.قائمةالمركزالماليToolStripMenuItem.Text = "قائمة المركز المالي";
			this.قائمةالمركزالماليToolStripMenuItem.Click += new System.EventHandler(قائمةالمركزالماليToolStripMenuItem_Click);
			this.toolStripSeparator9.Name = "toolStripSeparator9";
			this.toolStripSeparator9.Size = new System.Drawing.Size(254, 6);
			this.فوارقصرفالعملاتToolStripMenuItem.Name = "فوارقصرفالعملاتToolStripMenuItem";
			this.فوارقصرفالعملاتToolStripMenuItem.Size = new System.Drawing.Size(257, 22);
			this.فوارقصرفالعملاتToolStripMenuItem.Text = "فوارق صرف العملات";
			this.فوارقصرفالعملاتToolStripMenuItem.Click += new System.EventHandler(فوارقصرفالعملاتToolStripMenuItem_Click);
			this.قيودالإقفالToolStripMenuItem.Name = "قيودالإقفالToolStripMenuItem";
			this.قيودالإقفالToolStripMenuItem.Size = new System.Drawing.Size(257, 22);
			this.قيودالإقفالToolStripMenuItem.Text = "قيود الإقفال";
			this.قيودالإقفالToolStripMenuItem.Click += new System.EventHandler(قيودالإقفالToolStripMenuItem_Click);
			this.toolStripSeparator21.Name = "toolStripSeparator21";
			this.toolStripSeparator21.Size = new System.Drawing.Size(254, 6);
			this.مخططالاحصائياتلحركةالحساباتToolStripMenuItem.Name = "مخططالاحصائياتلحركةالحساباتToolStripMenuItem";
			this.مخططالاحصائياتلحركةالحساباتToolStripMenuItem.Visible = false;
			this.مخططالاحصائياتلحركةالحساباتToolStripMenuItem.Size = new System.Drawing.Size(257, 22);
			this.مخططالاحصائياتلحركةالحساباتToolStripMenuItem.Text = "مخطط الاحصائيات لحركة الحسابات";
			this.مخططالاحصائياتلحركةالحساباتToolStripMenuItem.Click += new System.EventHandler(مخططالاحصائياتلحركةالحساباتToolStripMenuItem_Click);
			this.ts8.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[8] { this.ادارةالفروعToolStripMenuItem, this.دليلمجموعاتالمستخدمينToolStripMenuItem, this.دليلالمستخدمينToolStripMenuItem, this.الصلاحياتToolStripMenuItem, this.toolStripMenuItem18, this.toolStripSeparator16, this.تغييركلمةالمرورToolStripMenuItem, this.تسجيلالخروجToolStripMenuItem });
			this.ts8.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f);
			this.ts8.Image = Station_System.Properties.Resources.new_security64;
			this.ts8.Margin = new System.Windows.Forms.Padding(2, 0, 0, 0);
			this.ts8.Name = "ts8";
			this.ts8.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
			this.ts8.Size = new System.Drawing.Size(117, 30);
			this.ts8.Text = "الحماية";
			this.ادارةالفروعToolStripMenuItem.Enabled = false;
			this.ادارةالفروعToolStripMenuItem.Name = "ادارةالفروعToolStripMenuItem";
			this.ادارةالفروعToolStripMenuItem.Visible = false;
			this.ادارةالفروعToolStripMenuItem.Size = new System.Drawing.Size(215, 22);
			this.ادارةالفروعToolStripMenuItem.Text = "ادارة الفروع";
			this.ادارةالفروعToolStripMenuItem.Click += new System.EventHandler(ادارةالفروعToolStripMenuItem_Click);
			this.دليلمجموعاتالمستخدمينToolStripMenuItem.Name = "دليلمجموعاتالمستخدمينToolStripMenuItem";
			this.دليلمجموعاتالمستخدمينToolStripMenuItem.Size = new System.Drawing.Size(215, 22);
			this.دليلمجموعاتالمستخدمينToolStripMenuItem.Text = "ادارة مجموعات المستخدمين";
			this.دليلمجموعاتالمستخدمينToolStripMenuItem.Click += new System.EventHandler(دليلمجموعاتالمستخدمينToolStripMenuItem_Click);
			this.دليلالمستخدمينToolStripMenuItem.Name = "دليلالمستخدمينToolStripMenuItem";
			this.دليلالمستخدمينToolStripMenuItem.Size = new System.Drawing.Size(215, 22);
			this.دليلالمستخدمينToolStripMenuItem.Text = "ادارة المستخدمين";
			this.دليلالمستخدمينToolStripMenuItem.Click += new System.EventHandler(دليلالمستخدمينToolStripMenuItem_Click);
			this.الصلاحياتToolStripMenuItem.Name = "الصلاحياتToolStripMenuItem";
			this.الصلاحياتToolStripMenuItem.Size = new System.Drawing.Size(215, 22);
			this.الصلاحياتToolStripMenuItem.Text = "ادارة الصلاحيات";
			this.الصلاحياتToolStripMenuItem.Click += new System.EventHandler(الصلاحياتToolStripMenuItem_Click);
			this.toolStripMenuItem18.Name = "toolStripMenuItem18";
			this.toolStripMenuItem18.Size = new System.Drawing.Size(215, 22);
			this.toolStripMenuItem18.Text = "جلسات المستخدمين";
			this.toolStripMenuItem18.Visible = false;
			this.toolStripSeparator16.Name = "toolStripSeparator16";
			this.toolStripSeparator16.Size = new System.Drawing.Size(212, 6);
			this.تغييركلمةالمرورToolStripMenuItem.Name = "تغييركلمةالمرورToolStripMenuItem";
			this.تغييركلمةالمرورToolStripMenuItem.Size = new System.Drawing.Size(215, 22);
			this.تغييركلمةالمرورToolStripMenuItem.Text = "تغيير كلمة المرور";
			this.تغييركلمةالمرورToolStripMenuItem.Click += new System.EventHandler(تغييركلمةالمرورToolStripMenuItem_Click);
			this.تسجيلالخروجToolStripMenuItem.Name = "تسجيلالخروجToolStripMenuItem";
			this.تسجيلالخروجToolStripMenuItem.Size = new System.Drawing.Size(215, 22);
			this.تسجيلالخروجToolStripMenuItem.Text = "تسجيل الخروج";
			this.تسجيلالخروجToolStripMenuItem.Click += new System.EventHandler(تسجيلالخروجToolStripMenuItem_Click);
			this.toolStripMenuItem4.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[5] { this.toolStripMenuItem20, this.معلوماتشخصيةToolStripMenuItem, this.قفلالعملياتToolStripMenuItem, this.sssToolStripMenuItem, this.dssdToolStripMenuItem });
			this.toolStripMenuItem4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f);
			this.toolStripMenuItem4.Image = Station_System.Properties.Resources.new_other64;
			this.toolStripMenuItem4.Margin = new System.Windows.Forms.Padding(2, 0, 0, 0);
			this.toolStripMenuItem4.Name = "toolStripMenuItem4";
			this.toolStripMenuItem4.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
			this.toolStripMenuItem4.Size = new System.Drawing.Size(71, 30);
			this.toolStripMenuItem4.Text = "أخرى";
			this.toolStripMenuItem4.Click += new System.EventHandler(toolStripMenuItem4_Click);
			this.toolStripMenuItem20.Name = "toolStripMenuItem20";
			this.toolStripMenuItem20.Size = new System.Drawing.Size(162, 22);
			this.toolStripMenuItem20.Text = "دليل الموظفين";
			this.toolStripMenuItem20.Click += new System.EventHandler(toolStripMenuItem20_Click);
			this.معلوماتشخصيةToolStripMenuItem.Name = "معلوماتشخصيةToolStripMenuItem";
			this.معلوماتشخصيةToolStripMenuItem.Size = new System.Drawing.Size(162, 22);
			this.معلوماتشخصيةToolStripMenuItem.Text = "معلومات شخصية";
			this.معلوماتشخصيةToolStripMenuItem.Click += new System.EventHandler(معلوماتشخصيةToolStripMenuItem_Click);
			this.قفلالعملياتToolStripMenuItem.Name = "قفلالعملياتToolStripMenuItem";
			this.قفلالعملياتToolStripMenuItem.Size = new System.Drawing.Size(162, 22);
			this.قفلالعملياتToolStripMenuItem.Text = "قفل العمليات";
			this.قفلالعملياتToolStripMenuItem.Click += new System.EventHandler(قفلالعملياتToolStripMenuItem_Click);
			this.sssToolStripMenuItem.Name = "sssToolStripMenuItem";
			this.sssToolStripMenuItem.Size = new System.Drawing.Size(162, 22);
			this.sssToolStripMenuItem.Text = "sss";
			this.sssToolStripMenuItem.Visible = false;
			this.sssToolStripMenuItem.Click += new System.EventHandler(sssToolStripMenuItem_Click);
			this.dssdToolStripMenuItem.Name = "dssdToolStripMenuItem";
			this.dssdToolStripMenuItem.Size = new System.Drawing.Size(162, 22);
			this.dssdToolStripMenuItem.Text = "dssd";
			this.dssdToolStripMenuItem.Visible = false;
			this.dssdToolStripMenuItem.Click += new System.EventHandler(dssdToolStripMenuItem_Click);
			this.ts9.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[10] { this.الاعداداتالعامةللنظامToolStripMenuItem, this.الاعداداتToolStripMenuItem, this.اعداداتالفروعToolStripMenuItem, this.عرضالمكوناتToolStripMenuItem, this.تحديثالبياناتToolStripMenuItem, this.sQLQUERYToolStripMenuItem, this.toolStripMenuItem7, this.تحديثالبياناتToolStripMenuItem1, this.dashBourdToolStripMenuItem, this.fffToolStripMenuItem });
			this.ts9.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f);
			this.ts9.Image = Station_System.Properties.Resources.new_tools64;
			this.ts9.Margin = new System.Windows.Forms.Padding(2, 0, 0, 0);
			this.ts9.Name = "ts9";
			this.ts9.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
			this.ts9.Size = new System.Drawing.Size(99, 30);
			this.ts9.Text = "تهيئة";
			this.ts9.Click += new System.EventHandler(ts9_Click);
			this.الاعداداتالعامةللنظامToolStripMenuItem.Name = "الاعداداتالعامةللنظامToolStripMenuItem";
			this.الاعداداتالعامةللنظامToolStripMenuItem.Size = new System.Drawing.Size(190, 22);
			this.الاعداداتالعامةللنظامToolStripMenuItem.Text = "الاعدادات العامة للنظام";
			this.الاعداداتالعامةللنظامToolStripMenuItem.Visible = false;
			this.الاعداداتالعامةللنظامToolStripMenuItem.Click += new System.EventHandler(الاعداداتالعامةللنظامToolStripMenuItem_Click);
			this.الاعداداتToolStripMenuItem.Name = "الاعداداتToolStripMenuItem";
			this.الاعداداتToolStripMenuItem.Size = new System.Drawing.Size(190, 22);
			this.الاعداداتToolStripMenuItem.Text = "الاعدادات";
			this.الاعداداتToolStripMenuItem.Click += new System.EventHandler(الاعداداتToolStripMenuItem_Click);
			this.اعداداتالفروعToolStripMenuItem.Name = "اعداداتالفروعToolStripMenuItem";
			this.اعداداتالفروعToolStripMenuItem.Size = new System.Drawing.Size(190, 22);
			this.اعداداتالفروعToolStripMenuItem.Text = "اعدادات الفروع";
			this.اعداداتالفروعToolStripMenuItem.Click += new System.EventHandler(اعداداتالفروعToolStripMenuItem_Click);
			this.عرضالمكوناتToolStripMenuItem.Name = "عرضالمكوناتToolStripMenuItem";
			this.عرضالمكوناتToolStripMenuItem.Size = new System.Drawing.Size(190, 22);
			this.عرضالمكوناتToolStripMenuItem.Text = "عرض المكونات";
			this.عرضالمكوناتToolStripMenuItem.Visible = false;
			this.عرضالمكوناتToolStripMenuItem.Click += new System.EventHandler(عرضالمكوناتToolStripMenuItem_Click);
			this.تحديثالبياناتToolStripMenuItem.Name = "تحديثالبياناتToolStripMenuItem";
			this.تحديثالبياناتToolStripMenuItem.Size = new System.Drawing.Size(190, 22);
			this.تحديثالبياناتToolStripMenuItem.Text = "تحديث البيانات";
			this.تحديثالبياناتToolStripMenuItem.Click += new System.EventHandler(تحديثالبياناتToolStripMenuItem_Click);
			this.sQLQUERYToolStripMenuItem.Name = "sQLQUERYToolStripMenuItem";
			this.sQLQUERYToolStripMenuItem.Visible = false;
			this.sQLQUERYToolStripMenuItem.Size = new System.Drawing.Size(190, 22);
			this.sQLQUERYToolStripMenuItem.Text = "SQL QUERY";
			this.sQLQUERYToolStripMenuItem.Click += new System.EventHandler(sQLQUERYToolStripMenuItem_Click);
			this.toolStripMenuItem7.Name = "toolStripMenuItem7";
			this.toolStripMenuItem7.Size = new System.Drawing.Size(190, 22);
			this.toolStripMenuItem7.Text = "sendEmail";
			this.toolStripMenuItem7.Visible = false;
			this.toolStripMenuItem7.Click += new System.EventHandler(toolStripMenuItem7_Click_1);
			this.تحديثالبياناتToolStripMenuItem1.Name = "تحديثالبياناتToolStripMenuItem1";
			this.تحديثالبياناتToolStripMenuItem1.Size = new System.Drawing.Size(190, 22);
			this.تحديثالبياناتToolStripMenuItem1.Text = "تحديث البيانات";
			this.تحديثالبياناتToolStripMenuItem1.Visible = false;
			this.تحديثالبياناتToolStripMenuItem1.Click += new System.EventHandler(تحديثالبياناتToolStripMenuItem1_Click);
			this.dashBourdToolStripMenuItem.Name = "dashBourdToolStripMenuItem";
			this.dashBourdToolStripMenuItem.Size = new System.Drawing.Size(190, 22);
			this.dashBourdToolStripMenuItem.Text = "DashBourd";
			this.dashBourdToolStripMenuItem.Visible = false;
			this.dashBourdToolStripMenuItem.Click += new System.EventHandler(dashBourdToolStripMenuItem_Click);
			this.fffToolStripMenuItem.Name = "fffToolStripMenuItem";
			this.fffToolStripMenuItem.Size = new System.Drawing.Size(190, 22);
			this.fffToolStripMenuItem.Text = "fff";
			this.fffToolStripMenuItem.Visible = false;
			this.fffToolStripMenuItem.Click += new System.EventHandler(fffToolStripMenuItem_Click);
			this.toolStripMenuItem3.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[11]
			{
				this.tS_new, this.tS_open, this.tS_Save, this.lin1, this.tS_Backup, this.tS_restor, this.toolStripSeparator2, this.ts_Db, this.serverType, this.toolStripSeparator3,
				this.تستToolStripMenuItem
			});
			this.toolStripMenuItem3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f);
			this.toolStripMenuItem3.Image = Station_System.Properties.Resources.new_file64;
			this.toolStripMenuItem3.Margin = new System.Windows.Forms.Padding(2, 0, 0, 0);
			this.toolStripMenuItem3.Name = "toolStripMenuItem3";
			this.toolStripMenuItem3.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
			this.toolStripMenuItem3.Size = new System.Drawing.Size(81, 30);
			this.toolStripMenuItem3.Text = "ملف";
			this.tS_new.Name = "tS_new";
			this.tS_new.Size = new System.Drawing.Size(253, 22);
			this.tS_new.Text = "قاعدة بيانات جديدة";
			this.tS_new.Click += new System.EventHandler(toolStripMenuItem5_Click);
			this.tS_open.Name = "tS_open";
			this.tS_open.Size = new System.Drawing.Size(253, 22);
			this.tS_open.Text = "الاتصال بقاعدة البيانات";
			this.tS_open.Click += new System.EventHandler(toolStripMenuItem6_Click);
			this.tS_Save.Name = "tS_Save";
			this.tS_Save.Size = new System.Drawing.Size(253, 22);
			this.tS_Save.Text = "حفظ قاعدة البيانات";
			this.tS_Save.Visible = false;
			this.tS_Save.Click += new System.EventHandler(حفظباسمToolStripMenuItem_Click);
			this.lin1.Name = "lin1";
			this.lin1.Size = new System.Drawing.Size(250, 6);
			this.tS_Backup.Name = "tS_Backup";
			this.tS_Backup.Size = new System.Drawing.Size(253, 22);
			this.tS_Backup.Text = "نسخ احتياطي للبيانات";
			this.tS_Backup.Click += new System.EventHandler(toolStripMenuItem8_Click);
			this.tS_restor.Name = "tS_restor";
			this.tS_restor.Size = new System.Drawing.Size(253, 22);
			this.tS_restor.Text = "استعادة نسخة احتياطية";
			this.tS_restor.Click += new System.EventHandler(toolStripMenuItem9_Click);
			this.toolStripSeparator2.Name = "toolStripSeparator2";
			this.toolStripSeparator2.Size = new System.Drawing.Size(250, 6);
			this.ts_Db.Name = "ts_Db";
			this.ts_Db.Size = new System.Drawing.Size(253, 22);
			this.ts_Db.Text = "قاعدة البيانات الحالية";
			this.ts_Db.Click += new System.EventHandler(toolStripMenuItem7_Click);
			this.serverType.Checked = true;
			this.serverType.CheckOnClick = true;
			this.serverType.CheckState = System.Windows.Forms.CheckState.Checked;
			this.serverType.Name = "serverType";
			this.serverType.Size = new System.Drawing.Size(253, 22);
			this.serverType.Text = "استخدام كجهاز رئيسي -جهاز فرعي";
			this.serverType.CheckedChanged += new System.EventHandler(serverType_CheckedChanged);
			this.serverType.Click += new System.EventHandler(serverType_Click);
			this.toolStripSeparator3.Name = "toolStripSeparator3";
			this.toolStripSeparator3.Size = new System.Drawing.Size(250, 6);
			this.تستToolStripMenuItem.Name = "تستToolStripMenuItem";
			this.تستToolStripMenuItem.Size = new System.Drawing.Size(253, 22);
			this.تستToolStripMenuItem.Text = "تست";
			this.تستToolStripMenuItem.Click += new System.EventHandler(تستToolStripMenuItem_Click);
			this.menuStrip2.BackColor = System.Drawing.Color.White;
			this.menuStrip2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.menuStrip2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.menuStrip2.ImageScalingSize = new System.Drawing.Size(22, 22);
			this.menuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[12]
			{
				this.toolStripMenuItem3, this.ts5, this.المحطاتToolStripMenuItem, this.الأماناتToolStripMenuItem, this.تقاريرالمحطةToolStripMenuItem, this.ts3, this.ts2, this.ts6, this.ts7, this.ts8,
				this.ts9, this.toolStripMenuItem4
			});
			this.menuStrip2.Location = new System.Drawing.Point(0, 0);
			this.menuStrip2.Name = "menuStrip2";
			this.menuStrip2.Padding = new System.Windows.Forms.Padding(0, 2, 8, 2);
			this.menuStrip2.Size = new System.Drawing.Size(1710, 34);
			this.menuStrip2.TabIndex = 2;
			this.menuStrip2.Text = "menuStrip2";
			this.المحطاتToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[19]
			{
				this.شاشةالمبيعات3ToolStripMenuItem, this.فاتورةمرتجعمبيعاتToolStripMenuItem, this.شاشةتسويةالمخزونToolStripMenuItem, this.الخدماتToolStripMenuItem, this.toolStripSeparator1, this.فاتورةشراءمشتقاتنفطيةToolStripMenuItem, this.فاتورةتوريدمشتقاتنفطيةToolStripMenuItem, this.فاتورةصرفمشتقاتToolStripMenuItem, this.فاتورةالمشترياتوالتوريدToolStripMenuItem, this.toolStripSeparator8,
				this.اشعاراتتغييراسعاربيعالمشتقاتToolStripMenuItem, this.toolStripSeparator17, this.رصيدافتتاحيمشتقاتنفطيةToolStripMenuItem, this.toolStripSeparator18, this.العملياتاليوميةToolStripMenuItem, this.تهيئةنظامالمحطاتToolStripMenuItem, this.tanksSetupToolStripMenuItem, this.tankTransferToolStripMenuItem, this.tankConsumptionStartToolStripMenuItem
			});
			this.المحطاتToolStripMenuItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f);
			this.المحطاتToolStripMenuItem.Image = Station_System.Properties.Resources.station_icon;
			this.المحطاتToolStripMenuItem.Name = "المحطاتToolStripMenuItem";
			this.المحطاتToolStripMenuItem.Size = new System.Drawing.Size(113, 30);
			this.المحطاتToolStripMenuItem.Text = "نظام المحطات";
			this.شاشةالمبيعات3ToolStripMenuItem.Name = "شاشةالمبيعات3ToolStripMenuItem";
			this.شاشةالمبيعات3ToolStripMenuItem.Size = new System.Drawing.Size(252, 22);
			this.شاشةالمبيعات3ToolStripMenuItem.Text = "فاتورة المبيعات اليومية";
			this.شاشةالمبيعات3ToolStripMenuItem.Click += new System.EventHandler(شاشةالمبيعات3ToolStripMenuItem_Click);
			this.فاتورةمرتجعمبيعاتToolStripMenuItem.Name = "فاتورةمرتجعمبيعاتToolStripMenuItem";
			this.فاتورةمرتجعمبيعاتToolStripMenuItem.Size = new System.Drawing.Size(252, 22);
			this.فاتورةمرتجعمبيعاتToolStripMenuItem.Text = "فاتورة مرتجع مبيعات";
			this.فاتورةمرتجعمبيعاتToolStripMenuItem.Click += new System.EventHandler(فاتورةمرتجعمبيعاتToolStripMenuItem_Click);
			this.شاشةتسويةالمخزونToolStripMenuItem.Name = "شاشةتسويةالمخزونToolStripMenuItem";
			this.شاشةتسويةالمخزونToolStripMenuItem.Size = new System.Drawing.Size(252, 22);
			this.شاشةتسويةالمخزونToolStripMenuItem.Text = "شاشة تسوية المخزون";
			this.شاشةتسويةالمخزونToolStripMenuItem.Click += new System.EventHandler(شاشةتسويةالمخزونToolStripMenuItem_Click);
			this.الخدماتToolStripMenuItem.Name = "الخدماتToolStripMenuItem";
			this.الخدماتToolStripMenuItem.Size = new System.Drawing.Size(252, 22);
			this.الخدماتToolStripMenuItem.Text = "الخدمات";
			this.الخدماتToolStripMenuItem.Visible = false;
			this.الخدماتToolStripMenuItem.Click += new System.EventHandler(الخدماتToolStripMenuItem_Click);
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new System.Drawing.Size(249, 6);
			this.فاتورةشراءمشتقاتنفطيةToolStripMenuItem.Name = "فاتورةشراءمشتقاتنفطيةToolStripMenuItem";
			this.فاتورةشراءمشتقاتنفطيةToolStripMenuItem.Size = new System.Drawing.Size(252, 22);
			this.فاتورةشراءمشتقاتنفطيةToolStripMenuItem.Text = "فاتورة المشتريات";
			this.فاتورةشراءمشتقاتنفطيةToolStripMenuItem.Click += new System.EventHandler(فاتورةشراءمشتقاتنفطيةToolStripMenuItem_Click);
			this.فاتورةتوريدمشتقاتنفطيةToolStripMenuItem.Name = "فاتورةتوريدمشتقاتنفطيةToolStripMenuItem";
			this.فاتورةتوريدمشتقاتنفطيةToolStripMenuItem.Visible = false;
			this.فاتورةتوريدمشتقاتنفطيةToolStripMenuItem.Size = new System.Drawing.Size(252, 22);
			this.فاتورةتوريدمشتقاتنفطيةToolStripMenuItem.Text = "فاتورة توريد مشتقات نفطية";
			this.فاتورةتوريدمشتقاتنفطيةToolStripMenuItem.Click += new System.EventHandler(فاتورةتوريدمشتقاتنفطيةToolStripMenuItem_Click);
			this.فاتورةصرفمشتقاتToolStripMenuItem.Name = "فاتورةصرفمشتقاتToolStripMenuItem";
			this.فاتورةصرفمشتقاتToolStripMenuItem.Size = new System.Drawing.Size(252, 22);
			this.فاتورةصرفمشتقاتToolStripMenuItem.Text = "فاتورة صرف مشتقات";
			this.فاتورةصرفمشتقاتToolStripMenuItem.Visible = false;
			this.فاتورةالمشترياتوالتوريدToolStripMenuItem.Name = "فاتورةالمشترياتوالتوريدToolStripMenuItem";
			this.فاتورةالمشترياتوالتوريدToolStripMenuItem.Size = new System.Drawing.Size(252, 22);
			this.فاتورةالمشترياتوالتوريدToolStripMenuItem.Text = "فاتورة المشتريات بدون اجور";
			this.فاتورةالمشترياتوالتوريدToolStripMenuItem.Click += new System.EventHandler(فاتورةالمشترياتوالتوريدToolStripMenuItem_Click);
			this.toolStripSeparator8.Name = "toolStripSeparator8";
			this.toolStripSeparator8.Size = new System.Drawing.Size(249, 6);
			this.اشعاراتتغييراسعاربيعالمشتقاتToolStripMenuItem.Name = "اشعاراتتغييراسعاربيعالمشتقاتToolStripMenuItem";
			this.اشعاراتتغييراسعاربيعالمشتقاتToolStripMenuItem.Size = new System.Drawing.Size(252, 22);
			this.اشعاراتتغييراسعاربيعالمشتقاتToolStripMenuItem.Text = "تغيير سعر البيع للمواد";
			this.اشعاراتتغييراسعاربيعالمشتقاتToolStripMenuItem.Click += new System.EventHandler(اشعاراتتغييراسعاربيعالمشتقاتToolStripMenuItem_Click);
			this.toolStripSeparator17.Name = "toolStripSeparator17";
			this.toolStripSeparator17.Size = new System.Drawing.Size(249, 6);
			this.رصيدافتتاحيمشتقاتنفطيةToolStripMenuItem.Name = "رصيدافتتاحيمشتقاتنفطيةToolStripMenuItem";
			this.رصيدافتتاحيمشتقاتنفطيةToolStripMenuItem.Size = new System.Drawing.Size(252, 22);
			this.رصيدافتتاحيمشتقاتنفطيةToolStripMenuItem.Text = "الارصدة الافتتاحية للمواد";
			this.رصيدافتتاحيمشتقاتنفطيةToolStripMenuItem.Click += new System.EventHandler(رصيدافتتاحيمشتقاتنفطيةToolStripMenuItem_Click);
			this.toolStripSeparator18.Name = "toolStripSeparator18";
			this.toolStripSeparator18.Size = new System.Drawing.Size(249, 6);
			this.العملياتاليوميةToolStripMenuItem.Name = "العملياتاليوميةToolStripMenuItem";
			this.العملياتاليوميةToolStripMenuItem.Size = new System.Drawing.Size(252, 22);
			this.العملياتاليوميةToolStripMenuItem.Text = "فاتورة بيع لمضخة واحدة";
			this.العملياتاليوميةToolStripMenuItem.Click += new System.EventHandler(العملياتاليوميةToolStripMenuItem_Click);
			this.تهيئةنظامالمحطاتToolStripMenuItem.Name = "تهيئةنظامالمحطاتToolStripMenuItem";
			this.تهيئةنظامالمحطاتToolStripMenuItem.Size = new System.Drawing.Size(252, 22);
			this.تهيئةنظامالمحطاتToolStripMenuItem.Text = "تهيئة المواد والمضخات والعمال";
			this.تهيئةنظامالمحطاتToolStripMenuItem.Click += new System.EventHandler(تهيئةنظامالمحطاتToolStripMenuItem_Click);
			this.tanksSetupToolStripMenuItem.Name = "tanksSetupToolStripMenuItem";
			this.tanksSetupToolStripMenuItem.Size = new System.Drawing.Size(252, 22);
			this.tanksSetupToolStripMenuItem.Text = "تهئية الخزانات";
			this.tanksSetupToolStripMenuItem.Click += new System.EventHandler(TanksSetupToolStripMenuItem_Click);
			this.tankTransferToolStripMenuItem.Name = "tankTransferToolStripMenuItem";
			this.tankTransferToolStripMenuItem.Size = new System.Drawing.Size(252, 22);
			this.tankTransferToolStripMenuItem.Text = "تفريغ من خزان لآخر";
			this.tankTransferToolStripMenuItem.Click += new System.EventHandler(TankTransferToolStripMenuItem_Click);
			this.tankConsumptionStartToolStripMenuItem.Name = "tankConsumptionStartToolStripMenuItem";
			this.tankConsumptionStartToolStripMenuItem.Size = new System.Drawing.Size(252, 22);
			this.tankConsumptionStartToolStripMenuItem.Text = "بدء الاستهلاك من خزان";
			this.tankConsumptionStartToolStripMenuItem.Click += new System.EventHandler(TankConsumptionStartToolStripMenuItem_Click);
			this.tankQuantityReportToolStripMenuItem.Name = "tankQuantityReportToolStripMenuItem";
			this.tankQuantityReportToolStripMenuItem.Size = new System.Drawing.Size(252, 22);
			this.tankQuantityReportToolStripMenuItem.Text = "تقرير كميات الخزانات";
			this.tankQuantityReportToolStripMenuItem.Click += new System.EventHandler(TankQuantityReportToolStripMenuItem_Click);
			this.الأماناتToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.اضافةكميةاماناتجديدةToolStripMenuItem, this.صرفكميةمنالاماناتToolStripMenuItem, this.تقاريرالاماناتToolStripMenuItem });
			this.الأماناتToolStripMenuItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f);
			this.الأماناتToolStripMenuItem.Image = Station_System.Properties.Resources.basket_put;
			this.الأماناتToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
			this.الأماناتToolStripMenuItem.Name = "الأماناتToolStripMenuItem";
			this.الأماناتToolStripMenuItem.Size = new System.Drawing.Size(77, 30);
			this.الأماناتToolStripMenuItem.Text = "الأمانات";
			this.اضافةكميةاماناتجديدةToolStripMenuItem.Name = "اضافةكميةاماناتجديدةToolStripMenuItem";
			this.اضافةكميةاماناتجديدةToolStripMenuItem.Size = new System.Drawing.Size(201, 22);
			this.اضافةكميةاماناتجديدةToolStripMenuItem.Text = "اضافة كمية امانات جديدة";
			this.اضافةكميةاماناتجديدةToolStripMenuItem.Click += new System.EventHandler(اضافةكميةاماناتجديدةToolStripMenuItem_Click);
			this.صرفكميةمنالاماناتToolStripMenuItem.Name = "صرفكميةمنالاماناتToolStripMenuItem";
			this.صرفكميةمنالاماناتToolStripMenuItem.Size = new System.Drawing.Size(201, 22);
			this.صرفكميةمنالاماناتToolStripMenuItem.Text = "صرف كمية من الامانات";
			this.صرفكميةمنالاماناتToolStripMenuItem.Click += new System.EventHandler(صرفكميةمنالاماناتToolStripMenuItem_Click);
			this.تقاريرالاماناتToolStripMenuItem.Name = "تقاريرالاماناتToolStripMenuItem";
			this.تقاريرالاماناتToolStripMenuItem.Size = new System.Drawing.Size(201, 22);
			this.تقاريرالاماناتToolStripMenuItem.Text = "تقارير الامانات";
			this.تقاريرالاماناتToolStripMenuItem.Click += new System.EventHandler(تقاريرالاماناتToolStripMenuItem_Click);
			this.تقاريرالمحطةToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[6] { this.تقريرحركةالمبيعاتToolStripMenuItem, this.تقريرحركةالمشترياتToolStripMenuItem, this.تقريرعامالحركةاليوميةToolStripMenuItem, this.تقريرالمخزونToolStripMenuItem, this.تقريراجوروتكاليفشراءالمشتقاتToolStripMenuItem, this.tankQuantityReportToolStripMenuItem });
			this.تقاريرالمحطةToolStripMenuItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f);
			this.تقاريرالمحطةToolStripMenuItem.Image = Station_System.Properties.Resources.printer1;
			this.تقاريرالمحطةToolStripMenuItem.Name = "تقاريرالمحطةToolStripMenuItem";
			this.تقاريرالمحطةToolStripMenuItem.Size = new System.Drawing.Size(112, 30);
			this.تقاريرالمحطةToolStripMenuItem.Text = "تقارير المحطات";
			this.تقريرحركةالمبيعاتToolStripMenuItem.Name = "تقريرحركةالمبيعاتToolStripMenuItem";
			this.تقريرحركةالمبيعاتToolStripMenuItem.Size = new System.Drawing.Size(253, 22);
			this.تقريرحركةالمبيعاتToolStripMenuItem.Text = "تقرير حركة المبيعات";
			this.تقريرحركةالمبيعاتToolStripMenuItem.Click += new System.EventHandler(تقريرحركةالمبيعاتToolStripMenuItem_Click);
			this.تقريرحركةالمشترياتToolStripMenuItem.Name = "تقريرحركةالمشترياتToolStripMenuItem";
			this.تقريرحركةالمشترياتToolStripMenuItem.Size = new System.Drawing.Size(253, 22);
			this.تقريرحركةالمشترياتToolStripMenuItem.Text = "تقرير حركة المشتريات";
			this.تقريرحركةالمشترياتToolStripMenuItem.Click += new System.EventHandler(تقريرحركةالمشترياتToolStripMenuItem_Click);
			this.تقريرعامالحركةاليوميةToolStripMenuItem.Name = "تقريرعامالحركةاليوميةToolStripMenuItem";
			this.تقريرعامالحركةاليوميةToolStripMenuItem.Size = new System.Drawing.Size(253, 22);
			this.تقريرعامالحركةاليوميةToolStripMenuItem.Text = "تقرير عام الحركة اليومية";
			this.تقريرعامالحركةاليوميةToolStripMenuItem.Click += new System.EventHandler(تقريرعامالحركةاليوميةToolStripMenuItem_Click);
			this.تقريرالمخزونToolStripMenuItem.Name = "تقريرالمخزونToolStripMenuItem";
			this.تقريرالمخزونToolStripMenuItem.Size = new System.Drawing.Size(253, 22);
			this.تقريرالمخزونToolStripMenuItem.Text = "تقرير المخزون";
			this.تقريرالمخزونToolStripMenuItem.Click += new System.EventHandler(تقريرالمخزونToolStripMenuItem_Click);
			this.تقريراجوروتكاليفشراءالمشتقاتToolStripMenuItem.Name = "تقريراجوروتكاليفشراءالمشتقاتToolStripMenuItem";
			this.تقريراجوروتكاليفشراءالمشتقاتToolStripMenuItem.Size = new System.Drawing.Size(253, 22);
			this.تقريراجوروتكاليفشراءالمشتقاتToolStripMenuItem.Text = "تقرير اجور وتكاليف شراء المشتقات";
			this.تقريراجوروتكاليفشراءالمشتقاتToolStripMenuItem.Click += new System.EventHandler(تقريراجوروتكاليفشراءالمشتقاتToolStripMenuItem_Click);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			base.ClientSize = new System.Drawing.Size(1710, 510);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Controls.Add(this.lbl_user_name);
			base.Controls.Add(this.petroxHeader);
			base.Icon = Station_System.PetroXBrand.Icon;
			base.IsMdiContainer = true;
			base.MainMenuStrip = this.menuStrip2;
			this.petroxHeader.Name = "petroxHeader";
			this.petroxHeader.Dock = System.Windows.Forms.DockStyle.Top;
			this.petroxHeader.Menu = this.menuStrip2;
			base.Name = "frm_container";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = false;
			this.Text = "PetroX — النظام المحاسبي لمحطات الوقود";
			base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			base.AutoSizeChanged += new System.EventHandler(frm_container_AutoSizeChanged);
			base.Activated += new System.EventHandler(frm_container_Activated);
			base.Deactivate += new System.EventHandler(frm_container_Deactivate);
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_container_FormClosing);
			base.Load += new System.EventHandler(frm_container_Load);
			base.MdiChildActivate += new System.EventHandler(frm_container_MdiChildActivate);
			base.Shown += new System.EventHandler(frm_container_Shown);
			base.SizeChanged += new System.EventHandler(frm_container_SizeChanged);
			base.ControlAdded += new System.Windows.Forms.ControlEventHandler(frm_container_ControlAdded);
			base.ControlRemoved += new System.Windows.Forms.ControlEventHandler(frm_container_ControlRemoved);
			base.Paint += new System.Windows.Forms.PaintEventHandler(frm_container_Paint);
			this.lbl_user_name.ResumeLayout(false);
			this.lbl_user_name.PerformLayout();
			this.tableLayoutPanel1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.customTabControl1).EndInit();
			this.menuStrip2.ResumeLayout(false);
			this.menuStrip2.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		private void InitializePetroXSearch()
		{
			searchableScreenNames = CreateSearchableScreenNames();
			if (screenSearchPopup != null)
			{
				return;
			}
			screenSearchResults = new ListBox
			{
				BorderStyle = BorderStyle.None,
				DrawMode = DrawMode.OwnerDrawFixed,
				ItemHeight = 48,
				IntegralHeight = false,
				Size = new Size(386, 288),
				RightToLeft = RightToLeft.Yes,
				Font = PetroXTypography.Create(11f)
			};
			screenSearchPopup = new SearchDropDown(petroxHeader.SearchControl)
			{
				AutoSize = false,
				Padding = new System.Windows.Forms.Padding(1),
				Size = new Size(390, 292)
			};
			screenSearchPopup.Items.Add(new ToolStripControlHost(screenSearchResults)
			{
				AutoSize = false,
				Size = screenSearchResults.Size,
				Margin = System.Windows.Forms.Padding.Empty,
				Padding = System.Windows.Forms.Padding.Empty
			});
			components.Add(screenSearchPopup);
			screenSearchResults.DrawItem += DrawSearchResult;
			screenSearchResults.MouseClick += delegate(object sender, MouseEventArgs e)
			{
				int num = screenSearchResults.IndexFromPoint(e.Location);
				if (num >= 0)
				{
					screenSearchResults.SelectedIndex = num;
					OpenSelectedSearchResult();
				}
			};
			screenSearchResults.KeyDown += delegate(object sender, KeyEventArgs e)
			{
				if (e.KeyCode == Keys.Return)
				{
					OpenSelectedSearchResult();
					e.Handled = true;
				}
				else if (e.KeyCode == Keys.Escape)
				{
					screenSearchPopup.Close(ToolStripDropDownCloseReason.CloseCalled);
					petroxHeader.FocusSearch();
					e.Handled = true;
				}
			};
			screenSearchResults.LostFocus += delegate
			{
				HideSearchWhenFocusLeaves();
			};
			petroxHeader.SearchLostFocus += delegate
			{
				HideSearchWhenFocusLeaves();
			};
			petroxHeader.SearchChanged += delegate
			{
				List<PetroXScreenCommand> list = PetroXScreenSearch.Find(menuStrip2, searchableScreenNames, petroxHeader.Query);
				screenSearchResults.Items.Clear();
				foreach (PetroXScreenCommand item in list)
				{
					screenSearchResults.Items.Add(item);
				}
				if (string.IsNullOrWhiteSpace(petroxHeader.Query))
				{
					screenSearchPopup.Close(ToolStripDropDownCloseReason.CloseCalled);
				}
				else
				{
					if (list.Count == 0)
					{
						screenSearchResults.Items.Add("لا توجد شاشات متاحة تطابق البحث");
					}
					screenSearchResults.SelectedIndex = ((list.Count == 0) ? (-1) : 0);
					screenSearchResults.Height = Math.Min(6, screenSearchResults.Items.Count) * 48;
					screenSearchPopup.Items[0].Size = screenSearchResults.Size;
					screenSearchPopup.Height = screenSearchResults.Height + 4;
					if (base.Visible)
					{
						Point screenLocation = petroxHeader.SearchControl.PointToScreen(new Point(petroxHeader.SearchControl.Width, petroxHeader.SearchControl.Height + 4));
						Rectangle workingArea = Screen.FromControl(this).WorkingArea;
						screenLocation.X = Math.Max(workingArea.Left, Math.Min(screenLocation.X - screenSearchPopup.Width, workingArea.Right - screenSearchPopup.Width));
						screenSearchPopup.Show(screenLocation);
						petroxHeader.FocusSearch();
					}
				}
			};
			petroxHeader.SearchKeyDown += delegate(object sender, KeyEventArgs e)
			{
				if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up)
				{
					int count = screenSearchResults.Items.Count;
					if (count > 0)
					{
						screenSearchResults.SelectedIndex = (screenSearchResults.SelectedIndex + ((e.KeyCode == Keys.Down) ? 1 : (count - 1)) + count) % count;
					}
					e.SuppressKeyPress = true;
				}
				else if (e.KeyCode == Keys.Return)
				{
					OpenSelectedSearchResult();
					e.SuppressKeyPress = true;
				}
				else if (e.KeyCode == Keys.Escape)
				{
					screenSearchPopup.Close(ToolStripDropDownCloseReason.CloseCalled);
					petroxHeader.ClearSearch();
					e.SuppressKeyPress = true;
				}
			};
			base.Deactivate += delegate
			{
				screenSearchPopup.Close(ToolStripDropDownCloseReason.CloseCalled);
			};
		}

		private void HideSearchWhenFocusLeaves()
		{
			if (!base.IsHandleCreated || base.IsDisposed)
			{
				return;
			}
			BeginInvoke((MethodInvoker)delegate
			{
				if (!base.IsDisposed && !petroxHeader.SearchContainsFocus && !screenSearchResults.ContainsFocus)
				{
					screenSearchPopup.Close(ToolStripDropDownCloseReason.CloseCalled);
				}
			});
		}

		private void OpenSelectedSearchResult()
		{
			PetroXScreenCommand petroXScreenCommand = screenSearchResults.SelectedItem as PetroXScreenCommand;
			screenSearchPopup.Close(ToolStripDropDownCloseReason.CloseCalled);
			if (petroXScreenCommand != null)
			{
				petroxHeader.ClearSearch();
				petroXScreenCommand.Open();
			}
		}

		private void DrawSearchResult(object sender, DrawItemEventArgs e)
		{
			if (e.Index < 0)
			{
				return;
			}
			e.DrawBackground();
			PetroXScreenCommand petroXScreenCommand = screenSearchResults.Items[e.Index] as PetroXScreenCommand;
			bool flag = (e.State & DrawItemState.Selected) != 0;
			Color color = (flag ? SystemColors.HighlightText : PetroXBrand.Navy);
			Rectangle bounds = e.Bounds;
			bounds.Inflate(-10, 0);
			if (petroXScreenCommand == null)
			{
				TextRenderer.DrawText(e.Graphics, screenSearchResults.Items[e.Index].ToString(), e.Font, bounds, color, TextFormatFlags.Right | TextFormatFlags.RightToLeft | TextFormatFlags.VerticalCenter);
				return;
			}
			var icon = SubmenuIcons.GetImage(petroXScreenCommand.Item, 24, e.BackColor.GetBrightness() < .5f);
			if (icon != null)
			{
				e.Graphics.DrawImage(icon, new Rectangle(bounds.Right - 28, bounds.Top + 11, 24, 24));
			}
			bounds.Width -= 36;
			TextRenderer.DrawText(e.Graphics, petroXScreenCommand.Caption, e.Font, new Rectangle(bounds.X, bounds.Y + 4, bounds.Width, 23), color, TextFormatFlags.EndEllipsis | TextFormatFlags.Right | TextFormatFlags.RightToLeft);
			using (Font font = PetroXTypography.Create(9f))
			{
				TextRenderer.DrawText(e.Graphics, petroXScreenCommand.Path, font, new Rectangle(bounds.X, bounds.Y + 28, bounds.Width, 18), flag ? color : Color.FromArgb(99, 124, 149), TextFormatFlags.EndEllipsis | TextFormatFlags.Right | TextFormatFlags.RightToLeft);
			}
		}

		protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
		{
			switch (keyData)
			{
			case Keys.K | Keys.Control:
				petroxHeader.FocusSearch();
				return true;
			case Keys.Escape:
				if (screenSearchPopup != null && screenSearchPopup.Visible)
				{
					screenSearchPopup.Close(ToolStripDropDownCloseReason.CloseCalled);
					return true;
				}
				break;
			}
			return base.ProcessCmdKey(ref msg, keyData);
		}

		private static HashSet<string> CreateSearchableScreenNames()
		{
			return new HashSet<string>
			{
				"multiReceiptToolStripMenuItem",
				"دليلالحساباتToolStripMenuItem", "toolStripMenuItem15", "toolStripMenuItem16", "toolStripMenuItem17", "toolStripMenuItem5", "مجموعاتالحساباتToolStripMenuItem", "دليلالصناديقToolStripMenuItem", "جردالصناديقToolStripMenuItem", "شراءالعملاتToolStripMenuItem", "بيعالعملاتToolStripMenuItem",
				"تقاريرالبيعوالشراءToolStripMenuItem", "دليلالعملاتToolStripMenuItem", "سندقبضعملاءToolStripMenuItem", "سندصرفعملاءToolStripMenuItem", "القيودالبسيطةToolStripMenuItem", "القيودالمزدوجةToolStripMenuItem", "رصيدافتتاحيToolStripMenuItem", "كشفحسابToolStripMenuItem", "نقديةالصندوقToolStripMenuItem", "تقريردفترالاستاذالعامToolStripMenuItem",
				"تقريرالأرصدةالشهريةللحساباتToolStripMenuItem", "toolStripMenuItem2", "تقريركشفحسابتجميعحسبالفروعToolStripMenuItem", "تقريرفوارقصرفالعملاتToolStripMenuItem", "ميزانالمراجعةToolStripMenuItem", "قيودالاقفالToolStripMenuItem", "قائمةالمركزالماليToolStripMenuItem", "فوارقصرفالعملاتToolStripMenuItem", "قيودالإقفالToolStripMenuItem", "ادارةالفروعToolStripMenuItem",
				"دليلمجموعاتالمستخدمينToolStripMenuItem", "دليلالمستخدمينToolStripMenuItem", "الصلاحياتToolStripMenuItem", "تغييركلمةالمرورToolStripMenuItem", "toolStripMenuItem20", "معلوماتشخصيةToolStripMenuItem", "قفلالعملياتToolStripMenuItem", "sssToolStripMenuItem", "dssdToolStripMenuItem", "الاعداداتالعامةللنظامToolStripMenuItem",
				"dashboardItemsToolStripMenuItem", "dashboardPermissionsToolStripMenuItem", "displaySettingsToolStripMenuItem", "basicSystemSettingsToolStripMenuItem", "accountNotificationsToolStripMenuItem", "الاعداداتToolStripMenuItem", "اعداداتالفروعToolStripMenuItem", "عرضالمكوناتToolStripMenuItem", "sQLQUERYToolStripMenuItem", "toolStripMenuItem7", "fffToolStripMenuItem", "tS_open", "ts_Db", "شاشةالمبيعات3ToolStripMenuItem", "فاتورةمرتجعمبيعاتToolStripMenuItem",
				"شاشةتسويةالمخزونToolStripMenuItem", "فاتورةشراءمشتقاتنفطيةToolStripMenuItem", "فاتورةتوريدمشتقاتنفطيةToolStripMenuItem", "فاتورةالمشترياتوالتوريدToolStripMenuItem", "اشعاراتتغييراسعاربيعالمشتقاتToolStripMenuItem", "رصيدافتتاحيمشتقاتنفطيةToolStripMenuItem", "العملياتاليوميةToolStripMenuItem", "تهيئةنظامالمحطاتToolStripMenuItem", "tanksSetupToolStripMenuItem", "tankTransferToolStripMenuItem",
				"tankConsumptionStartToolStripMenuItem", "tankQuantityReportToolStripMenuItem", "اضافةكميةاماناتجديدةToolStripMenuItem", "صرفكميةمنالاماناتToolStripMenuItem", "تقاريرالاماناتToolStripMenuItem", "تقريرحركةالمبيعاتToolStripMenuItem", "تقريرحركةالمشترياتToolStripMenuItem", "تقريرعامالحركةاليوميةToolStripMenuItem", "تقريرالمخزونToolStripMenuItem", "تقريراجوروتكاليفشراءالمشتقاتToolStripMenuItem"
			};
		}
	}
}
