using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace dataAcess
{
	public class BaseForm : Form, IMessageFilter
	{
		// Host applications may apply their display policy before a form loads data or renders.
		public static Action<Form> BeforeDisplayLoad;
		public static Action<Form> AfterDisplayLoad;
		public static Func<Form, bool, bool> MoveEntryFocus;
		public static string Formate = "dd/MM/yyyy";

		private DateTimePicker activePicker;

		public virtual bool OpenStatementDocument(Presentation.StatementDocument document) => false;

		private const int WM_KEYDOWN = 256;

		private const int WM_KEYUP = 257;

		private const int WM_LBUTTONDOWN = 513;

		private const int WM_RBUTTONDOWN = 516;

		private const int VK_RIGHT = 39;

		private const int DTM_GETMONTHCAL = 0x1008;

		public DateTime getDateVaule(DataGridViewCell cell)
		{
			if (cell.Value != null && cell.Value is DateTime result)
			{
				return result;
			}
			return DateTime.Now;
		}

		public DateTime getDateVaule(object cell)
		{
			if (cell != null && cell is DateTime result)
			{
				return result;
			}
			return DateTime.Now;
		}

		[DllImport("user32.dll")]
		private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

		protected override void OnLoad(EventArgs e)
		{
			BeforeDisplayLoad?.Invoke(this);
			Presentation.InputFocus.Install();
			Presentation.InputFocus.Attach(this);
			ConfigureDatePickers(this);
			Application.AddMessageFilter(this);
			base.OnLoad(e);
			AfterDisplayLoad?.Invoke(this);
		}

		protected override void OnFormClosed(FormClosedEventArgs e)
		{
			Application.RemoveMessageFilter(this);
			base.OnFormClosed(e);
		}

		private void ConfigureDatePickers(Control parent)
		{
			foreach (Control control in parent.Controls)
			{
				DateTimePicker dtp = control as DateTimePicker;
				if (dtp != null)
				{
					dtp.Format = DateTimePickerFormat.Custom;
					dtp.CustomFormat = Formate;
					dtp.Enter += delegate
					{
						activePicker = dtp;
					};
					dtp.Leave += delegate
					{
						if (activePicker == dtp)
						{
							activePicker = null;
						}
					};
				}
				if (control.HasChildren)
				{
					ConfigureDatePickers(control);
				}
			}
		}

		public bool PreFilterMessage(ref Message m)
		{
			DateTimePicker picker = activePicker;
			bool editingDate = picker != null && !picker.IsDisposed && picker.IsHandleCreated && picker.Focused;
			bool click = m.Msg == WM_LBUTTONDOWN || m.Msg == WM_RBUTTONDOWN;
			// The popup handles its own input. The segment-commit key can move
			// its selected day before the actual click is processed.
			if (editingDate && (click || m.Msg == WM_KEYDOWN) && SendMessage(picker.Handle, DTM_GETMONTHCAL, IntPtr.Zero, IntPtr.Zero) != IntPtr.Zero)
				return false;

			if (m.Msg == WM_KEYDOWN && (Keys)m.WParam == Keys.Tab &&
				(ModifierKeys & (Keys.Control | Keys.Alt)) == Keys.None && ContainsFocus &&
				Control.FromChildHandle(m.HWnd)?.FindForm() == this && MoveEntryFocus != null)
			{
				if (editingDate) CommitDateInput(picker);
				return MoveEntryFocus(this, (ModifierKeys & Keys.Shift) != 0);
			}
			if (!editingDate)
			{
				return false;
			}
			bool leavingDate = click && Control.FromChildHandle(m.HWnd) != picker;
			bool commitKey = m.Msg == WM_KEYDOWN && ((Keys)m.WParam == Keys.Tab || (Keys)m.WParam == Keys.Enter);
			if (leavingDate || commitKey)
			{
				CommitDateInput(picker);
			}
			return false;
		}

		private static void CommitDateInput(DateTimePicker dtp)
		{
			if (dtp.IsHandleCreated)
			{
				SendMessage(dtp.Handle, WM_KEYDOWN, (IntPtr)VK_RIGHT, IntPtr.Zero);
				SendMessage(dtp.Handle, WM_KEYUP, (IntPtr)VK_RIGHT, IntPtr.Zero);
			}
		}
	}
}
