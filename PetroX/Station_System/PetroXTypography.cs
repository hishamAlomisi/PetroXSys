using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Runtime.InteropServices;

namespace Station_System
{
	public static class PetroXTypography
	{
		private static readonly PrivateFontCollection fonts;

		private static readonly List<IntPtr> buffers;

		static PetroXTypography()
		{
			fonts = new PrivateFontCollection();
			buffers = new List<IntPtr>();
			string[] array = new string[2] { "Tajawal-Regular.ttf", "Tajawal-Bold.ttf" };
			foreach (string text in array)
			{
				using (Stream stream = typeof(PetroXTypography).Assembly.GetManifestResourceStream("Station_System.Branding." + text))
				{
					if (stream != null)
					{
						byte[] array2 = new byte[(int)stream.Length];
						for (int j = 0; j < array2.Length; j += stream.Read(array2, j, array2.Length - j))
						{
						}
						IntPtr intPtr = Marshal.AllocCoTaskMem(array2.Length);
						Marshal.Copy(array2, 0, intPtr, array2.Length);
						buffers.Add(intPtr);
						fonts.AddMemoryFont(intPtr, array2.Length);
						uint count = 0u;
						AddFontMemResourceEx(intPtr, (uint)array2.Length, IntPtr.Zero, ref count);
					}
				}
			}
		}

		public static Font Create(float size, FontStyle style = FontStyle.Regular, GraphicsUnit unit = GraphicsUnit.Point)
		{
			return (fonts.Families.Length != 0) ? new Font(fonts.Families[0], size, style, unit) : new Font("Segoe UI", size, style, unit);
		}

		[DllImport("gdi32.dll")]
		private static extern IntPtr AddFontMemResourceEx(IntPtr memory, uint size, IntPtr reserved, ref uint count);
	}
}
