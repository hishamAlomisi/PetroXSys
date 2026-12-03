using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Station_System.BL;
using Station_System.Properties;
using dataAcess;

namespace Station_System.PL
{
	public class frm_Sql : dataAcess.BaseForm
	{
		private string result;

		private string lastQ;

		private IContainer components;

		private TableLayoutPanel tableLayoutPanel1;

		private RichTextBox rich_Sql;

		private Button btn_add;

		private Button button5;

		public frm_Sql()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
		}

		private void button5_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void btn_add_Click(object sender, EventArgs e)
		{
			try
			{
				if (rich_Sql.Text.Trim() != "" && (!(rich_Sql.Text.Trim() == lastQ) || cls_Messages.Quistion_M("لقد قمت بتنفيذ هذا الكود مسبقا\u064b\nهل ترغب في التنفيذ مرة اخرى؟", "تنبيه!!") != DialogResult.No) && (!rich_Sql.Text.Trim().ToLower().Contains("delete") || MessageBox.Show("سيتم حذف بعض البيانات وفقا\u064b للأمر الذي قمت بإدخاله\nهل ترغب بالمتابعة؟؟", "تنبيه بالحذف!!", MessageBoxButtons.YesNo, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading) != DialogResult.No) && (!rich_Sql.Text.Trim().ToLower().Contains("update") || MessageBox.Show("سيتم تعديل بعض البيانات وفقا\u064b للأمر الذي قمت بإدخاله\nهل ترغب بالمتابعة؟؟", "تنبيه بتعديل البيانات!!", MessageBoxButtons.YesNo, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading) != DialogResult.No))
				{
					lastQ = rich_Sql.Text.Trim();
					result = Program.dal.ExecuteCommandCustom(rich_Sql.Text.Trim());
					if (result.Length <= 2)
					{
						cls_Messages.Info_M("تمت العملية بنجاح", "تنفيذ");
					}
					else
					{
						cls_Messages.Error_M(result);
					}
				}
			}
			catch (Exception ex)
			{
				cls_Messages.Error_M(ex.Message + "\n" + result);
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
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.rich_Sql = new System.Windows.Forms.RichTextBox();
			this.button5 = new System.Windows.Forms.Button();
			this.btn_add = new System.Windows.Forms.Button();
			this.tableLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
			this.tableLayoutPanel1.ColumnCount = 3;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.Controls.Add(this.rich_Sql, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.btn_add, 2, 1);
			this.tableLayoutPanel1.Controls.Add(this.button5, 1, 1);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 2;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.Size = new System.Drawing.Size(500, 370);
			this.tableLayoutPanel1.TabIndex = 0;
			this.tableLayoutPanel1.SetColumnSpan(this.rich_Sql, 3);
			this.rich_Sql.Dock = System.Windows.Forms.DockStyle.Fill;
			this.rich_Sql.Location = new System.Drawing.Point(3, 3);
			this.rich_Sql.Name = "rich_Sql";
			this.rich_Sql.Size = new System.Drawing.Size(494, 324);
			this.rich_Sql.TabIndex = 2;
			this.rich_Sql.Text = "";
			this.button5.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.button5.Font = new System.Drawing.Font("Tahoma", 8f);
			this.button5.Image = Station_System.Properties.Resources.Exit;
			this.button5.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.button5.Location = new System.Drawing.Point(287, 331);
			this.button5.Margin = new System.Windows.Forms.Padding(0, 1, 1, 0);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(100, 39);
			this.button5.TabIndex = 21;
			this.button5.Text = "خـــروج";
			this.button5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button5.UseVisualStyleBackColor = true;
			this.button5.Click += new System.EventHandler(button5_Click);
			this.btn_add.Font = new System.Drawing.Font("Tahoma", 8f);
			this.btn_add.Image = Station_System.Properties.Resources.OK1;
			this.btn_add.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_add.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btn_add.Location = new System.Drawing.Point(388, 331);
			this.btn_add.Margin = new System.Windows.Forms.Padding(0, 1, 1, 0);
			this.btn_add.Name = "btn_add";
			this.btn_add.Size = new System.Drawing.Size(111, 39);
			this.btn_add.TabIndex = 20;
			this.btn_add.Text = "تنفيــــذ";
			this.btn_add.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btn_add.UseVisualStyleBackColor = true;
			this.btn_add.Click += new System.EventHandler(btn_add_Click);
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new System.Drawing.Size(500, 370);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Name = "frm_Sql";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "SqlQuery";
			this.tableLayoutPanel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
