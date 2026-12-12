using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using DevComponents.DotNetBar.Controls;

namespace dataAcess
{
	public interface IHostedFormPermissions
	{
		void ApplyRestrictedControls(ICollection<string> controlNames);
	}

	public interface IHostedFormPermissionOwner : IHostedFormPermissions
	{
	}

	public class applayPermissions
	{
		private static DataTable dtAllPermissions = new DataTable();

		public static void getAllPermissions(string userGroupID)
		{
			dtAllPermissions = Requests.getData("select ObjectName as formName,thevalues as objectName,RolStatu as statu from tblPermissions as p,tblRols as r where r.PermissionID=p.id and r.GroupID=" + userGroupID);
		}

		public static bool IsGranted(string formName, string objectName)
		{
			if (!dtAllPermissions.Columns.Contains("statu")) return false;
			var matches = dtAllPermissions.AsEnumerable().Where(row =>
				string.Equals(Convert.ToString(row["formName"]), formName, StringComparison.Ordinal) &&
				string.Equals(Convert.ToString(row["objectName"]), objectName, StringComparison.Ordinal)).ToArray();
			return matches.Length > 0 && matches.All(row => row["statu"] is bool granted ? granted : Convert.ToString(row["statu"]) == "1");
		}

		public static bool IsMenuRestricted(string formName, string objectName)
		{
			return dtAllPermissions.Columns.Contains("statu") && dtAllPermissions.AsEnumerable().Any(row =>
				string.Equals(Convert.ToString(row["formName"]), formName, StringComparison.Ordinal) &&
				string.Equals(Convert.ToString(row["objectName"]), objectName, StringComparison.Ordinal) &&
				Convert.ToString(row["statu"]) != "1");
		}

		private static void mms_click(object sender, EventArgs e)
		{
			msg.errorMsg("ليس لديك صلاحية للقيام بهذه العملية");
		}

		public static EventHandlerList DetachEvents(Component obj)
		{
			object obj2 = obj.GetType().GetConstructor(new Type[0]).Invoke(new object[0]);
			PropertyInfo property = obj.GetType().GetProperty("Events", BindingFlags.Instance | BindingFlags.NonPublic);
			EventHandlerList eventHandlerList = (EventHandlerList)property.GetValue(obj, null);
			EventHandlerList eventHandlerList2 = (EventHandlerList)property.GetValue(obj2, null);
			eventHandlerList2.AddHandlers(eventHandlerList);
			eventHandlerList.Dispose();
			return eventHandlerList2;
		}

		public static void getFormPermission(Control frm) => ApplyFormPermission(frm, false);

		public static void RefreshHostedPermission(Control frm) => ApplyFormPermission(frm, true);

		private static void ApplyFormPermission(Control frm, bool refreshHosted)
		{
			try
			{
				DataRow[] array = dtAllPermissions.Columns.Contains("formName")
					? dtAllPermissions.Select("formName='" + frm.GetType().Name + "'") : Array.Empty<DataRow>();
				if (array.Length == 0)
				{
					if (refreshHosted && frm is IHostedFormPermissions hostedForm) hostedForm.ApplyRestrictedControls(Array.Empty<string>());
					return;
				}
				DataTable dataTable = array.CopyToDataTable();
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					if (!dictionary.Keys.Contains(dataTable.Rows[i]["objectName"].ToString()) && dataTable.Rows[i]["statu"].ToString() != "1")
					{
						dictionary.Add(dataTable.Rows[i]["objectName"].ToString(), dataTable.Rows[i]["statu"].ToString());
					}
				}
				if (frm is IHostedFormPermissions hosted) hosted.ApplyRestrictedControls(dictionary.Keys);
				if (frm is IHostedFormPermissionOwner) return;
				List<object> list = new List<object>();
				GetAllControl(frm, list);
				foreach (object item in list)
				{
					string value = item.GetType().GetProperty("Name", BindingFlags.Instance | BindingFlags.Public).GetValue(item)
						.ToString();
					if (!dictionary.Keys.Contains(value))
					{
						continue;
					}
					try
					{
						if (item.GetType() == typeof(DateTimePicker) || item.GetType() == typeof(TextBox) || item.GetType() == typeof(TextBoxX))
						{
							PropertyInfo property = item.GetType().GetProperty("Enabled", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
							if (null != property && property.CanWrite)
							{
								property.SetValue(item, false, null);
							}
						}
						else if (item.GetType() == typeof(ToolStripMenuItem))
						{
							ToolStripMenuItem toolStripMenuItem = (ToolStripMenuItem)item;
							if (toolStripMenuItem.DropDownItems.Count <= 0)
							{
								DetachEvents(toolStripMenuItem);
								toolStripMenuItem.Click += mms_click;
								continue;
							}
							foreach (ToolStripMenuItem item2 in toolStripMenuItem.DropDownItems.OfType<ToolStripMenuItem>())
							{
								DetachEvents(item2);
								item2.Click += mms_click;
							}
						}
						else
						{
							Control control = (Control)item;
							DetachEvents(control);
							control.Click += mms_click;
						}
					}
					catch
					{
					}
				}
			}
			catch
			{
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
					list.Add(control);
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
	}
}
