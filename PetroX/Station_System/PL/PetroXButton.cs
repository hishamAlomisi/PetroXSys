using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Station_System.PL
{
	public class PetroXButton : Control, IButtonControl
	{
		private sealed class ButtonAccessibility : ControlAccessibleObject
		{
			private readonly PetroXButton button;

			public override string DefaultAction => "اضغط";

			public override string Name
			{
				get
				{
					return button.AccessibleName ?? button.Text.Replace("&", "");
				}
				set
				{
					button.AccessibleName = value;
				}
			}

			public override AccessibleRole Role => AccessibleRole.PushButton;

			public override AccessibleStates State => (AccessibleStates)((int)((uint)base.State | (uint)(button.isDefault ? 256 : 0)) | ((button.mousePressed || button.keyPressed) ? 8 : 0));

			internal ButtonAccessibility(PetroXButton button)
				: base(button)
			{
				this.button = button;
			}

			public override void DoDefaultAction()
			{
				button.PerformClick();
			}
		}

		private bool primary;

		private bool hovered;

		private bool mousePressed;

		private bool keyPressed;

		private bool isDefault;
		private bool compactDisplay, displayColors;
		private Color displayBack, displayFore;
		private string iconKind = string.Empty;

		[DefaultValue("")]
		public string IconKind
		{
			get { return iconKind; }
			set { iconKind = value ?? string.Empty; Invalidate(); }
		}

		[Browsable(false)]
		public string EffectiveIconKind => string.IsNullOrEmpty(iconKind) ? PetroXIcons.ButtonKind(Name, Text) : iconKind;

		internal void ApplyDisplayStyle(bool customColors, Color back, Color fore)
		{
			compactDisplay = true;
			displayColors = customColors; displayBack = back; displayFore = fore;
			PetroXDisplay.ApplySpacing(this);
			Invalidate();
		}

		private DialogResult result;

		[DefaultValue(false)]
		public bool Primary
		{
			get
			{
				return primary;
			}
			set
			{
				primary = value;
				Invalidate();
			}
		}

		[DefaultValue(DialogResult.None)]
		public DialogResult DialogResult
		{
			get
			{
				return result;
			}
			set
			{
				if (!Enum.IsDefined(typeof(DialogResult), value))
				{
					throw new InvalidEnumArgumentException();
				}
				result = value;
			}
		}

		public PetroXButton()
		{
			SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable | ControlStyles.SupportsTransparentBackColor | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
			SetStyle(ControlStyles.StandardClick | ControlStyles.StandardDoubleClick, value: false);
			BackColor = Color.Transparent;
			Font = PetroXTypography.Create(13f, FontStyle.Bold);
			Cursor = Cursors.Hand;
			base.Size = new Size(160, 44);
			base.TabStop = true;
			base.AccessibleRole = AccessibleRole.PushButton;
		}

		public void NotifyDefault(bool value)
		{
			isDefault = value;
			Invalidate();
		}

		public void PerformClick()
		{
			if (!base.Enabled || !base.CanSelect || base.IsDisposed)
			{
				return;
			}
			Form form = FindForm();
			if (form == null || !base.CausesValidation || form.Validate())
			{
				if (form != null && result != DialogResult.None)
				{
					form.DialogResult = result;
				}
				OnClick(EventArgs.Empty);
			}
		}

		protected override void OnPaintBackground(PaintEventArgs e)
		{
			if (base.Parent is PictureBox pictureBox && pictureBox.Image != null && pictureBox.SizeMode == PictureBoxSizeMode.StretchImage)
			{
				e.Graphics.DrawImage(pictureBox.Image, new Rectangle(-base.Left, -base.Top, pictureBox.ClientSize.Width, pictureBox.ClientSize.Height));
			}
			else
			{
				base.OnPaintBackground(e);
			}
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			if (base.Width < 4 || base.Height < 4)
			{
				return;
			}
			Graphics graphics = e.Graphics;
			if ((compactDisplay || RecordFormLayout.IsInstalled(FindForm())) && PetroXActionTemplate.Paint(this, graphics, mousePressed || keyPressed)) return;
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
			bool flag = mousePressed || keyPressed;
			RectangleF rect = new RectangleF(1.5f, 1.5f, (float)base.Width - 3f, (float)base.Height - 3f);
			Color color = (Primary ? Color.FromArgb(0, 161, 244) : Color.FromArgb(252, 254, 255));
			Color color2 = (Primary ? Color.FromArgb(0, 113, 203) : Color.FromArgb(229, 242, 253));
			if (hovered)
			{
				color = (Primary ? Color.FromArgb(26, 182, 255) : Color.White);
			}
			if (flag)
			{
				color = (Primary ? Color.FromArgb(0, 139, 225) : Color.FromArgb(217, 236, 252));
				color2 = (Primary ? Color.FromArgb(0, 102, 189) : Color.FromArgb(205, 229, 249));
			}
			if (!base.Enabled)
			{
				color = Color.FromArgb(186, 205, 221);
				color2 = Color.FromArgb(166, 189, 209);
			}
			Color color3 = (Primary ? Color.FromArgb(54, 185, 251) : Color.FromArgb(135, 190, 230));
			if (compactDisplay)
			{
				Color background = displayColors ? displayBack : SystemColors.Control;
				color = color2 = flag ? ControlPaint.Dark(background, .08f) : hovered ? ControlPaint.Light(background, .08f) : background;
				color3 = Color.FromArgb(PetroXDisplay.Current.FieldBorderArgb);
			}
			using (GraphicsPath path = Round(rect, compactDisplay ? 0f : 12f))
			{
				using (LinearGradientBrush brush = new LinearGradientBrush(rect, color, color2, 90f))
				{
					using (Pen pen = new Pen(color3, 1f))
					{
						graphics.FillPath(brush, path);
						graphics.DrawPath(pen, path);
					}
				}
			}
			Color color4 = ((!base.Enabled) ? Color.FromArgb(99, 124, 148) : (Primary ? Color.White : PetroXBrand.Navy));
			if (compactDisplay) color4 = Enabled ? displayColors ? displayFore : SystemColors.ControlText : SystemColors.GrayText;
			float dpiScale = graphics.DpiX / 96f;
			int iconSize = (int)Math.Round(23 * dpiScale);
			int edge = (int)Math.Ceiling((compactDisplay ? 1 : 9) * dpiScale);
			int iconReserve = iconSize + (int)Math.Ceiling((compactDisplay ? 1 : 13) * dpiScale);
			var inset = compactDisplay ? Padding : System.Windows.Forms.Padding.Empty;
			Rectangle bounds = new Rectangle(edge + inset.Left, 1 + inset.Top, Math.Max(1, base.Width - edge - iconReserve - inset.Horizontal), Math.Max(1, base.Height - 2 - inset.Vertical));
			PetroXIcons.Draw(graphics, new RectangleF(base.Width - iconSize - edge - inset.Right, inset.Top + (float)(base.Height - inset.Vertical - iconSize) / 2f, iconSize, iconSize), color4, EffectiveIconKind);
			TextFormatFlags textFlags = TextFormatFlags.SingleLine | TextFormatFlags.HorizontalCenter | TextFormatFlags.RightToLeft | TextFormatFlags.VerticalCenter;
			if (compactDisplay) textFlags |= TextFormatFlags.NoPadding;
			TextRenderer.DrawText(graphics, Text, Font, bounds, color4, textFlags);
			if (!Focused || !ShowFocusCues)
			{
				return;
			}
			RectangleF rect2 = compactDisplay ? rect : RectangleF.Inflate(rect, -4f, -4f);
			using (GraphicsPath path2 = Round(rect2, compactDisplay ? 0f : 8f))
			{
				using (Pen pen2 = new Pen(Primary ? Color.FromArgb(151, 224, 255) : Color.FromArgb(90, 162, 218), 1f))
				{
					graphics.DrawPath(pen2, path2);
				}
			}
		}

		protected override void OnMouseEnter(EventArgs e)
		{
			hovered = true;
			base.OnMouseEnter(e);
			Invalidate();
		}

		protected override void OnMouseLeave(EventArgs e)
		{
			hovered = false;
			base.OnMouseLeave(e);
			Invalidate();
		}

		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			if (e.Button == MouseButtons.Left && base.Enabled && WithinSurface(e.Location))
			{
				Focus();
				mousePressed = true;
				base.Capture = true;
				Invalidate();
			}
		}

		protected override void OnMouseUp(MouseEventArgs e)
		{
			bool flag = e.Button == MouseButtons.Left && mousePressed && WithinSurface(e.Location);
			mousePressed = false;
			base.Capture = false;
			base.OnMouseUp(e);
			Invalidate();
			if (flag)
			{
				PerformClick();
			}
		}

		protected override void OnMouseCaptureChanged(EventArgs e)
		{
			if (!base.Capture)
			{
				mousePressed = false;
			}
			base.OnMouseCaptureChanged(e);
			Invalidate();
		}

		protected override bool IsInputKey(Keys keyData)
		{
			return keyData == Keys.Space || base.IsInputKey(keyData);
		}

		protected override void OnKeyDown(KeyEventArgs e)
		{
			if (e.KeyData == Keys.Space)
			{
				keyPressed = true;
				bool handled = (e.SuppressKeyPress = true);
				e.Handled = handled;
				Invalidate();
			}
			base.OnKeyDown(e);
		}

		protected override void OnKeyUp(KeyEventArgs e)
		{
			bool flag = e.KeyData == Keys.Space && keyPressed;
			if (e.KeyData == Keys.Space)
			{
				keyPressed = false;
				bool handled = (e.SuppressKeyPress = true);
				e.Handled = handled;
				Invalidate();
			}
			base.OnKeyUp(e);
			if (flag)
			{
				PerformClick();
			}
		}

		protected override bool ProcessDialogKey(Keys keyData)
		{
			if (keyData == Keys.Return)
			{
				PerformClick();
				return true;
			}
			return base.ProcessDialogKey(keyData);
		}

		protected override bool ProcessMnemonic(char charCode)
		{
			if (base.CanSelect && Control.IsMnemonic(charCode, Text))
			{
				PerformClick();
				return true;
			}
			return base.ProcessMnemonic(charCode);
		}

		protected override void OnGotFocus(EventArgs e)
		{
			base.OnGotFocus(e);
			Invalidate();
		}

		protected override void OnLostFocus(EventArgs e)
		{
			keyPressed = (mousePressed = false);
			base.OnLostFocus(e);
			Invalidate();
		}

		protected override void OnTextChanged(EventArgs e)
		{
			base.OnTextChanged(e);
			Invalidate();
		}

		public override Size GetPreferredSize(Size proposedSize)
		{
			Size text = TextRenderer.MeasureText(Text ?? string.Empty, Font, Size.Empty, TextFormatFlags.SingleLine);
			if (compactDisplay && PetroXActionTemplate.For(this) != null)
			{
				int side = PetroXActionTemplate.IconSize(this);
                return new Size(text.Width + side + (int)Math.Ceiling(5 * PetroXDisplay.DesignScaleFactor(this)) + Padding.Horizontal, Math.Max(text.Height, side) + (int)Math.Ceiling(2 * PetroXDisplay.DesignScaleFactor(this)) + Padding.Vertical);
			}
			float dpiScale = 1f;
			if (IsHandleCreated) using (Graphics graphics = CreateGraphics()) dpiScale = graphics.DpiX / 96f;
            float designScale = PetroXDisplay.DesignScaleFactor(this);
            if (compactDisplay) return new Size(text.Width + (int)Math.Ceiling(25 * designScale) + Padding.Horizontal, Math.Max(text.Height, (int)Math.Ceiling(23 * designScale)) + (int)Math.Ceiling(2 * designScale) + Padding.Vertical);
            return new Size(text.Width + (int)Math.Ceiling(45 * designScale), Math.Max(text.Height + (int)Math.Ceiling(12 * designScale), (int)Math.Ceiling(44 * designScale)));
		}

		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			Invalidate();
		}

		protected override void OnEnabledChanged(EventArgs e)
		{
			if (!base.Enabled)
			{
				keyPressed = (mousePressed = false);
			}
			base.OnEnabledChanged(e);
			Invalidate();
		}

		private bool WithinSurface(Point point)
		{
			using (GraphicsPath graphicsPath = Round(new RectangleF(1.5f, 1.5f, (float)base.Width - 3f, (float)base.Height - 3f), 12f))
			{
				return graphicsPath.IsVisible(point);
			}
		}

		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new ButtonAccessibility(this);
		}

		internal static GraphicsPath Round(Rectangle rect, int radius)
		{
			return Round((RectangleF)rect, (float)radius);
		}

		internal static GraphicsPath Round(RectangleF rect, float radius)
		{
			radius = Math.Max(0.5f, Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2f));
			float num = radius * 2f;
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddArc(rect.Left, rect.Top, num, num, 180f, 90f);
			graphicsPath.AddArc(rect.Right - num, rect.Top, num, num, 270f, 90f);
			graphicsPath.AddArc(rect.Right - num, rect.Bottom - num, num, num, 0f, 90f);
			graphicsPath.AddArc(rect.Left, rect.Bottom - num, num, num, 90f, 90f);
			graphicsPath.CloseFigure();
			return graphicsPath;
		}
	}
}
