using System;
using System.Linq;

namespace dataAcess.Presentation
{
    public static class ActionColumns
    {
        public static double[][] Match(double[][] widths)
        {
            if (widths.Length != 2 || widths[0].Length != widths[1].Length) return widths;
            double[] columns = widths[0].Zip(widths[1], (first, second) => Math.Max(first, second)).ToArray();
            return new[] { columns, columns };
        }

        public static double Width(double[] buttons, double gap) => buttons.Sum() + Math.Max(0, buttons.Length - 1) * gap;

        public static double[] Distribute(double[] minimumWidths, double width, double gap, bool balance)
        {
            double extra = Math.Max(0, width - Width(minimumWidths, gap));
            if (!balance) return minimumWidths.Select(minimum => minimum + extra / minimumWidths.Length).ToArray();

            // Share the row equally where the captions fit, reserving more room for longer captions.
            double remaining = minimumWidths.Sum() + extra;
            int count = minimumWidths.Length;
            var widths = new double[count];
            foreach (int index in Enumerable.Range(0, count).OrderByDescending(index => minimumWidths[index]))
            {
                widths[index] = Math.Max(minimumWidths[index], remaining / count);
                remaining -= widths[index];
                count--;
            }
            return widths;
        }
    }
}
