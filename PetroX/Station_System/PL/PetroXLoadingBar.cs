using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Station_System.PL
{
	public class PetroXLoadingBar : Control
	{
		private readonly Timer animation = new Timer
		{
			Interval = 35
		};

		private int offset;

		public PetroXLoadingBar()
		{
			SetStyle(ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
			BackColor = Color.Transparent;
			base.Size = new Size(298, 30);
			animation.Tick += delegate
			{
				offset = (offset + 8) % (base.Width + 120);
				Invalidate();
			};
		}

		public void Start()
		{
			if (!PetroXBrand.IsDesignMode(this))
			{
				animation.Start();
			}
		}

		public void Stop()
		{
			animation.Stop();
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
			Rectangle rect = new Rectangle(2, 2, base.Width - 5, base.Height - 5);
			using (GraphicsPath graphicsPath = PetroXButton.Round(rect, 12))
			{
				using (SolidBrush brush = new SolidBrush(Color.FromArgb(240, 247, 252)))
				{
					using (Pen pen = new Pen(Color.FromArgb(118, 167, 206), 1.5f))
					{
						e.Graphics.FillPath(brush, graphicsPath);
						e.Graphics.DrawPath(pen, graphicsPath);
						e.Graphics.SetClip(graphicsPath);
						Rectangle rect2 = new Rectangle(animation.Enabled ? (offset - 120) : 5, 5, animation.Enabled ? 120 : (base.Width / 3), base.Height - 10);
						using (LinearGradientBrush brush2 = new LinearGradientBrush(rect2, Color.FromArgb(0, 219, 247), Color.FromArgb(0, 132, 245), 90f))
						{
							e.Graphics.FillRectangle(brush2, rect2);
						}
						e.Graphics.ResetClip();
					}
				}
			}
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				animation.Dispose();
			}
			base.Dispose(disposing);
		}
	}
}
