using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace dataAcess.Presentation
{
    public static class OperationProgress
    {
        private const string Updating = "جاري تحديث البيانات ...";
        private const string Working = "جاري تنفيذ العملية ...";
        private const int Delay = 5000;
        private const int WakeMessage = 0x8000 + 71;
        private static readonly object gate = new object();
        private static readonly List<Scope> operations = new List<Scope>();
        private static readonly AsyncLocal<Scope> currentScope = new AsyncLocal<Scope>();
        private static Monitor monitor;
        internal enum DisplayMode { Delayed, Immediate, Preparing, Embedded }

        // Capture handles on the application's UI thread. The indicator's STA never touches
        // another thread's controls, even while WinForms is creating or binding a large grid.
        public static Scope Begin(Control owner, string message = Updating)
        {
            return Add(owner, message, DisplayMode.Delayed);
        }

        public static Scope BeginImmediate(Control owner, string message) => Add(owner, message, DisplayMode.Immediate);

        public static Scope Preparing(Control owner, string caption)
        {
            return Add(owner, PreparingText(caption), DisplayMode.Preparing);
        }

        public static IDisposable UseEmbeddedIndicator(Control owner) => Add(owner, null, DisplayMode.Embedded);

        private static string PreparingText(string caption)
        {
            string name = caption.Replace("&", "").Trim();
            return (name.StartsWith("شاشة ", StringComparison.Ordinal) ? "جاري تجهيز " : "جاري تجهيز شاشة ") + name + " ...";
        }

        private static Scope Add(Control owner, string message, DisplayMode mode)
        {
            var current = monitor;
            if (current == null || GetCurrentThreadId() != current.UiThread) return null;
            var handle = owner != null && owner.IsHandleCreated ? owner.Handle : GetActiveWindow();
            if (handle == IntPtr.Zero) return null;
            Scope scope;
            lock (gate)
            {
                var parent = currentScope.Value;
                scope = new Scope(handle, message, mode, parent != null && operations.Contains(parent) ? parent : null);
                operations.Add(scope);
            }
            currentScope.Value = scope;
            if (mode != DisplayMode.Delayed) current.Wake();
            return scope;
        }

        public sealed class Scope : IDisposable
        {
            internal readonly IntPtr Owner;
            internal readonly long Started = Stopwatch.GetTimestamp();
            internal readonly DisplayMode Mode;
            private readonly Scope parent;
            internal bool Dismissed;
            internal bool IsDismissed => Dismissed || (parent?.IsDismissed ?? false);
            internal string Message;
            internal double Fraction;
            internal Scope(IntPtr owner, string message, DisplayMode mode, Scope parent)
            {
                Owner = owner;
                Message = message;
                Mode = mode;
                this.parent = parent;
                Fraction = mode == DisplayMode.Preparing ? 0 : -1;
            }

            internal bool IsVisibleOn(IntPtr foreground) =>
                GetAncestor(Owner, 2) == foreground && IsWindowVisible(Owner);

            public void Screen(string caption, int prepared, int total)
            {
                lock (gate)
                {
                    Message = PreparingText(caption);
                    Fraction = (double)prepared / total;
                }
                monitor?.Wake();
            }

            public void Dispose()
            {
                lock (gate) operations.Remove(this);
                if (ReferenceEquals(currentScope.Value, this)) currentScope.Value = parent;
                if (Mode != DisplayMode.Delayed || Elapsed(Stopwatch.GetTimestamp(), Started) >= Delay) monitor?.Wake();
            }
        }

        private static double Elapsed(long now, long start) => (now - start) * 1000d / Stopwatch.Frequency;

        private static bool PastDelay(long now, long start, ref int nextCheck)
        {
            double remaining = Delay - Elapsed(now, start);
            if (remaining < 0) return true;
            nextCheck = Math.Min(nextCheck, (int)remaining + 1);
            return false;
        }

        public static IDisposable StartMonitoring()
        {
            var current = new Monitor();
            monitor = current;
            current.Start();
            return current;
        }

        // One outstanding posted message detects uninstrumented synchronous work. Idle checks
        // never wait on the application thread or dispatch input on its behalf.
        private sealed class Monitor : NativeWindow, IDisposable
        {
            internal readonly uint UiThread = GetCurrentThreadId();
            private readonly IntPtr probe;
            private IntPtr indicator;
            private int pending;
            private long posted;
            private volatile bool stopping;

            internal Monitor()
            {
                CreateHandle(new CreateParams { Parent = new IntPtr(-3) }); // HWND_MESSAGE
                probe = Handle;
            }

            internal void Start()
            {
                var thread = new Thread(() =>
                {
                    try
                    {
                        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException, true);
                        Run();
                    }
                    catch (Exception error) { Trace.TraceError("Progress display: {0}", error); }
                }) { IsBackground = true, Name = "PetroX progress" };
                thread.SetApartmentState(ApartmentState.STA);
                thread.Start();
            }

            internal void Wake()
            {
                var window = Interlocked.CompareExchange(ref indicator, IntPtr.Zero, IntPtr.Zero);
                if (window != IntPtr.Zero) PostMessage(window, WakeMessage, IntPtr.Zero, IntPtr.Zero);
            }

            protected override void WndProc(ref Message m)
            {
                if (m.Msg == WakeMessage) { Volatile.Write(ref pending, 0); return; }
                base.WndProc(ref m);
            }

            private void Run()
            {
                using var window = new ProgressWindow();
                using var timer = new System.Windows.Forms.Timer { Interval = 250 };
                IntPtr displayedOwner = IntPtr.Zero;
                bool dismissedProbe = false;
                void HideProgress(object sender, EventArgs args)
                {
                    lock (gate)
                        foreach (var op in operations)
                            if ((op.Mode == DisplayMode.Delayed || op.Mode == DisplayMode.Immediate) &&
                                op.IsVisibleOn(displayedOwner)) op.Dismissed = true;
                    dismissedProbe = Volatile.Read(ref pending) != 0;
                    window.Dismiss();
                }
                void Update(object sender, EventArgs args)
                {
                    if (stopping) { Application.ExitThread(); return; }
                    IntPtr foreground = GetForegroundWindow();
                    var now = Stopwatch.GetTimestamp();
                    string message = null;
                    double fraction = -1;
                    int nextCheck = 250;
                    if (foreground != IntPtr.Zero && GetWindowThreadProcessId(foreground, out _) == UiThread && !IsIconic(foreground))
                    {
                        bool tracked = false;
                        lock (gate)
                        {
                            foreach (var op in operations)
                            {
                                if (!op.IsVisibleOn(foreground)) continue;
                                tracked = true;
                                if (op.Mode == DisplayMode.Embedded) { message = null; break; }
                                if (op.Mode == DisplayMode.Immediate && op.IsDismissed) continue;
                                if (op.Mode == DisplayMode.Delayed && (op.IsDismissed || !PastDelay(now, op.Started, ref nextCheck))) continue;
                                message = op.Message;
                                fraction = op.Fraction;
                                if (op.Mode == DisplayMode.Preparing) break;
                            }
                        }
                        // Only infer a stall when no scoped task owns progress for this window.
                        if (tracked) posted = now;
                        else if (Volatile.Read(ref pending) == 0)
                        {
                            dismissedProbe = false;
                            if (Elapsed(now, posted) >= 250)
                            {
                                posted = now;
                                Volatile.Write(ref pending, 1);
                                if (!PostMessage(probe, WakeMessage, IntPtr.Zero, IntPtr.Zero)) Volatile.Write(ref pending, 0);
                            }
                        }
                        else if (!dismissedProbe && PastDelay(now, posted, ref nextCheck)) message = Working;
                    }
                    else if (Volatile.Read(ref pending) == 0) posted = now;

                    if (message == null)
                    {
                        window.Dismiss();
                        timer.Interval = nextCheck;
                    }
                    else if (GetWindowRect(foreground, out RectangleEdges edges))
                    {
                        displayedOwner = foreground;
                        window.Present(message, fraction, foreground, Rectangle.FromLTRB(edges.Left, edges.Top, edges.Right, edges.Bottom));
                        timer.Interval = 40;
                    }
                }
                try
                {
                    window.CloseRequested += HideProgress;
                    window.UpdateRequested += Update;
                    timer.Tick += Update;
                    Interlocked.Exchange(ref indicator, window.Handle);
                    timer.Start();
                    if (!stopping) Application.Run();
                }
                finally { Interlocked.Exchange(ref indicator, IntPtr.Zero); }
            }

            public void Dispose()
            {
                stopping = true;
                monitor = null;
                lock (gate) operations.Clear();
                Wake();
                DestroyHandle();
            }
        }

        internal static bool IsWakeMessage(int message) => message == WakeMessage;
        [StructLayout(LayoutKind.Sequential)]
        private struct RectangleEdges { internal int Left, Top, Right, Bottom; }
        [DllImport("kernel32.dll")] private static extern uint GetCurrentThreadId();
        [DllImport("user32.dll")] private static extern IntPtr GetActiveWindow();
        [DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] private static extern IntPtr GetAncestor(IntPtr window, uint flags);
        [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr window, out uint process);
        [DllImport("user32.dll")] private static extern bool GetWindowRect(IntPtr window, out RectangleEdges rect);
        [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr window);
        [DllImport("user32.dll")] private static extern bool IsIconic(IntPtr window);
        [DllImport("user32.dll")] private static extern bool PostMessage(IntPtr window, int message, IntPtr wParam, IntPtr lParam);
    }
}
