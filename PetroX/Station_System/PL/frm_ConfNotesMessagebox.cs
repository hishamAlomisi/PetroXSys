using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using Station_System.Properties;
using dataAcess;

namespace Station_System.PL
{
	public class frm_ConfNotesMessagebox : dataAcess.BaseForm
	{
		private IContainer components;

		private Button button1;

		private Button button2;

		private TextBox txt_notes;

		private Label label1;

		private GroupBox groupBox4;

		private GroupBox groupBox3;

		private PanelEx panelEx2;

		public frm_ConfNotesMessagebox()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
		}

		private void button1_Click(object sender, EventArgs e)
		{
			Program.Confi_notes = txt_notes.Text;
			Program.NotesDone = 1;
			Close();
		}

		private void button2_Click(object sender, EventArgs e)
		{
			Program.Confi_notes = "";
			Program.NotesDone = 1;
			Close();
		}

		private void frm_ConfNotesMessagebox_FormClosing(object sender, FormClosingEventArgs e)
		{
			Program.Confi_notes = "";
			Program.NotesDone = 1;
		}

		private void frm_ConfNotesMessagebox_Load(object sender, EventArgs e)
		{
			dataAcess.Presentation.NativeInputState.Focus(txt_notes);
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
			this.button1 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.txt_notes = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.groupBox4 = new System.Windows.Forms.GroupBox();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
			this.groupBox4.SuspendLayout();
			this.groupBox3.SuspendLayout();
			base.SuspendLayout();
			this.button1.Location = new System.Drawing.Point(134, 86);
			this.button1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(108, 43);
			this.button1.TabIndex = 1;
			this.button1.Text = "مطابقة";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			this.button2.Location = new System.Drawing.Point(18, 85);
			this.button2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(108, 43);
			this.button2.TabIndex = 3;
			this.button2.Text = "خروج";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(button2_Click);
			this.txt_notes.Location = new System.Drawing.Point(18, 51);
			this.txt_notes.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.txt_notes.Name = "txt_notes";
			this.txt_notes.Size = new System.Drawing.Size(516, 27);
			this.txt_notes.TabIndex = 0;
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.label1.Location = new System.Drawing.Point(213, 28);
			this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(325, 19);
			this.label1.TabIndex = 2;
			this.label1.Text = "قم بكتابة ملاحظة المطابقة في مربع النص";
			this.groupBox4.Controls.Add(this.groupBox3);
			this.groupBox4.Controls.Add(this.panelEx2);
			this.groupBox4.Dock = System.Windows.Forms.DockStyle.Fill;
			this.groupBox4.Location = new System.Drawing.Point(0, 0);
			this.groupBox4.Name = "groupBox4";
			this.groupBox4.Padding = new System.Windows.Forms.Padding(3, 0, 3, 3);
			this.groupBox4.Size = new System.Drawing.Size(576, 230);
			this.groupBox4.TabIndex = 274;
			this.groupBox4.TabStop = false;
			this.groupBox3.Controls.Add(this.txt_notes);
			this.groupBox3.Controls.Add(this.button2);
			this.groupBox3.Controls.Add(this.button1);
			this.groupBox3.Controls.Add(this.label1);
			this.groupBox3.Font = new System.Drawing.Font("Tahoma", 8f);
			this.groupBox3.Location = new System.Drawing.Point(12, 74);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Size = new System.Drawing.Size(551, 137);
			this.groupBox3.TabIndex = 0;
			this.groupBox3.TabStop = false;
			this.panelEx2.CanvasColor = System.Drawing.SystemColors.Control;
			this.panelEx2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2000;
			this.panelEx2.DisabledBackColor = System.Drawing.Color.Empty;
			this.panelEx2.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEx2.Font = new System.Drawing.Font("Tahoma", 8f, System.Drawing.FontStyle.Bold);
			this.panelEx2.Location = new System.Drawing.Point(3, 20);
			this.panelEx2.Margin = new System.Windows.Forms.Padding(0);
			this.panelEx2.Name = "panelEx2";
			this.panelEx2.Size = new System.Drawing.Size(570, 51);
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
			this.panelEx2.Text = "ملاحظة المطابقة";
			base.AcceptButton = this.button1;
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = Station_System.Properties.Settings.Default.backColor;
			base.ClientSize = new System.Drawing.Size(576, 230);
			base.Controls.Add(this.groupBox4);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			base.Name = "frm_ConfNotesMessagebox";
			this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.RightToLeftLayout = true;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "ملاحظة المطابقة";
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frm_ConfNotesMessagebox_FormClosing);
			base.Load += new System.EventHandler(frm_ConfNotesMessagebox_Load);
			this.groupBox4.ResumeLayout(false);
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			base.ResumeLayout(false);
		}
	}
}
