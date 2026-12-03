using System.Windows.Forms;

namespace Station_System.BL
{
	public static class cls_Messages
	{
		public static void Error_M(string msg)
		{
			MessageBox.Show(msg, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
		}

		public static void Warning_M(string msg)
		{
			MessageBox.Show(msg, "تنبيه!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
		}

		public static void Info_M(string msg, string title)
		{
			MessageBox.Show(msg, title, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
		}

		public static DialogResult Quistion_M(string msg, string title)
		{
			return MessageBox.Show(msg, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
		}
	}
}
