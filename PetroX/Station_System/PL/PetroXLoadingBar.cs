using System;
using System.Diagnostics;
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

		private readonly Stopwatch elapsed = new Stopwatch();

		public PetroXLoadingBar()
		{
			SetStyle(ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
			BackColor = Color.Transparent;
			base.Size = new Size(298, 30);
			animation.Tick += delegate { Invalidate(); };
		}

		public void Start()
		{
			if (!PetroXBrand.IsDesignMode(this))
			{
				elapsed.Restart();
				animation.Start();
			}
		}

		public void Stop()
		{
			animation.Stop();
			elapsed.Stop();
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
						int length = Math.Max(1, rect.Width * 2 / 5);
						double phase = animation.Enabled ? (1 - Math.Cos(elapsed.Elapsed.TotalSeconds * 2.8)) / 2 : 0;
						int left = rect.Left + (int)((rect.Width - length) * phase);
						Rectangle rect2 = new Rectangle(left, 5, length, base.Height - 10);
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
