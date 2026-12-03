using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace dataAcess.Properties
{
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	[DebuggerNonUserCode]
	[CompilerGenerated]
	public class Resources
	{
		private static ResourceManager resourceMan;

		private static CultureInfo resourceCulture;

		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public static ResourceManager ResourceManager
		{
			get
			{
				if (resourceMan == null)
				{
					resourceMan = new ResourceManager("dataAcess.Properties.Resources", typeof(Resources).Assembly);
				}
				return resourceMan;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public static CultureInfo Culture
		{
			get
			{
				return resourceCulture;
			}
			set
			{
				resourceCulture = value;
			}
		}

		public static Bitmap close => (Bitmap)ResourceManager.GetObject("close", resourceCulture);

		public static Bitmap edit => (Bitmap)ResourceManager.GetObject("edit", resourceCulture);

		public static Bitmap exit => (Bitmap)ResourceManager.GetObject("exit", resourceCulture);

		public static Bitmap header_hight => (Bitmap)ResourceManager.GetObject("header_hight", resourceCulture);

		public static Bitmap header_width => (Bitmap)ResourceManager.GetObject("header_width", resourceCulture);

		public static Bitmap Info => (Bitmap)ResourceManager.GetObject("Info", resourceCulture);

		internal Resources()
		{
		}
	}
}
