using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using DevComponents.DotNetBar;

namespace special_layout
{
	public class CustomTabControl : SuperTabControl
	{
		private SuperTabItem permanentTab;
		private Bitmap closeGlyph;
		private IntPtr redrawWindow;
		private int redrawDepth;
		private readonly Dictionary<Form, Action> detachedTabs = new Dictionary<Form, Action>();

		private const int WmSetRedraw = 0x000B;
		private const int SwHide = 0;
		private const uint RedrawFrameAndChildren = 0x0485; // INVALIDATE | ERASE | ALLCHILDREN | FRAME

		[DllImport("user32.dll")]
		private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, IntPtr lParam);
		[DllImport("user32.dll")]
		private static extern bool IsWindowVisible(IntPtr window);
		[DllImport("user32.dll")]
		private static extern bool ShowWindow(IntPtr window, int command);
		[DllImport("user32.dll")]
		private static extern bool RedrawWindow(IntPtr window, IntPtr rect, IntPtr region, uint flags);

		private bool SuspendTabRedraw()
		{
			if (!IsHandleCreated) return false;
			if (redrawDepth == 0)
			{
				if (!IsWindowVisible(Handle)) return false;
				redrawWindow = Handle;
				SendMessage(redrawWindow, WmSetRedraw, IntPtr.Zero, IntPtr.Zero);
			}
			redrawDepth++;
			return true;
		}

		private void ResumeTabRedraw()
		{
			if (--redrawDepth != 0 || !IsHandleCreated || Handle != redrawWindow) return;
			SendMessage(redrawWindow, WmSetRedraw, (IntPtr)1, IntPtr.Zero);
			if (Visible) RedrawWindow(redrawWindow, IntPtr.Zero, IntPtr.Zero, RedrawFrameAndChildren);
			else ShowWindow(redrawWindow, SwHide);
		}

		[Browsable(false)]
		public SuperTabItem PermanentTab => permanentTab;

		public CustomTabControl()
		{
			base.ControlBox.CloseBox.Name = "";
			base.ControlBox.CloseBox.Visible = false;
			base.ControlBox.CloseBox.Text = "";
			base.ControlBox.MenuBox.Name = "menu";
			base.ControlBox.Name = "con";
			base.ControlBox.SubItems.AddRange(new BaseItem[2]
			{
				base.ControlBox.MenuBox,
				base.ControlBox.CloseBox
			});
			Dock = DockStyle.Fill;
			Margin = System.Windows.Forms.Padding.Empty;
			Padding = System.Windows.Forms.Padding.Empty;
			base.Name = "tab_controll";
			base.ReorderTabsEnabled = true;
			base.SelectedTabFont = new Font("Tahoma", 8f, FontStyle.Bold);
			base.TabFont = new Font("Tahoma", 8f);
			base.TabIndex = 0;
			base.Visible = false;
			BackColor = Color.Transparent;
			base.TabRemoved += tabRemoved;
			Dock = DockStyle.Fill;
			base.ControlRemoved += superTabControl1_ControlRemoved;
			base.CloseButtonOnTabsVisible = true;
			base.CloseButtonOnTabsAlwaysDisplayed = true;
			TabStyle = eSuperTabStyle.OfficeMobile2014;
			GetTabCloseBounds += (s,e) =>
			{
				if (e.Tab == permanentTab)
				{
					e.Bounds = Rectangle.Empty;
					return;
				}
				if (closeGlyph == null) return;
				var tab = e.Tab.Bounds;
				int inset = Scaled(12);
				int x = RightToLeft == RightToLeft.Yes ? tab.Left + inset : tab.Right - inset - closeGlyph.Width;
				int y = tab.Top + (tab.Height - closeGlyph.Height) / 2 - Scaled(2);
				e.Bounds = new Rectangle(x, y, closeGlyph.Width, closeGlyph.Height);
			};
			GetTabTextBounds += (s,e) =>
			{
				var tab = e.Tab.Bounds;
				int inset = Scaled(12);
				int close = e.Tab.CloseButtonVisible && closeGlyph != null ? closeGlyph.Width + Scaled(1) : 0;
				int left = tab.Left + inset + (RightToLeft == RightToLeft.Yes ? close : 0);
				e.Bounds = new Rectangle(left, tab.Top - Scaled(2), Math.Max(1, tab.Width - 2 * inset - close), tab.Height);
			};
			base.TabItemClose += CloseScreen;
			base.TabMoving += PermanentTabMoving;
		}

		private int Scaled(int pixels) => (int)Math.Round(pixels * DeviceDpi / 96d);

		private void SizeTab(SuperTabItem tab)
		{
			RecalcLayout();
			if (tab.Bounds.Size.IsEmpty) return;
			// The curved shoulders overlap adjacent items. Fit the face into the previous tab footprint.
			tab.FixedTabSize = new Size(Math.Max(1, tab.Bounds.Width - Scaled(6)), TabFont.Height + Scaled(10));
		}

		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			CloseButtonPosition = RightToLeft == RightToLeft.Yes ? eTabCloseButtonPosition.Left : eTabCloseButtonPosition.Right;
			int size = Math.Max(9,(int)Math.Round(TabFont.SizeInPoints * DeviceDpi / 72f));
			var next = new Bitmap(size,size);
			using (var g = Graphics.FromImage(next))
			using (var pen = new Pen(Color.FromArgb(54,79,109),Math.Max(1.25f,size/7f)))
			{
				g.SmoothingMode = SmoothingMode.AntiAlias;
				float start=size*.14f, end=size-1-start;
				g.DrawLine(pen,start,start,end,end);
				g.DrawLine(pen,end,start,start,end);
			}
			TabCloseButtonNormal = TabCloseButtonHot = TabCloseButtonPressed = next;
			closeGlyph?.Dispose();
			closeGlyph = next;
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
				foreach (Form form in detachedTabs.Keys.ToArray()) form.Dispose();
			base.Dispose(disposing);
			if (disposing) closeGlyph?.Dispose();
		}

		public SuperTabItem AddPermanentTab(string text, Control content)
		{
			return AddPermanentTab(text, content, true);
		}

		public SuperTabItem AddPermanentTab(string text, Control content, bool select)
		{
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			if (permanentTab != null)
			{
				if (select) base.SelectedTab = permanentTab;
				return permanentTab;
			}
			var previous = base.SelectedTab;
			if (content is Form form)
			{
				form.TopLevel = false;
				form.FormBorderStyle = FormBorderStyle.None;
				form.FormClosing += delegate(object sender, FormClosingEventArgs e)
				{
					if (e.CloseReason == CloseReason.UserClosing)
					{
						e.Cancel = true;
					}
				};
			}
			SuperTabControlPanel superTabControlPanel = new SuperTabControlPanel();
			superTabControlPanel.Margin = System.Windows.Forms.Padding.Empty;
			superTabControlPanel.Padding = System.Windows.Forms.Padding.Empty;
			superTabControlPanel.Dock = DockStyle.Fill;
			content.Margin = System.Windows.Forms.Padding.Empty;
			superTabControlPanel.Name = "permanentHomePanel";
			content.Dock = DockStyle.Fill;
			superTabControlPanel.Controls.Add(content);
			permanentTab = new SuperTabItem();
			permanentTab.Name = text;
			permanentTab.Text = text;
			permanentTab.CloseButtonVisible = false;
			permanentTab.AttachedControl = superTabControlPanel;
			superTabControlPanel.TabItem = permanentTab;
			base.Controls.Add(superTabControlPanel);
			base.Tabs.Insert(0, permanentTab);
			base.SelectedTab = select || previous == null ? permanentTab : previous;
			base.Visible = true;
			content.Show();
			SizeTab(permanentTab);
			return permanentTab;
		}

		public void RemovePermanentTab()
		{
			if (permanentTab == null) return;
			var removed = permanentTab;
			var panel = removed.AttachedControl;
			permanentTab = null;
			base.Tabs.Remove(removed);
			if (panel != null)
			{
				base.Controls.Remove(panel);
				panel.Dispose();
			}
			removed.Dispose();
			base.Visible = base.Tabs.Count > 0;
		}

		private void CloseScreen(object sender, SuperTabStripTabItemCloseEventArgs e)
		{
			if (e.Tab == permanentTab && permanentTab != null)
			{
				e.Cancel = true;
				return;
			}
			var screen = (e.Tab as SuperTabItem)?.AttachedControl?.Controls.OfType<Form>().FirstOrDefault();
			if (!e.Cancel && screen != null)
			{
				// FormClosing can veto an exit. Remove the tab only after FormClosed.
				e.Cancel = true;
				screen.Close();
			}
		}

		private void PermanentTabMoving(object sender, SuperTabStripTabMovingEventArgs e)
		{
			if (permanentTab != null && (e.MoveTab == permanentTab || (e.InsertTab == permanentTab && e.InsertBefore)))
			{
				e.CanMove = false;
			}
		}

		private void superTabControl1_ControlRemoved(object sender, ControlEventArgs e)
		{
			if (base.Controls.Count <= 0)
			{
				base.Visible = false;
			}
		}

		private void tabRemoved(object sender, SuperTabStripTabRemovedEventArgs e)
		{
			if (base.Tabs.Count <= 0)
			{
				base.Visible = false;
			}
		}

		public bool SelectFormTab(string caption, Type formType)
		{
			var tab = Tabs.OfType<SuperTabItem>().FirstOrDefault(item => item.Text == caption &&
				item.AttachedControl?.Controls.OfType<Form>().Any(form => form.GetType() == formType) == true);
			if (tab == null) return false;
			SelectedTab = tab;
			return true;
		}

		public Form SelectFormTab(Type formType)
		{
			foreach (var tab in Tabs.OfType<SuperTabItem>())
			{
				var form = tab.AttachedControl?.Controls.OfType<Form>().FirstOrDefault(item => !item.IsDisposed && item.GetType() == formType);
				if (form == null) continue;
				SelectedTab = tab;
				return form;
			}
			return null;
		}

		public void OpenForm(Form parent, object sender, Form frmType = null)
		{
			string name = (sender.GetType().ToString().Contains("System.Windows.Forms.Button") ? ((Button)sender).Text : ((ToolStripMenuItem)sender).Text);
			if (base.Tabs.Count > 0)
			{
				int num = base.Tabs.IndexOf(name);
				if (num >= 0 && num <= base.Tabs.Count - 1)
				{
					base.SelectedTabIndex = num;
					return;
				}
			}
			addNewTab(parent, name, frmType);
		}

		public void addNewTab(Form parent, string text, Form frms)
		{
			ShowFormTab(parent, text, frms, null);
		}

		public void AddReusableFormTab(Form parent, string text, Form form, Action onHidden)
		{
			ShowFormTab(parent, text, form, onHidden);
		}

		private void ShowFormTab(Form parent, string text, Form frms, Action onHidden)
		{
			Visible = true;
			if (!SuspendTabRedraw())
			{
				AddFormTab(parent, text, frms, onHidden);
				return;
			}

			bool pending = true;
			void Present(object sender, EventArgs args)
			{
				if (!pending) return;
				pending = false;
				frms.Disposed -= Present;
				ResumeTabRedraw();
			}
			frms.Disposed += Present;
			try
			{
				AddFormTab(parent, text, frms, onHidden);
				// Use the form's callback queue, after the Shown posted by Form.Show.
				if (pending) frms.BeginInvoke(new MethodInvoker(() => Present(frms, EventArgs.Empty)));
			}
			catch
			{
				Present(frms, EventArgs.Empty);
				throw;
			}
		}

		private void AddFormTab(Form parent, string text, Form frms, Action onHidden)
		{
			if (onHidden != null && detachedTabs.TryGetValue(frms, out Action reattach))
			{
				detachedTabs.Remove(frms);
				reattach();
				return;
			}
			frms.FormBorderStyle = FormBorderStyle.None;
			frms.MinimumSize = Size.Empty;
			frms.MaximumSize = Size.Empty;
			frms.AutoScroll = false;
			frms.AutoScrollMinSize = Size.Empty;
			frms.Text = text;
			frms.MdiParent = parent;
			frms.WindowState = FormWindowState.Normal;
			SuperTabControlPanel superTabControlPanel = new SuperTabControlPanel();
			superTabControlPanel.Margin = System.Windows.Forms.Padding.Empty;
			superTabControlPanel.Padding = System.Windows.Forms.Padding.Empty;
			frms.Margin = System.Windows.Forms.Padding.Empty;
			superTabControlPanel.Controls.Add(frms);
			superTabControlPanel.Dock = DockStyle.Fill;
			frms.Dock = DockStyle.Fill;
			superTabControlPanel.Name = frms.Name + base.Tabs.Count + 1;
			SuperTabItem superTabItem = new SuperTabItem();
			superTabItem.CloseButtonVisible = false;
			superTabItem.AttachedControl = superTabControlPanel;
			superTabItem.Text = text;
			superTabItem.Name = text;
			superTabControlPanel.TabItem = superTabItem;

			void AttachTab()
			{
				superTabItem.FixedTabSize = Size.Empty;
				superTabItem.CloseButtonVisible = false;
				base.Controls.Add(superTabControlPanel);
				base.Tabs.Add(superTabItem);
				frms.Show();
				frms.WindowState = FormWindowState.Normal;
				frms.Bounds = superTabControlPanel.ClientRectangle;
				if (base.Tabs.Count > 0)
				{
					base.SelectedTab = superTabItem;
				}
				SizeTab(superTabItem);
				superTabItem.CloseButtonVisible = true;
			}

			void DetachTab()
			{
				Tabs.Remove(superTabItem);
				Controls.Remove(superTabControlPanel);
			}

			void RemoveTab()
			{
				frms.FormClosed -= RemoveClosedTab;
				frms.FormClosing -= HideReusableTab;
				frms.Disposed -= RemoveDisposedTab;
				bool wasDetached = detachedTabs.Remove(frms);
				if ((Disposing || IsDisposed) && !wasDetached) return;
				bool redrawSuspended = SuspendTabRedraw();
				try
				{
					superTabControlPanel.Controls.Remove(frms);
					if (!wasDetached) DetachTab();
					superTabControlPanel.Dispose();
					superTabItem.Dispose();
				}
				finally
				{
					if (redrawSuspended) ResumeTabRedraw();
				}
			}
			void RemoveClosedTab(object sender, FormClosedEventArgs args) => RemoveTab();
			void RemoveDisposedTab(object sender, EventArgs args) => RemoveTab();
			void HideReusableTab(object sender, FormClosingEventArgs args)
			{
				if (args.Cancel || args.CloseReason != CloseReason.UserClosing || parent.Disposing || parent.IsDisposed) return;
				args.Cancel = true;
				if (detachedTabs.ContainsKey(frms)) return;
				bool redrawSuspended = SuspendTabRedraw();
				try
				{
					frms.Hide();
					DetachTab();
					detachedTabs.Add(frms, AttachTab);
					onHidden();
				}
				finally
				{
					if (redrawSuspended) ResumeTabRedraw();
				}
			}
			frms.FormClosed += RemoveClosedTab;
			if (onHidden != null)
			{
				frms.FormClosing += HideReusableTab;
				frms.Disposed += RemoveDisposedTab;
			}
			AttachTab();
		}

	}
}
