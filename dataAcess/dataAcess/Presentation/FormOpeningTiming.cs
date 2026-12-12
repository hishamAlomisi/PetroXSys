using System;
using System.Diagnostics;
using System.Globalization;

namespace dataAcess.Presentation
{
    public static class FormOpeningTiming
    {
        private static readonly bool enabled = Environment.GetEnvironmentVariable("PETROX_OPENING_TIMINGS") == "1";

        public static IDisposable Measure(string stage) => enabled ? new Measurement(stage) : null;
        public static Stopwatch Start() => enabled ? Stopwatch.StartNew() : null;

        public static void Record(string stage, Stopwatch watch)
        {
            if (watch != null) Write(stage, watch.Elapsed.TotalMilliseconds.ToString("F3", CultureInfo.InvariantCulture) + " ms");
        }

        public static void RecordMemory(string stage)
        {
            if (!enabled) return;
            using var process = Process.GetCurrentProcess();
            Write(stage, $"private bytes={process.PrivateMemorySize64}, working set bytes={process.WorkingSet64}");
        }

        private static void Write(string stage, string value)
        {
            string line = stage + "\t" + value;
            Trace.WriteLine(line);
            Console.WriteLine(line);
        }

        private sealed class Measurement : IDisposable
        {
            private readonly string stage;
            private readonly Stopwatch watch = Stopwatch.StartNew();

            internal Measurement(string stage) { this.stage = stage; }

            public void Dispose() => Write(stage, watch.Elapsed.TotalMilliseconds.ToString("F3", CultureInfo.InvariantCulture));
        }
    }
}
