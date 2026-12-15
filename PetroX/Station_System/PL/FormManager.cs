using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using dataAcess;
using dataAcess.Presentation;
using special_layout;

namespace Station_System.PL
{
    internal sealed class FormManager : IDisposable
    {
        private sealed class CachedTab
        {
            internal readonly dataAcess.BaseForm Form;
            internal readonly DateTime PreparedOn = DateTime.Today;
            internal bool Opened;
            internal CancellationTokenSource Refresh;

            internal CachedTab(dataAcess.BaseForm form) => Form = form;

            internal void CancelRefresh()
            {
                var refresh = Refresh;
                Refresh = null;
                refresh?.Cancel();
            }
        }

        private readonly Form owner;
        private readonly CustomTabControl tabs;
        private readonly int uiThread = Thread.CurrentThread.ManagedThreadId;
        // Use the original tab identity. Another caption for the same form can still open its own instance.
        private readonly Dictionary<(string Caption, Type Type), ToolStripItem> registered =
            new Dictionary<(string, Type), ToolStripItem>();
        private readonly Dictionary<(string Caption, Type Type), CachedTab> cached =
            new Dictionary<(string, Type), CachedTab>();
        private readonly HashSet<(string Caption, Type Type)> opening = new HashSet<(string, Type)>();
        private CancellationTokenSource preloadCancellation;
        private readonly HashSet<(string Caption, Type Type)> replacements = new HashSet<(string, Type)>();
        private bool preloadQueued;
        private bool disposed;

        internal FormManager(Form owner, CustomTabControl tabs)
        {
            this.owner = owner;
            this.tabs = tabs;
        }

        internal void Register(Type type, ToolStripItem item) => registered.Add((item.Text, type), item);

        internal void Open(string caption, Type type)
        {
            VerifyUiThread();
            if (disposed) return;
            if (!BranchPermissions.CheckOpen(BranchPermissions.Route(type.Name, caption))) return;
            var key = (caption, type);
            if (tabs.SelectFormTab(caption, type))
            {
                if (cached.TryGetValue(key, out var active)) active.Form.Activate();
                return;
            }
            if (!opening.Add(key)) return;
            using var progress = OperationProgress.Begin(owner, "جاري فتح شاشة " + caption + " ...");
            Form form = null;
            var displayTiming = FormOpeningTiming.Start();
            try
            {
                CachedTab entry = registered.ContainsKey(key) ? GetOrCreate(key) : null;
                bool reopening = entry?.Opened == true;
                string stage = type.Name + (reopening ? " reopen" : " first open");
                using (FormOpeningTiming.Measure(stage))
                {
                    form = entry?.Form ?? Construct(type);
                    entry?.Form.InitializePreparedTab();
                    using (FormOpeningTiming.Measure(type.Name + " prepare tab"))
                    {
                        form.WindowState = FormWindowState.Normal;
                        form.AccessibleName = caption;
                        BranchRecordScreen.MarkHosted(form);
                        PetroXDisplay.Apply(form);
                        entry?.Form.PrepareManagedOpen(reopening);
                    }

                    using (FormOpeningTiming.Measure(type.Name + " attach and show"))
                    {
                        if (entry?.Form.ReuseManagedTab != true) tabs.addNewTab(owner, caption, form);
                        else tabs.AddReusableFormTab(owner, caption, form, () => ReleaseHiddenTab(entry));
                    }
                }
                if (displayTiming != null && !form.IsDisposed && form.IsHandleCreated)
                    form.BeginInvoke(new MethodInvoker(() => FormOpeningTiming.Record(stage + " display dispatch", displayTiming)));
                if (entry != null && !form.IsDisposed && form.Parent != null)
                {
                    entry.Opened = true;
                    if (entry.Form.ReuseManagedTab)
                    {
                        entry.Refresh = new CancellationTokenSource();
                        _ = RefreshOpenTabAsync(entry, reopening, entry.Refresh);
                    }
                }
            }
            catch
            {
                form?.Dispose();
                throw;
            }
            finally { opening.Remove(key); }
        }

        private static Form Construct(Type type)
        {
            using var timing = FormOpeningTiming.Measure(type.Name + " construct");
            return (Form)Activator.CreateInstance(type);
        }

        private CachedTab GetOrCreate((string Caption, Type Type) key)
        {
            if (cached.TryGetValue(key, out CachedTab current) && !current.Form.IsDisposed)
            {
                if (current.Opened || current.PreparedOn == DateTime.Today) return current;
                // An unopened page may contain today's default document date.
                current.Form.Dispose();
            }
            using var timing = FormOpeningTiming.Measure(key.Type.Name + " prepare controls");
            var entry = new CachedTab(dataAcess.BaseForm.PrepareTab(key.Type));
            cached[key] = entry;
            entry.Form.Disposed += (sender, args) =>
            {
                entry.CancelRefresh();
                if (cached.TryGetValue(key, out var stored) && ReferenceEquals(entry, stored)) cached.Remove(key);
                if (entry.Opened && !disposed && !owner.Disposing && replacements.Add(key) && replacements.Count == 1)
                    Application.Idle += PrepareReplacement;
            };
            return entry;
        }

        private static async Task RefreshOpenTabAsync(CachedTab entry, bool reopening, CancellationTokenSource refresh)
        {
            try
            {
                using var progress = OperationProgress.Begin(entry.Form);
                using var timing = FormOpeningTiming.Measure(entry.Form.GetType().Name + " after open data");
                await entry.Form.RefreshManagedOpenAsync(reopening, refresh.Token);
            }
            catch (OperationCanceledException) when (refresh.IsCancellationRequested)
            {
            }
            catch (Exception error)
            {
                Trace.TraceError("Error refreshing {0}: {1}", entry.Form.GetType().Name, error);
                if (!refresh.IsCancellationRequested && !entry.Form.IsDisposed) msg.errorMsg(error.Message);
            }
            finally
            {
                if (ReferenceEquals(entry.Refresh, refresh)) entry.Refresh = null;
                refresh.Dispose();
            }
        }

        private static void ReleaseHiddenTab(CachedTab entry)
        {
            try
            {
                entry.CancelRefresh();
                BranchRecordScreen.ResetTabBranches(entry.Form);
                EntryFieldPins.ReleaseForTabClose(entry.Form);
                entry.Form.CancelReport();
                entry.Form.ReleaseManagedData();
            }
            catch (Exception error)
            {
                Trace.TraceError("Error clearing {0}: {1}", entry.Form.GetType().Name, error);
                entry.Form.Dispose();
            }
        }

        internal void QueuePreload()
        {
            VerifyUiThread();
            if (preloadQueued || disposed) return;
            preloadQueued = true;
            Application.Idle += PreloadAfterShellPaint;
        }

        private async void PreloadAfterShellPaint(object sender, EventArgs args)
        {
            Application.Idle -= PreloadAfterShellPaint;
            if (disposed || owner.IsDisposed || !owner.Visible) return;
            FormOpeningTiming.Record("Process entry to main shell idle (includes login)", Program.StartupTiming);
            var batch = registered.Where(item => CanOpen(item.Value, item.Key.Type)).Select(item => item.Key).ToArray();
            if (batch.Length == 0) return;
            using var cancellation = new CancellationTokenSource();
            using var progress = OperationProgress.Preparing(owner, batch[0].Caption);
            preloadCancellation = cancellation;
            try
            {
                using var timing = FormOpeningTiming.Measure("Form preloading total");
                int completed = 0;
                foreach (var key in batch)
                {
                    if (cancellation.IsCancellationRequested) break;
                    progress?.Screen(key.Caption, completed, batch.Length);
                    // Let input, painting and higher-priority dispatcher work run between forms.
                    await System.Windows.Threading.Dispatcher.Yield(System.Windows.Threading.DispatcherPriority.Background);
                    if (cancellation.IsCancellationRequested) break;
                    if (TryPrepare(key)) completed++;
                }
                if (completed == batch.Length) progress?.Screen(batch[batch.Length - 1].Caption, completed, batch.Length);
            }
            finally { preloadCancellation = null; }
        }

        private bool TryPrepare((string Caption, Type Type) key)
        {
            try
            {
                GetOrCreate(key);
                return true;
            }
            catch (Exception error)
            {
                Trace.TraceError("Could not preload {0}: {1}", key.Type.Name, error);
                return false;
            }
        }

        // Screens without a reset contract keep their normal closing and disposal semantics.
        // Prepare a fresh control tree for the next opening once the previous tab closes.
        private void PrepareReplacement(object sender, EventArgs args)
        {
            Application.Idle -= PrepareReplacement;
            if (disposed) return;
            var queued = replacements.ToArray();
            replacements.Clear();
            foreach (var key in queued)
                if (!owner.Disposing && CanOpen(registered[key], key.Type)) TryPrepare(key);
        }

        private bool CanOpen(ToolStripItem item, Type type)
        {
            if (!BranchPermissions.CanOpen(BranchPermissions.Route(type.Name, item.Text))) return false;
            for (; item != null; item = item.OwnerItem)
                if (!item.Available || !item.Enabled)
                    return false;
            return true;
        }

        private void VerifyUiThread()
        {
            if (uiThread != Thread.CurrentThread.ManagedThreadId)
                throw new InvalidOperationException("FormManager must be called from the tab host's UI thread.");
        }

        public void Dispose()
        {
            VerifyUiThread();
            if (disposed) return;
            disposed = true;
            Application.Idle -= PreloadAfterShellPaint;
            preloadCancellation?.Cancel();
            Application.Idle -= PrepareReplacement;
            replacements.Clear();
            foreach (var entry in cached.Values.ToArray())
            {
                entry.CancelRefresh();
                entry.Form.Dispose();
            }
            cached.Clear();
        }
    }
}
