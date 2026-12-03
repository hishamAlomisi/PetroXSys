using System.Drawing;
using System.Windows.Forms;

namespace Station_System.PL
{
	public class PetroXMenuRenderer : ToolStripProfessionalRenderer
	{
		private class PetroXMenuColors : ProfessionalColorTable
		{
			private readonly Color background, accent;
			internal PetroXMenuColors(Color background, Color foreground)
			{ this.background = background; accent = Blend(background, foreground, .18f); }

			public override Color ToolStripDropDownBackground => background;

			public override Color ImageMarginGradientBegin => background;

			public override Color ImageMarginGradientMiddle => ImageMarginGradientBegin;

			public override Color ImageMarginGradientEnd => ImageMarginGradientBegin;

			public override Color MenuBorder => accent;

			public override Color SeparatorDark => accent;

			public override Color OverflowButtonGradientBegin => background;

			public override Color OverflowButtonGradientMiddle => background;

			public override Color OverflowButtonGradientEnd => background;
		}

		public Color BackgroundColor { get; }
		public Color TextColor { get; }

		public PetroXMenuRenderer() : this(PetroXBrand.Navy, Color.White) { }

		public PetroXMenuRenderer(Color background, Color foreground)
			: base(new PetroXMenuColors(background, foreground))
		{
			BackgroundColor = background;
			TextColor = foreground;
			base.RoundedEdges = false;
		}

		private static Color Blend(Color background, Color foreground, float amount)
		{
			return Color.FromArgb((int)(background.R + (foreground.R - background.R) * amount),
				(int)(background.G + (foreground.G - background.G) * amount),
				(int)(background.B + (foreground.B - background.B) * amount));
		}

		protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
		{
			e.Graphics.Clear(BackgroundColor);
		}

		protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
		{
			if (e.Item.Selected || e.Item.Pressed)
			{
				using (SolidBrush brush = new SolidBrush(Blend(BackgroundColor, TextColor, .18f)))
				{
					e.Graphics.FillRectangle(brush, new Rectangle(Point.Empty, e.Item.Size));
				}
			}
			if (!(e.ToolStrip is ToolStripDropDown))
			{
				using (Pen pen = new Pen(Blend(BackgroundColor, TextColor, .14f)))
				{
					e.Graphics.DrawLine(pen, 0, 12, 0, e.Item.Height - 12);
				}
			}
		}

		protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
		{
			e.TextColor = e.Item.Enabled ? TextColor : Blend(BackgroundColor, TextColor, .5f);
			base.OnRenderItemText(e);
		}
	}
}
