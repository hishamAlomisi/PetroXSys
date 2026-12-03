using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace Station_System.PL
{
    /// <summary>One short-lived clock for all monetary cards, preserving exact decimal targets.</summary>
    public sealed class DashboardNumberAnimator : IDisposable
    {
        private readonly Timer timer = new Timer { Interval = 33 };
        private readonly Stopwatch clock = new Stopwatch();
        private readonly Action changed;
        private readonly decimal?[] displayed = new decimal?[8];
        private readonly decimal?[] starts = new decimal?[8];
        private readonly decimal?[] targets = new decimal?[8];
        public bool IsAnimating { get { return timer.Enabled; } }
        public decimal?[] Values { get { return (decimal?[])displayed.Clone(); } }
        public decimal? GetValue(int index) { return displayed[index]; }

        public DashboardNumberAnimator(Action onChanged)
        {
            changed = onChanged;
            timer.Tick += Tick;
        }

        public void SetTargets(DashboardMetric[] metrics, bool animate)
        {
            bool different = false;
            var nextValues = new decimal?[8];
            for (int i = 0; i < targets.Length; i++)
            {
                decimal? next = metrics != null && metrics.Length > i && metrics[i] != null ? metrics[i].Value : null;
                different |= targets[i] != next;
                nextValues[i] = next;
            }
            if (!different) return;
            for (int i = 0; i < targets.Length; i++)
            {
                starts[i] = displayed[i].HasValue ? displayed[i] : nextValues[i].HasValue ? (decimal?)0m : null;
                targets[i] = nextValues[i];
            }
            if (!animate) { Complete(); return; }
            clock.Restart();
            timer.Start();
            Tick(this, EventArgs.Empty);
        }

        private void Tick(object sender, EventArgs e)
        {
            double elapsed = clock.Elapsed.TotalMilliseconds / 450d;
            if (elapsed >= 1d) { Complete(); return; }
            decimal t = (decimal)Math.Max(0d, elapsed);
            decimal eased = 1m - (1m - t) * (1m - t) * (1m - t);
            for (int i = 0; i < displayed.Length; i++)
            {
                if (!targets[i].HasValue) { displayed[i] = null; continue; }
                decimal start = starts[i] ?? 0m, end = targets[i].Value;
                // The weighted expression also handles MinValue -> MaxValue without an overflowing delta.
                try { displayed[i] = start * (1m - eased) + end * eased; }
                catch (OverflowException) { displayed[i] = end; }
            }
            if (changed != null) changed();
        }

        public void Complete()
        {
            timer.Stop();
            clock.Stop();
            Array.Copy(targets, displayed, targets.Length);
            if (changed != null) changed();
        }

        public void Dispose() { timer.Stop(); timer.Dispose(); clock.Stop(); }
    }
}
