using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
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

		private CancellationTokenSource reportRequest;
		private IntPtr reportInputWindow;
		internal bool IsLoadingReport => reportRequest != null;

		[DllImport("user32.dll")] private static extern bool EnableWindow(IntPtr window, bool enable);
		[DllImport("user32.dll")] private static extern bool IsWindowEnabled(IntPtr window);

		protected Task RunReportAsync(Func<CancellationToken, Task> load) => RunReportAsync(load, null);

		protected async Task RunReportAsync(Func<CancellationToken, Task> load, string progressCaption)
		{
			if (reportRequest != null || IsDisposed || Disposing) return;
			using var request = new CancellationTokenSource();
			reportRequest = request;
			using var progress = progressCaption == null ? Presentation.OperationProgress.Begin(this) :
				Presentation.OperationProgress.Begin(this, progressCaption);
			// Preserve the managed Enabled properties used by legacy report filters and permissions.
			var window = IsHandleCreated ? Handle : IntPtr.Zero;
			if (window != IntPtr.Zero && IsWindowEnabled(window)) reportInputWindow = window;
			try
			{
				if (reportInputWindow != IntPtr.Zero) EnableWindow(reportInputWindow, false);
				await load(request.Token);
			}
			catch (OperationCanceledException) when (request.IsCancellationRequested) { }
			catch (Exception error)
			{
				if (!request.IsCancellationRequested && !IsDisposed) msg.errorMsg(error.Message);
			}
			finally
			{
				if (ReferenceEquals(reportRequest, request))
				{
					reportRequest = null;
					RestoreReportInput();
				}
			}
		}

		public void CancelReport()
		{
			if (reportRequest == null) return;
			reportRequest.Cancel();
			reportRequest = null;
			RestoreReportInput();
		}

		private void RestoreReportInput()
		{
			if (!IsDisposed && !Disposing && IsHandleCreated && Handle == reportInputWindow && Enabled)
				EnableWindow(reportInputWindow, true);
			reportInputWindow = IntPtr.Zero;
		}

		protected static async Task<System.Data.DataTable> ReadReportAsync(string sql, CancellationToken token, bool extractSummaries = false,
			params System.Data.SqlClient.SqlParameter[] parameters)
		{
			var result = await Task.Run(async () =>
			{
				var table = await Requests.ReadOpeningRecordsAsync(sql, token, parameters).ConfigureAwait(false);
				if (table.Columns.Count == 1 && table.Columns.Contains("error") && table.Rows.Count != 0)
					throw new System.Data.DataException(Convert.ToString(table.Rows[0][0]));
				return extractSummaries ? Presentation.GridSummaryRows.Extract(table) : table;
			}, token);
			token.ThrowIfCancellationRequested();
			return result;
		}

		private DateTimePicker activePicker;
		private bool filtering;

		public virtual bool OpenStatementDocument(Presentation.StatementDocument document) => false;

		[ThreadStatic] private static bool preparingTab;
		private Action openingInitialization;

		public static BaseForm PrepareTab(Type type)
		{
			bool previous = preparingTab;
			preparingTab = true;
			try { return (BaseForm)Activator.CreateInstance(type); }
			finally { preparingTab = previous; }
		}

		protected void InitializeForOpening(Action initialize)
		{
			if (preparingTab) openingInitialization += initialize;
			else initialize();
		}

		public void InitializePreparedTab()
		{
			var initialize = openingInitialization;
			openingInitialization = null;
			initialize?.Invoke();
		}

		public virtual bool ReuseManagedTab => false;

		public virtual void PrepareManagedOpen(bool reopening) { }

		public virtual Task RefreshManagedOpenAsync(bool reopening, CancellationToken cancellationToken) => Task.CompletedTask;

		public virtual void ReleaseManagedData() { }

		protected Task FocusManagedEditorAsync(System.Windows.UIElement editor, CancellationToken cancellationToken)
		{
			return editor.Dispatcher.InvokeAsync(() =>
			{
				if (Visible && !IsDisposed) editor.Focus();
			}, System.Windows.Threading.DispatcherPriority.Input, cancellationToken).Task;
		}

		private const int WM_KEYDOWN = 256;

		private const int WM_KEYUP = 257;

		private const int WM_LBUTTONDOWN = 513;

		private const int WM_RBUTTONDOWN = 516;

		private const int VK_RIGHT = 39;

		private const int DTM_GETMONTHCAL = 0x1008;

		public DateTime getDateVaule(DataGridViewCell cell)
		{
			return getDateVaule(cell.Value);
		}

		public DateTime getDateVaule(object cell)
		{
			return BusinessDate.Read(cell);
		}

		[DllImport("user32.dll")]
		private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

		protected override void OnLoad(EventArgs e)
		{
			using var timing = Presentation.FormOpeningTiming.Measure(GetType().Name + " Load");
			InitializePreparedTab();
			BeforeDisplayLoad?.Invoke(this);
			Presentation.InputFocus.Install();
			Presentation.InputFocus.Attach(this);
			ConfigureDatePickers(this);
			Application.AddMessageFilter(this);
			filtering = true;
			base.OnLoad(e);
			Presentation.AccountDirectoryUpdates.Attach(this);
			AfterDisplayLoad?.Invoke(this);
            Presentation.DefaultFormAction.Attach(this);
		}

		protected override void OnFormClosed(FormClosedEventArgs e)
		{
			RemoveInputFilter();
			base.OnFormClosed(e);
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				reportRequest?.Cancel();
				RemoveInputFilter();
			}
			base.Dispose(disposing);
		}

		private void RemoveInputFilter()
		{
			if (!filtering) return;
			Application.RemoveMessageFilter(this);
			activePicker = null;
			filtering = false;
		}

		private void ConfigureDatePickers(Control parent)
		{
			foreach (Control control in parent.Controls)
			{
				DateTimePicker dtp = control as DateTimePicker;
				if (dtp != null)
				{
					if (dtp.Format != DateTimePickerFormat.Time && (dtp.Format != DateTimePickerFormat.Custom || string.IsNullOrEmpty(dtp.CustomFormat)))
					{
						dtp.Format = DateTimePickerFormat.Custom;
						dtp.CustomFormat = Formate;
					}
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
			if (m.Msg == WM_KEYDOWN && (Keys)m.WParam == Keys.Enter && ModifierKeys == Keys.None && ContainsFocus &&
                Control.FromChildHandle(m.HWnd)?.FindForm() == this)
            {
                if (activePicker != null && activePicker.Focused &&
                    SendMessage(activePicker.Handle, DTM_GETMONTHCAL, IntPtr.Zero, IntPtr.Zero) == IntPtr.Zero)
                    CommitDateInput(activePicker);
                if (Presentation.DefaultFormAction.TryInvoke(this, (m.LParam.ToInt64() & (1L << 30)) != 0)) return true;
            }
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
