using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using Station_System.Properties;
using dataAcess;

namespace Station_System.PL
{
	public class frm_addNewsBar : dataAcess.BaseForm
	{
		private DataTable dt = new DataTable();

		private string s;

		private IContainer components;

		private GroupBox groupBox1;

		private TableLayoutPanel tableLayoutPanel1;

		private Button button1;

		private PanelEx lblsum;

		private RichTextBox richTextBox1;

		private Button button2;

		public frm_addNewsBar()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
		}

		private void button1_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void button2_Click(object sender, EventArgs e)
		{
			try
			{
				if (MessageBox.Show("هل ترغب في تعديل محتوى الشريط الأخباري؟ ", "تعديل شريط الأخبار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) != DialogResult.No && ((!(richTextBox1.Text == "") && !(richTextBox1.Text == string.Empty)) || MessageBox.Show("هل ترغب في حفظ قيمة فارغة للشريط الاخباري؟ ", "قيمة فارغة", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) != DialogResult.No))
				{
					if (dt.Rows.Count <= 0)
					{
						string[] array = new string[5] { "insert into tbl_newsBar values('", richTextBox1.Text, "','", null, null };
						array[3] = BusinessDate.SqlText(DateTime.Now);
						array[4] = "')";
						s = Program.dal.ExecuteCommandCustom(string.Concat(array));
					}
					else
					{
						string[] array2 = new string[5] { "update tbl_newsBar set title='", richTextBox1.Text, "',TheDate='", null, null };
						array2[3] = BusinessDate.SqlText(DateTime.Now);
						array2[4] = "'";
						s = Program.dal.ExecuteCommandCustom(string.Concat(array2));
					}
					if (s != "1") { MessageBox.Show(s); return; }
					MessageBox.Show("تم");
					detContent();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void detContent()
		{
			try
			{
				dt.Clear();
				dt = Requests.getData("select * from tbl_newsBar");
				if (dt.Rows.Count > 0)
				{
					richTextBox1.Text = dt.Rows[0][1].ToString();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void frm_addNewsBar_Load(object sender, EventArgs e)
		{
			detContent();
		}

		private void frm_addNewsBar_Shown(object sender, EventArgs e)
		{
		}

		private void groupBox1_Enter(object sender, EventArgs e)
		{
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
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.button2 = new System.Windows.Forms.Button();
			this.richTextBox1 = new System.Windows.Forms.RichTextBox();
			this.button1 = new System.Windows.Forms.Button();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.lblsum = new DevComponents.DotNetBar.PanelEx();
			this.groupBox1.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
			this.groupBox1.BackColor = System.Drawing.Color.White;
			this.groupBox1.Controls.Add(this.richTextBox1);
			this.groupBox1.Controls.Add(this.button1);
			this.groupBox1.Controls.Add(this.tableLayoutPanel1);
			this.groupBox1.Location = new System.Drawing.Point(0, 0);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(200, 100);
			this.groupBox1.TabIndex = 0;
			this.groupBox1.TabStop = false;
			this.groupBox1.Enter += new System.EventHandler(groupBox1_Enter);
			this.button2.Location = new System.Drawing.Point(42, 169);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(128, 47);
			this.button2.TabIndex = 0;
			this.button2.Text = "حفـــظ";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(button2_Click);
			this.richTextBox1.Location = new System.Drawing.Point(0, 0);
			this.richTextBox1.Name = "richTextBox1";
			this.richTextBox1.Size = new System.Drawing.Size(100, 96);
			this.richTextBox1.TabIndex = 1;
			this.richTextBox1.Text = "";
			this.button1.BackColor = System.Drawing.Color.PowderBlue;
			this.button1.Location = new System.Drawing.Point(0, 0);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(75, 23);
			this.button1.TabIndex = 2;
			this.button1.Text = "خروج";
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new System.EventHandler(button1_Click);
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20f));
			this.tableLayoutPanel1.Controls.Add(this.lblsum, 0, 0);
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(200, 100);
			this.tableLayoutPanel1.TabIndex = 3;
			this.lblsum.CanvasColor = System.Drawing.SystemColors.Control;
			this.lblsum.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.lblsum.DisabledBackColor = System.Drawing.Color.Empty;
			this.lblsum.Location = new System.Drawing.Point(3, 3);
			this.lblsum.Name = "lblsum";
			this.lblsum.Size = new System.Drawing.Size(194, 94);
			this.lblsum.Style.Alignment = System.Drawing.StringAlignment.Center;
			this.lblsum.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
			this.lblsum.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
			this.lblsum.Style.BackgroundImage = Station_System.Properties.Resources.inner;
			this.lblsum.Style.BackgroundImageAlpha = 0;
			this.lblsum.Style.BackgroundImagePosition = DevComponents.DotNetBar.eBackgroundImagePosition.Tile;
			this.lblsum.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
			this.lblsum.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
			this.lblsum.Style.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.lblsum.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
			this.lblsum.Style.GradientAngle = 255;
			this.lblsum.Style.UseMnemonic = false;
			this.lblsum.TabIndex = 0;
			base.AcceptButton = this.button2;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new System.Drawing.Size(282, 253);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.groupBox1);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_addNewsBar";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.TransparencyKey = System.Drawing.Color.FromArgb(128, 128, 255);
			base.Load += new System.EventHandler(frm_addNewsBar_Load);
			base.Shown += new System.EventHandler(frm_addNewsBar_Shown);
			this.groupBox1.ResumeLayout(false);
			this.tableLayoutPanel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
