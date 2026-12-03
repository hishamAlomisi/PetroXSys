using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using dataAcess;

namespace Station_System.PL.xDialog
{
	public class Form1 : dataAcess.BaseForm
	{
		private string s;

		private IContainer components;

		private DataGridView dataGridView1;

		private Button button1;

		private Button button2;

		public Form1()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
		}

		private void button1_Click(object sender, EventArgs e)
		{
			try
			{
				DataTable dataTable = new DataTable();
				dataTable = Requests.getData("select id,objectname,valuearabic ,'' as image from tblpermissions");
				dataGridView1.DataSource = dataTable;
			}
			catch
			{
			}
		}

		private void button2_Click(object sender, EventArgs e)
		{
			for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
			{
				s = Program.dal.ExecuteCommandCustom("update tblpermissions set images='" + dataGridView1.Rows[i].Cells[3].Value.ToString() + "' where id=" + dataGridView1.Rows[i].Cells[0].Value.ToString());
			}
			MessageBox.Show(s);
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
			this.dataGridView1 = new System.Windows.Forms.DataGridView();
			this.button1 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).BeginInit();
			base.SuspendLayout();
			this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Location = new System.Drawing.Point(12, 41);
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.dataGridView1.RowTemplate.Height = 26;
			this.dataGridView1.Size = new System.Drawing.Size(803, 463);
			this.dataGridView1.TabIndex = 0;
			this.button1.Location = new System.Drawing.Point(551, 12);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(75, 23);
			this.button1.TabIndex = 1;
			this.button1.Text = "تحديث";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			this.button2.Location = new System.Drawing.Point(409, 12);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(75, 23);
			this.button2.TabIndex = 1;
			this.button2.Text = "حفظ";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(button2_Click);
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new System.Drawing.Size(827, 516);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.dataGridView1);
			base.Name = "Form1";
			this.Text = "Form1";
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).EndInit();
			base.ResumeLayout(false);
		}
	}
}
