using System;
using System.Diagnostics;
using System.Globalization;

namespace dataAcess.Presentation
{
    public static class FormOpeningTiming
    {
        private static readonly bool enabled = Environment.GetEnvironmentVariable("PETROX_OPENING_TIMINGS") == "1";

        public static IDisposable Measure(string stage) => enabled ? new Measurement(stage) : null;

        private sealed class Measurement : IDisposable
        {
            private readonly string stage;
            private readonly Stopwatch watch = Stopwatch.StartNew();

            internal Measurement(string stage) { this.stage = stage; }

            public void Dispose() => Console.WriteLine("{0}\t{1}", stage,
                watch.Elapsed.TotalMilliseconds.ToString("F3", CultureInfo.InvariantCulture));
        }
    }
}
