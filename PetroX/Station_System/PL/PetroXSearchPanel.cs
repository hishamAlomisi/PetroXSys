using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Station_System.PL
{
	public class PetroXSearchPanel : Panel
	{
		public PetroXSearchPanel()
		{
			DoubleBuffered = true;
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			base.OnPaint(e);
			e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
			if (Width < 4 || Height < 4) return;
			using (GraphicsPath path = PetroXButton.Round(new Rectangle(1, 1, base.Width - 3, base.Height - 3), 10))
			{
				using (Pen pen = new Pen(ForeColor, 1f))
				{
					e.Graphics.FillPath(Brushes.White, path);
					e.Graphics.DrawPath(pen, path);
				}
			}
		}
	}
}
