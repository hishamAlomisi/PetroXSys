using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using dataAcess.Presentation;

namespace Station_System
{
    internal sealed partial class WpfGridCommands
    {
        private readonly ConditionalWeakTable<DataTable, StatementWidths> statementWidths;

        private sealed class StatementWidths
        {
            internal readonly CellTextWidth Metrics;
            private readonly int decimalPlaces;
            internal readonly Dictionary<string, double> Widths = new Dictionary<string, double>();
            internal readonly Dictionary<string, bool> CanWrap = new Dictionary<string, bool>();

            internal StatementWidths(CellTextWidth metrics)
            {
                Metrics = metrics;
                decimalPlaces = dataAcess.DisplayNumbers.Places;
            }

            internal bool Matches(CellTextWidth metrics) => Metrics.Matches(metrics) && decimalPlaces == dataAcess.DisplayNumbers.Places;
        }

        private StatementWidths WidthsFor(DataTable table)
        {
            var metrics = new CellTextWidth(grid, grid.CellStyle, grid.TryFindResource("CellText") as Style);
            if (statementWidths.TryGetValue(table, out var previous) && previous.Matches(metrics)) return previous;
            var measured = new StatementWidths(metrics);
            statementWidths.Remove(table);
            statementWidths.Add(table, measured);
            return measured;
        }

        private async Task MeasureStatementAsync(DataColumn[] columns, CancellationToken token)
        {
            if (columns.Length == 0) return;
            var table = columns[0].Table;
            var snapshot = WidthsFor(table);
            var metrics = snapshot.Metrics;
            bool AutomaticWidth(DataColumn column)
            {
                string key = "[" + column.ColumnName + "]";
                var choice = ChoiceFor(key);
                return choice?.AutoSize ?? (choice?.Wrap != true &&
                    GridTextPresentation.Automatic(column.DataType, key, column.ColumnName, true));
            }
            var automatic = columns.Where(AutomaticWidth).ToArray();
            var wrapped = columns.Where(c => ChoiceFor("[" + c.ColumnName + "]")?.Wrap ?? c.ColumnName == "البيان").ToArray();

            // The incoming table is owned by the refresh until binding. Build its DataView index
            // and measure distinct displayed values without touching the live grid or its rows.
            var measured = await Task.Run(() =>
            {
                var widths = new Dictionary<string, double>();
                var canWrap = new Dictionary<string, bool>();
                var rows = new List<(DataRow Row, bool Emphasized)>(table.Rows.Count);
                foreach (DataRowView item in table.DefaultView)
                {
                    token.ThrowIfCancellationRequested();
                    rows.Add((item.Row, GridSummaryRows.Contains(item.Row)));
                }
                foreach (var column in wrapped)
                    canWrap[column.ColumnName] = GridTextPresentation.TextColumn(column.DataType,
                        rows.Where(item => !item.Emphasized).Select(item => item.Row[column]));
                foreach (var column in automatic)
                {
                    var seen = new HashSet<(object Value, bool Emphasized)>();
                    var converter = AmountDisplayConverter.ForDataColumn(column.ColumnName);
                    double widest = 0;
                    foreach (var item in rows)
                    {
                        token.ThrowIfCancellationRequested();
                        object value = item.Row[column];
                        if (value == DBNull.Value || !seen.Add((value, item.Emphasized))) continue;
                        object display = converter.Convert(value, typeof(string), null, metrics.Culture);
                        widest = Math.Max(widest, metrics.Measure(Convert.ToString(display, metrics.Culture), item.Emphasized));
                    }
                    widths.Add(column.ColumnName, widest);
                }
                return (Widths: widths, CanWrap: canWrap);
            }, token);
            token.ThrowIfCancellationRequested();
            foreach (var pair in measured.Widths) snapshot.Widths[pair.Key] = pair.Value;
            foreach (var pair in measured.CanWrap) snapshot.CanWrap[pair.Key] = pair.Value;
        }
    }
}
