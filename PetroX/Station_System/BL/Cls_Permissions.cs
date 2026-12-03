using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using dataAcess;

namespace Station_System.BL
{
	internal class Cls_Permissions
	{
		private DataTable dt;

		public static IEnumerable<Control> GetAll(Control control, Type type)
		{
			IEnumerable<Control> enumerable = control.Controls.Cast<Control>();
			return from c in enumerable.SelectMany((Control ctrl) => GetAll(ctrl, type)).Concat(enumerable)
				where c.GetType() == type
				select c;
		}

		private void RemoveClickEvent(Control control)
		{
			FieldInfo field = control.GetType().GetField("EventClick", BindingFlags.Static | BindingFlags.NonPublic);
			if (field != null)
			{
				object value = field.GetValue(control);
				EventHandlerList eventHandlerList = (EventHandlerList)control.GetType().GetProperty("Events", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(control, null);
				eventHandlerList.RemoveHandler(value, eventHandlerList[value]);
			}
		}

		public void getRols_users(int userGroupID, object FormX)
		{
			try
			{
				dt = new DataTable();
				Control control = (Control)FormX;
				dt = Requests.getData("select thevalues,rolstatu from tblpermissions,tblRols where tblpermissions.id=tblRols.permissionID and tblpermissions.ObjectName='" + control.Tag.ToString() + "' and tblRols.groupId=" + userGroupID + " ");
				if (dt.Rows.Count <= 0)
				{
					return;
				}
				IEnumerable<Control> enumerable = control.Controls.Cast<Control>();
				Type types = typeof(Button);
				IEnumerable<Control> source = from c in enumerable.SelectMany((Control ctrl) => GetAll(ctrl, types)).Concat(enumerable)
					where c.GetType() == types
					select c;
				for (int num = 0; num < dt.Rows.Count; num++)
				{
					IEnumerable<Control> enumerable2 = control.Controls.Cast<Control>();
					Type typesx = typeof(DateTimePicker);
					IEnumerable<Control> source2 = from c in enumerable2.SelectMany((Control ctrl) => GetAll(ctrl, typesx)).Concat(enumerable2)
						where c.GetType() == typesx
						select c;
					if (source2.Count() > 0)
					{
						for (int num2 = 0; num2 < source2.Count(); num2++)
						{
							DateTimePicker dateTimePicker = (DateTimePicker)source2.ElementAt(num2);
							string name = source2.ElementAt(num2).Name;
							if (dt.Rows[num][1].ToString().Equals("1"))
							{
								dateTimePicker.Enabled = true;
							}
							else
							{
								dateTimePicker.Enabled = false;
							}
						}
					}
					IEnumerable<Control> enumerable3 = control.Controls.Cast<Control>();
					Type types_pic = typeof(PictureBox);
					IEnumerable<Control> source3 = from c in enumerable3.SelectMany((Control ctrl) => GetAll(ctrl, types_pic)).Concat(enumerable3)
						where c.GetType() == types_pic
						select c;
					if (source3.Count() > 0)
					{
						for (int num3 = 0; num3 < source3.Count(); num3++)
						{
							if (source3.ElementAt(num3).Name.Equals(dt.Rows[num][0].ToString()) && !dt.Rows[num][1].ToString().Equals("1"))
							{
								Control control2 = source3.ElementAt(num3);
								control2.Tag = control2.Tag?.ToString() + " false ";
							}
						}
					}
					IEnumerable<MenuStrip> source4 = control.Controls.OfType<MenuStrip>();
					if (source4.Count() > 0)
					{
						foreach (object item in source4.ElementAt(0).Items)
						{
							ToolStripMenuItem toolStripMenuItem = (ToolStripMenuItem)item;
							if (toolStripMenuItem.Name.Equals(dt.Rows[num][0].ToString()))
							{
								if (dt.Rows[num][1].ToString().Equals("1"))
								{
									toolStripMenuItem.Enabled = true;
								}
								else
								{
									toolStripMenuItem.Enabled = false;
								}
							}
							for (int num4 = 0; num4 < toolStripMenuItem.DropDownItems.Count; num4++)
							{
								if (toolStripMenuItem.DropDownItems[num4].Text.Equals(""))
								{
									continue;
								}
								ToolStripMenuItem toolStripMenuItem2 = (ToolStripMenuItem)toolStripMenuItem.DropDownItems[num4];
								if (toolStripMenuItem2.Name.Equals(dt.Rows[num][0].ToString()))
								{
									if (dt.Rows[num][1].ToString().Equals("1"))
									{
										toolStripMenuItem2.Enabled = true;
									}
									else
									{
										toolStripMenuItem2.Name += "ه";
									}
								}
							}
						}
					}
					if (source.Count() <= 0)
					{
						continue;
					}
					for (int num5 = 0; num5 < source.Count(); num5++)
					{
						if (source.ElementAt(num5).Name.Equals(dt.Rows[num][0].ToString()) && !dt.Rows[num][1].ToString().Equals("1"))
						{
							Control control3 = source.ElementAt(num5);
							control3.Tag = control3.Tag?.ToString() + "false";
						}
					}
				}
			}
			catch (Exception ex)
			{
				cls_Messages.Error_M(ex.Message);
			}
		}

		public void getAllRols(int userGroupID, Form Form)
		{
			dt = new DataTable();
			dt = Requests.getData("select thevalues,rolstatu from tblpermissions,tblRols where tblpermissions.id=tblRols.permissionID and tblpermissions.objectArabic='" + Form.Text + "' and tblRols.groupId=" + userGroupID + " ");
			if (dt.Rows.Count <= 0)
			{
				return;
			}
			IEnumerable<Control> enumerable = Form.Controls.Cast<Control>();
			Type types = typeof(Button);
			IEnumerable<Control> source = from c in enumerable.SelectMany((Control ctrl) => GetAll(ctrl, types)).Concat(enumerable)
				where c.GetType() == types
				select c;
			for (int num = 0; num < dt.Rows.Count; num++)
			{
				IEnumerable<Control> enumerable2 = Form.Controls.Cast<Control>();
				Type typesx = typeof(DateTimePicker);
				IEnumerable<Control> source2 = from c in enumerable2.SelectMany((Control ctrl) => GetAll(ctrl, typesx)).Concat(enumerable2)
					where c.GetType() == typesx
					select c;
				if (source2.Count() > 0)
				{
					for (int num2 = 0; num2 < source2.Count(); num2++)
					{
						DateTimePicker dateTimePicker = (DateTimePicker)source2.ElementAt(num2);
						if (source2.ElementAt(num2).Name.Equals("dtp_date"))
						{
							if (dt.Rows[num][1].ToString().Equals("1"))
							{
								dateTimePicker.Enabled = true;
							}
							else
							{
								dateTimePicker.Enabled = false;
							}
						}
					}
				}
				IEnumerable<MenuStrip> source3 = Form.Controls.OfType<MenuStrip>();
				if (source3.Count() > 0)
				{
					foreach (object item in source3.ElementAt(0).Items)
					{
						ToolStripMenuItem toolStripMenuItem = (ToolStripMenuItem)item;
						if (toolStripMenuItem.Name.Equals(dt.Rows[num][0].ToString()))
						{
							if (dt.Rows[num][1].ToString().Equals("1"))
							{
								toolStripMenuItem.Enabled = true;
							}
							else
							{
								toolStripMenuItem.Enabled = false;
							}
						}
						for (int num3 = 0; num3 < toolStripMenuItem.DropDownItems.Count; num3++)
						{
							if (toolStripMenuItem.DropDownItems[num3].Text.Equals(""))
							{
								continue;
							}
							ToolStripMenuItem toolStripMenuItem2 = (ToolStripMenuItem)toolStripMenuItem.DropDownItems[num3];
							if (toolStripMenuItem2.Name.Equals(dt.Rows[num][0].ToString()))
							{
								if (dt.Rows[num][1].ToString().Equals("1"))
								{
									toolStripMenuItem2.Enabled = true;
									continue;
								}
								toolStripMenuItem2.Tag = "false";
								toolStripMenuItem2.Name += "ه";
							}
						}
					}
				}
				if (source.Count() <= 0)
				{
					continue;
				}
				for (int num4 = 0; num4 < source.Count(); num4++)
				{
					if (source.ElementAt(num4).Name.Equals(dt.Rows[num][0].ToString()) && !dt.Rows[num][1].ToString().Equals("1"))
					{
						source.ElementAt(num4).Tag = "false";
					}
				}
			}
		}
	}
}
