using System.Windows.Forms;

namespace dataAcess
{
	public static class msg
	{
		public static void infMsg(string msg = "تمت العملية بنجاح", string title = "تنبيه")
		{
			MessageBox.Show(msg, title, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}

		public static void errorMsg(string msg = "يوجد خطأ في تنفيذ العملية", string title = "خطأ")
		{
			MessageBox.Show(msg, title, MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}

		public static void warningMsg(string msg = "يجب الانتباه قبل تنفيذ العملية", string title = "تحذير")
		{
			MessageBox.Show(msg, title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}

		public static bool questionMsg(string msg = "هل ترغب في تنفيذ العملية", string title = "تنبيه")
		{
			return MessageBox.Show(msg, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading) == DialogResult.Yes;
		}

		public static bool questionWarningMsg(string msg = "هل ترغب في تنفيذ العملية", string title = "تنبيه")
		{
			return MessageBox.Show(msg, title, MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading) == DialogResult.Yes;
		}
	}
}
