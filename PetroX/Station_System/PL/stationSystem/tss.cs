using System;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using dataAcess;

namespace Station_System.PL.stationSystem
{
	public class tss : dataAcess.BaseForm
	{
		private IContainer components;

		private Button button1;

		private DataGridView dataGridView1;

		private Button button2;

		public tss()
		{
			InitializeComponent();
			layoutSettings.checkTableLay(this);
		}

		private void button1_Click(object sender, EventArgs e)
		{
			dataGridView1.DataSource = cls_events.dtPerm;
		}

		private string getVal(DataGridViewCell cell)
		{
			if (cell.FormattedValue == null)
			{
				return "";
			}
			return cell.FormattedValue.ToString();
		}

		private void button2_Click(object sender, EventArgs e)
		{
			if (dataGridView1.Rows.Count > 1)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine("delete from tblRols;delete from tblPermissions;");
				stringBuilder.AppendLine("DBCC CHECKIDENT ('tblPermissions', RESEED, 0);\r\nDBCC CHECKIDENT ('tblRols', RESEED, 0);");
				for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
				{
					stringBuilder.AppendLine("insert into tblPermissions values('" + getVal(dataGridView1.Rows[i].Cells[0]) + "','" + getVal(dataGridView1.Rows[i].Cells[1]) + "','" + getVal(dataGridView1.Rows[i].Cells[2]) + "','" + getVal(dataGridView1.Rows[i].Cells[3]) + "','" + getVal(dataGridView1.Rows[i].Cells[4]) + "','" + getVal(dataGridView1.Rows[i].Cells[5]) + "');");
				}
				stringBuilder.AppendLine("insert into tblRols (PermissionID,GroupID,RolStatu)\r\nselect pp.id as PermissionID,p.id as GroupID,1 as RolStatu from tbl_PermissionsGroup as p,tblPermissions as pp where pp.id not in((select PermissionID from tblRols));");
				msg.infMsg(Requests.setDataWithTransaction(stringBuilder.ToString()));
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
			this.button1 = new System.Windows.Forms.Button();
			this.dataGridView1 = new System.Windows.Forms.DataGridView();
			this.button2 = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).BeginInit();
			base.SuspendLayout();
			this.button1.Dock = System.Windows.Forms.DockStyle.Top;
			this.button1.Location = new System.Drawing.Point(0, 0);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(1077, 38);
			this.button1.TabIndex = 0;
			this.button1.Text = "عرض";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
			this.dataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
			this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dataGridView1.Location = new System.Drawing.Point(0, 38);
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.Size = new System.Drawing.Size(1077, 537);
			this.dataGridView1.TabIndex = 1;
			this.button2.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.button2.Location = new System.Drawing.Point(0, 537);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(1077, 38);
			this.button2.TabIndex = 2;
			this.button2.Text = "اضافة";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(button2_Click);
			base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new System.Drawing.Size(1077, 575);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.dataGridView1);
			base.Controls.Add(this.button1);
			base.Name = "tss";
			this.Text = "tss";
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).EndInit();
			base.ResumeLayout(false);
		}
	}
}
