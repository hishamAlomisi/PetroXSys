using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using Station_System.Properties;
using dataAcess;

namespace Station_System.PL
{
	public class messageBoxForm : dataAcess.BaseForm
	{
		private double number;

		private IContainer components;

		private GroupBox groupBox1;

		private TableLayoutPanel tableLayoutPanel1;

		private Button button1;

		private PanelEx lblsum;

		public messageBoxForm(double sum)
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
			number = sum;
		}

		private string FormatNumber<T>(T number, int maxDecimals = 4)
		{
			return dataAcess.DisplayNumbers.Format(Convert.ToDecimal(number));
		}

		private void messageBoxForm_Load(object sender, EventArgs e)
		{
		}

		private void messageBoxForm_Shown(object sender, EventArgs e)
		{
			lblsum.Text = FormatNumber(number);
		}

		private void button1_Click(object sender, EventArgs e)
		{
			Close();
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Station_System.PL.messageBoxForm));
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.button1 = new System.Windows.Forms.Button();
			this.lblsum = new DevComponents.DotNetBar.PanelEx();
			this.groupBox1.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
			this.groupBox1.BackColor = System.Drawing.Color.White;
			this.groupBox1.Controls.Add(this.button1);
			this.groupBox1.Controls.Add(this.tableLayoutPanel1);
			resources.ApplyResources(this.groupBox1, "groupBox1");
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.TabStop = false;
			this.groupBox1.Enter += new System.EventHandler(groupBox1_Enter);
			resources.ApplyResources(this.tableLayoutPanel1, "tableLayoutPanel1");
			this.tableLayoutPanel1.Controls.Add(this.lblsum, 0, 0);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			resources.ApplyResources(this.button1, "button1");
			this.button1.BackColor = System.Drawing.Color.PowderBlue;
			this.button1.Name = "button1";
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new System.EventHandler(button1_Click);
			this.lblsum.CanvasColor = System.Drawing.SystemColors.Control;
			this.lblsum.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.lblsum.DisabledBackColor = System.Drawing.Color.Empty;
			resources.ApplyResources(this.lblsum, "lblsum");
			this.lblsum.Name = "lblsum";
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
			base.AcceptButton = this.button1;
			resources.ApplyResources(this, "$this");
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.Controls.Add(this.groupBox1);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "messageBoxForm";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.TransparencyKey = System.Drawing.Color.FromArgb(128, 128, 255);
			base.Load += new System.EventHandler(messageBoxForm_Load);
			base.Shown += new System.EventHandler(messageBoxForm_Shown);
			this.groupBox1.ResumeLayout(false);
			this.tableLayoutPanel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
