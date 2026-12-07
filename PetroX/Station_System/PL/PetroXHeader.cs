using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Station_System.PL
{
	public class PetroXHeader : Panel
	{
		private MenuStrip menu;

		private readonly PictureBox logo;

		private readonly Bitmap headerLogo;

		private readonly Panel tools;

		private readonly Label timeLabel;

		private readonly Label dateLabel;

		private readonly Label searchHint;

		private readonly Panel searchPanel;

		private readonly TextBox searchInput;

		private readonly PictureBox searchIcon;

		private PetroXMenuRenderer displayRenderer;

		private Font configuredFont;

		private Font compactFont;

		private Padding itemMargin;

		private Padding itemPadding = new Padding(4, 6, 4, 7);

		private bool arranging;

		[Browsable(false)]
		public string Query => searchInput.Text;

		[Browsable(false)]
		public Control SearchControl => searchPanel;

		[Browsable(false)]
		public bool SearchContainsFocus => dataAcess.Presentation.NativeInputState.ContainsFocus(searchInput);

		[Browsable(false)]
		[DefaultValue(null)]
		public MenuStrip Menu
		{
			get
			{
				return menu;
			}
			set
			{
				menu = value;
				if (menu == null)
				{
					return;
				}
				menu.Dock = DockStyle.None;
				menu.AutoSize = false;
				menu.CanOverflow = true;
				menu.LayoutStyle = ToolStripLayoutStyle.HorizontalStackWithOverflow;
				menu.BackColor = PetroXBrand.Navy;
				menu.Renderer = new PetroXMenuRenderer();
				menu.Font = PetroXTypography.Create(10.5f, FontStyle.Bold);
				configuredFont = menu.Font;
				menu.ImageScalingSize = new Size(30, 30);
				menu.Padding = new Padding(0, 3, 0, 3);
				menu.RightToLeft = RightToLeft.Yes;
				foreach (ToolStripMenuItem item in menu.Items.OfType<ToolStripMenuItem>())
				{
					item.Image = PetroXIcons.Menu(item.Name);
					item.Font = menu.Font;
					item.AutoSize = false;
					item.Size = new Size(Math.Max(66, TextRenderer.MeasureText(item.Text, menu.Font).Width + 12), 66);
					item.TextImageRelation = TextImageRelation.ImageAboveText;
					item.ImageAlign = ContentAlignment.TopCenter;
					item.TextAlign = ContentAlignment.BottomCenter;
					item.Padding = new Padding(4, 6, 4, 7);
					StyleDropDown(item);
				}
				RefreshSubmenuIcons();
				base.Controls.Add(menu);
				PerformLayout();
			}
		}

		public event EventHandler SearchChanged;

		public event KeyEventHandler SearchKeyDown;

		public event EventHandler SearchLostFocus;

		public PetroXHeader()
		{
			DoubleBuffered = true;
			BackColor = PetroXBrand.Navy;
			RightToLeft = RightToLeft.No;
			base.Height = 86;
			headerLogo = new Bitmap(PetroXBrand.HeaderLogo);
			logo = new PictureBox
			{
				Name = "petroxLogo",
				Image = headerLogo,
				SizeMode = PictureBoxSizeMode.Zoom,
				TabStop = false
			};
			tools = new Panel
			{
				BackColor = BackColor,
				Width = 392,
				Height = 68
			};
			searchPanel = new PetroXSearchPanel
			{
				BackColor = BackColor,
				Location = new Point(150, 16),
				Size = new Size(232, 38)
			};
			searchInput = new TextBox
			{
				Name = "petroxScreenSearch",
				BackColor = Color.White,
				ForeColor = PetroXBrand.Navy,
				BorderStyle = BorderStyle.None,
				Font = PetroXTypography.Create(11f),
				RightToLeft = RightToLeft.Yes,
				TextAlign = HorizontalAlignment.Right,
				Location = new Point(12, 8),
				Width = 176,
				TabIndex = 0
			};
			searchHint = new Label
			{
				Text = "البحث عن شاشة ...",
				Font = searchInput.Font,
				ForeColor = Color.FromArgb(93, 118, 149),
				TextAlign = ContentAlignment.MiddleRight,
				BackColor = Color.White,
				Dock = DockStyle.Fill
			};
			searchIcon = new PictureBox
			{
				Image = PetroXIcons.Create("search", 24, PetroXBrand.Navy),
				BackColor = Color.White,
				Location = new Point(196, 8),
				Size = new Size(24, 24),
				Cursor = Cursors.Hand,
				TabStop = false
			};
			searchHint.Click += delegate
			{
				FocusSearch();
			};
			searchIcon.Click += delegate
			{
				FocusSearch();
			};
			searchPanel.Controls.Add(searchInput);
			searchInput.Controls.Add(searchHint);
			searchPanel.Controls.Add(searchIcon);
			searchInput.GotFocus += delegate { searchHint.Visible = false; };
			searchInput.TextChanged += delegate
			{
				searchHint.Visible = searchInput.Text.Length == 0 && !dataAcess.Presentation.NativeInputState.Focused(searchInput);
				if (this.SearchChanged != null)
				{
					this.SearchChanged(this, EventArgs.Empty);
				}
			};
			searchInput.KeyDown += delegate(object sender, KeyEventArgs e)
			{
				if (this.SearchKeyDown != null)
				{
					this.SearchKeyDown(this, e);
				}
			};
			searchInput.LostFocus += delegate
			{
				searchHint.Visible = searchInput.Text.Length == 0;
				if (this.SearchLostFocus != null)
				{
					this.SearchLostFocus(this, EventArgs.Empty);
				}
			};
			timeLabel = new Label
			{
				Font = new Font("Segoe UI", 13f, FontStyle.Bold),
				ForeColor = Color.White,
				TextAlign = ContentAlignment.MiddleCenter,
				Location = new Point(0, 9),
				Size = new Size(140, 28)
			};
			dateLabel = new Label
			{
				Font = PetroXTypography.Create(9f, FontStyle.Bold),
				ForeColor = Color.White,
				TextAlign = ContentAlignment.MiddleCenter,
				Location = new Point(0, 38),
				Size = new Size(140, 23),
				RightToLeft = RightToLeft.Yes
			};
			tools.Controls.Add(searchPanel);
			tools.Controls.Add(timeLabel);
			tools.Controls.Add(dateLabel);
			base.Controls.Add(tools);
			base.Controls.Add(logo);
			UpdateClock(DateTime.Now);
		}

		internal void RefreshSubmenuIcons()
		{
			if (menu == null) return;
			int size = Math.Max(16,(int)Math.Round(22 * DeviceDpi / 96d));
			bool dark = (displayRenderer?.BackgroundColor ?? PetroXBrand.Navy).GetBrightness() < .5f;
			foreach (var root in menu.Items.OfType<ToolStripMenuItem>()) SubmenuIcons.Apply(root,size,dark);
		}

		private static void StyleDropDown(ToolStripMenuItem item)
		{
			item.DropDown.Renderer = new PetroXMenuRenderer();
			item.DropDown.Font = PetroXTypography.Create(11f);
			foreach (ToolStripMenuItem item2 in item.DropDownItems.OfType<ToolStripMenuItem>())
			{
				StyleDropDown(item2);
			}
		}

		public void FocusSearch()
		{
			dataAcess.Presentation.NativeInputState.Focus(searchInput);
		}

		public void ClearSearch()
		{
			searchInput.Clear();
		}

		public void UpdateClock(DateTime now)
		{
			timeLabel.Text = now.ToString("hh:mm:ss tt", CultureInfo.InvariantCulture);
			dateLabel.Text = now.ToString("dddd", CultureInfo.GetCultureInfo("ar")) + " " + now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
		}

		internal void ApplyDisplayStyle(DisplayStyle style, Font font)
		{
			Color background = Color.FromArgb(style.BackArgb);
			Color foreground = Color.FromArgb(style.ForeArgb);
			SuspendLayout();
			try
			{
				ApplySurface(this, background, foreground, font);
				configuredFont = font;
				itemMargin = style.GetMargin(PetroXDpi.ScaleFactor);
				itemPadding = style.GetPadding(PetroXDpi.ScaleFactor);
				Margin = style.GetMargin(PetroXDpi.ScaleFactor);
				Padding = style.GetPadding(PetroXDpi.ScaleFactor);
				if (displayRenderer == null || displayRenderer.BackgroundColor != background || displayRenderer.TextColor != foreground)
					displayRenderer = new PetroXMenuRenderer(background, foreground);
				if (menu != null)
				{
					menu.Renderer = displayRenderer;
					RefreshSubmenuIcons();
					foreach (ToolStripMenuItem item in menu.Items.OfType<ToolStripMenuItem>())
					{
						ApplyMenuStyle(item, background, foreground, font);
						ApplyMenuSpacing(item, style);
					}
				}
			}
			finally { ResumeLayout(true); }
			Invalidate(true);
		}

		private static void ApplyMenuSpacing(ToolStripMenuItem item, DisplayStyle style)
		{
			item.Margin = style.GetMargin(PetroXDpi.ScaleFactor);
			item.Padding = style.GetPadding(PetroXDpi.ScaleFactor);
			foreach (ToolStripMenuItem child in item.DropDownItems.OfType<ToolStripMenuItem>()) ApplyMenuSpacing(child, style);
		}

		private static void ApplySurface(Control surface, Color background, Color foreground, Font font)
		{
			surface.BackColor = background;
			surface.ForeColor = foreground;
			PetroXDisplay.SetControlFont(surface, font);
			foreach (Control child in surface.Controls)
			{
				if (surface is PetroXSearchPanel) PetroXDisplay.SetControlFont(child, font);
				else ApplySurface(child, background, foreground, font);
			}
		}

		private void ApplyMenuStyle(ToolStripMenuItem item, Color background, Color foreground, Font font)
		{
			item.BackColor = background;
			item.ForeColor = foreground;
			item.Font = font;
			item.DropDown.BackColor = background;
			item.DropDown.ForeColor = foreground;
			item.DropDown.Font = font;
			item.DropDown.Renderer = displayRenderer;
			foreach (ToolStripMenuItem child in item.DropDownItems.OfType<ToolStripMenuItem>())
				ApplyMenuStyle(child, background, foreground, font);
		}

		protected override void OnLayout(LayoutEventArgs e)
		{
			base.OnLayout(e);
			if (arranging || logo == null || tools == null || menu == null || configuredFont == null || Width <= 0) return;
			arranging = true;
			try
			{
				float scale = DeviceDpi / 96f;
				float density = 1f;
				Font previousFont = compactFont;
				Font layoutFont = configuredFont;
				Func<int, int> px = value => Math.Max(1, (int)Math.Ceiling(value * scale * density));
				Func<int> requiredWidth = () => px(174) + px(9) + px(8) + px(18) + px(4) + Math.Max(px(140), Math.Max(TextRenderer.MeasureText(timeLabel.Text, layoutFont).Width,
					TextRenderer.MeasureText(dateLabel.Text, layoutFont).Width) + px(8)) + Math.Max(px(232), TextRenderer.MeasureText(searchHint.Text, layoutFont).Width + px(56)) + px(20)
					+ menu.Items.Cast<ToolStripItem>().Where(item => item.Available).Sum(item => Math.Max(px(66), TextRenderer.MeasureText(item.Text, layoutFont).Width + px(16))
						+ ScaleSpacing(itemMargin, density).Horizontal);
				for (int attempt = 0; attempt < 8 && requiredWidth() > Width; attempt++)
				{
					density *= Math.Max(0.1f, (Width - px(8)) / (float)requiredWidth());
					if (layoutFont != configuredFont) layoutFont.Dispose();
					layoutFont = new Font(configuredFont.FontFamily, Math.Max(1f, configuredFont.Size * density), configuredFont.Style, configuredFont.Unit);
				}
				if (previousFont != null && previousFont.Equals(layoutFont))
				{
					if (layoutFont != configuredFont) layoutFont.Dispose();
					layoutFont = previousFont;
				}
				compactFont = layoutFont == configuredFont ? null : layoutFont;
				menu.SuspendLayout();
				try
				{
					menu.Font = layoutFont;
					foreach (Control control in new Control[] { timeLabel, dateLabel, searchInput, searchHint }) control.Font = layoutFont;
					int itemHeight = Math.Max(px(66), TextRenderer.MeasureText("قائمة", layoutFont).Height + px(43));
					menu.ImageScalingSize = new Size(px(30), px(30));
					menu.Padding = new Padding(0, px(3), 0, px(3));
					foreach (ToolStripMenuItem item in menu.Items.OfType<ToolStripMenuItem>())
					{
						item.Font = layoutFont;
						item.Margin = ScaleSpacing(itemMargin, density);
						item.Padding = ScaleSpacing(itemPadding, density);
						item.Size = new Size(Math.Max(px(66), TextRenderer.MeasureText(item.Text, layoutFont).Width + px(16)), itemHeight);
					}
					int clockWidth = Math.Max(px(140), Math.Max(TextRenderer.MeasureText(timeLabel.Text, layoutFont).Width, TextRenderer.MeasureText(dateLabel.Text, layoutFont).Width) + px(8));
					int searchWidth = Math.Max(px(232), TextRenderer.MeasureText(searchHint.Text, layoutFont).Width + px(56));
					int textHeight = Math.Max(px(23), TextRenderer.MeasureText("تاريخ", layoutFont).Height);
					int searchHeight = Math.Max(px(38), searchInput.PreferredHeight + px(16));
					tools.Size = new Size(clockWidth + searchWidth + px(20), Math.Max(px(68), textHeight * 2 + px(16)));
					searchPanel.SetBounds(clockWidth + px(10), px(16), searchWidth, searchHeight);
					searchInput.SetBounds(px(12), (searchHeight - searchInput.PreferredHeight) / 2, Math.Max(1, searchWidth - px(56)), searchInput.PreferredHeight);
					searchIcon.SetBounds(searchWidth - px(36), (searchHeight - px(24)) / 2, px(24), px(24));
					searchIcon.SizeMode = PictureBoxSizeMode.Zoom;
					timeLabel.SetBounds(0, px(9), clockWidth, textHeight);
					dateLabel.SetBounds(0, timeLabel.Bottom + px(1), clockWidth, textHeight);
					int menuHeight = itemHeight + menu.Padding.Vertical + (int)Math.Ceiling(itemMargin.Vertical * density);
					Height = Math.Max(px(86), Math.Max(menuHeight + px(14), Math.Max(tools.Height, searchPanel.Bottom) + px(18)));
					logo.SetBounds(Math.Max(0, Width - px(174) - px(9)), px(6), px(174), Height - px(12));
					tools.Location = new Point(px(8), (Height - tools.Height) / 2);
					menu.SetBounds(tools.Right + px(9), (Height - menuHeight) / 2, Math.Max(1, logo.Left - tools.Right - px(18)), menuHeight);
				}
				finally { menu.ResumeLayout(true); }
				if (previousFont != null && previousFont != compactFont) previousFont.Dispose();
			}
			finally { arranging = false; }
		}

		private static Padding ScaleSpacing(Padding spacing, float density)
		{
			return new Padding((int)Math.Ceiling(spacing.Left * density), (int)Math.Ceiling(spacing.Top * density),
				(int)Math.Ceiling(spacing.Right * density), (int)Math.Ceiling(spacing.Bottom * density));
		}

		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			if (!disposing) return;
			if (compactFont != null) compactFont.Dispose();
			if (headerLogo != null) headerLogo.Dispose();
			if (searchIcon != null && searchIcon.Image != null) searchIcon.Image.Dispose();
		}
	}
}
