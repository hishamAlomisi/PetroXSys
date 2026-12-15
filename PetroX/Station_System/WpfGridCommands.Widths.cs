using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Markup;
using System.Windows.Media;
using dataAcess.Presentation;

namespace Station_System
{
    internal sealed partial class WpfGridCommands
    {
        private static T StyleValue<T>(Style style, DependencyProperty property, T fallback)
        {
            for (; style != null; style = style.BasedOn)
                for (int i = style.Setters.Count - 1; i >= 0; i--)
                    if (style.Setters[i] is Setter setter && setter.Property == property && setter.Value is T value)
                        return value;
            return fallback;
        }

        private sealed class CellTextWidth
        {
            internal readonly XmlLanguage Language;
            internal readonly CultureInfo Culture;
            internal readonly FlowDirection Direction;
            internal readonly double Chrome;
            private readonly Typeface normal, summary;
            private readonly double fontSize, dpi;
            private readonly TextFormattingMode mode;
            internal double FontSize => fontSize;
            internal TextFormattingMode FormattingMode => mode;

            internal CellTextWidth(DataGrid grid, Style cell, Style element, DataGridTextColumn column = null)
            {
                T Value<T>(DependencyProperty property, T fallback)
                {
                    if (column != null && column.ReadLocalValue(property) != DependencyProperty.UnsetValue && column.GetValue(property) is T value)
                        return value;
                    return StyleValue(element, property, StyleValue(cell, property, fallback));
                }
                var family = Value(TextBlock.FontFamilyProperty, grid.FontFamily);
                var style = Value(TextBlock.FontStyleProperty, grid.FontStyle);
                var stretch = Value(TextBlock.FontStretchProperty, grid.FontStretch);
                normal = new Typeface(family, style, Value(TextBlock.FontWeightProperty, grid.FontWeight), stretch);
                summary = new Typeface(family, style, Value(TextBlock.FontWeightProperty, FontWeights.SemiBold), stretch);
                fontSize = Value(TextBlock.FontSizeProperty, grid.FontSize);
                Language = Value(FrameworkElement.LanguageProperty, grid.Language);
                Culture = Language.GetSpecificCulture();
                Direction = Value(FrameworkElement.FlowDirectionProperty, grid.FlowDirection);
                mode = Value(TextOptions.TextFormattingModeProperty, TextOptions.GetTextFormattingMode(grid));
                dpi = VisualTreeHelper.GetDpi(grid).PixelsPerDip;
                var cellPadding = StyleValue(cell, Control.PaddingProperty, default(Thickness));
                var textPadding = StyleValue(element, TextBlock.PaddingProperty, default(Thickness));
                var margin = StyleValue(element, FrameworkElement.MarginProperty, default(Thickness));
                // The record cell template adds a vertical rule to its padding.
                Chrome = cellPadding.Left + cellPadding.Right + textPadding.Left + textPadding.Right + margin.Left + margin.Right + 2;
            }

            internal bool Matches(CellTextWidth other) => normal.Equals(other.normal) && summary.Equals(other.summary) &&
                fontSize == other.fontSize && Culture.Equals(other.Culture) && Direction == other.Direction && mode == other.mode && dpi == other.dpi;

            internal double Measure(string display, bool emphasized)
            {
                if (string.IsNullOrEmpty(display)) return 0;
                var text = new FormattedText(display, Culture, Direction, emphasized ? summary : normal, fontSize, Brushes.Black, null, mode, dpi);
                return text.WidthIncludingTrailingWhitespace - Math.Min(0, text.OverhangLeading) - Math.Min(0, text.OverhangTrailing);
            }

            internal Typeface TypefaceFor(bool emphasized) => emphasized ? summary : normal;
        }

        private double HeaderWidth(DataGridColumn column)
        {
            var style = column.HeaderStyle ?? grid.ColumnHeaderStyle;
            var header = new DataGridColumnHeader
            {
                Style = style,
                Content = Convert.ToString(column.Header),
                ContentTemplate = column.HeaderTemplate,
                ContentTemplateSelector = column.HeaderTemplateSelector,
                ContentStringFormat = column.HeaderStringFormat,
                FontFamily = StyleValue(style, Control.FontFamilyProperty, grid.FontFamily),
                FontSize = StyleValue(style, Control.FontSizeProperty, grid.FontSize),
                FontWeight = StyleValue(style, Control.FontWeightProperty, grid.FontWeight),
                FontStyle = StyleValue(style, Control.FontStyleProperty, grid.FontStyle),
                FontStretch = StyleValue(style, Control.FontStretchProperty, grid.FontStretch),
                FlowDirection = StyleValue(style, FrameworkElement.FlowDirectionProperty, grid.FlowDirection),
                Language = StyleValue(style, FrameworkElement.LanguageProperty, grid.Language),
                UseLayoutRounding = grid.UseLayoutRounding,
                MinWidth = 0
            };
            TextOptions.SetTextFormattingMode(header, TextOptions.GetTextFormattingMode(grid));
            header.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            return Math.Max(2, Math.Ceiling(header.DesiredSize.Width) + 2);
        }

        private void FitColumn(DataGridTextColumn column)
        {
            var metrics = new CellTextWidth(grid, column.CellStyle, column.ElementStyle, column);
            var field = PathOf(column)?.Trim('[', ']');
            var cached = statementWidths != null && grid.ItemsSource is DataView view ? WidthsFor(view.Table) : null;
            if (field == null || cached == null || !cached.Metrics.Matches(metrics) || !cached.Widths.TryGetValue(field, out double content))
            {
                content = BoundContentWidth(column, metrics);
                if (field != null && cached != null && cached.Metrics.Matches(metrics)) cached.Widths[field] = content;
            }

            if (statementWidths != null)
                content = Math.Max(content, BoundContentWidth(column, metrics, summariesOnly: true));

            double minimum = HeaderWidth(column);
            double width = Math.Ceiling(Math.Max(minimum, content + metrics.Chrome + 6));
            if (column.Width.IsAbsolute && column.Width.Value == width && column.MinWidth == minimum && column.MaxWidth == width && !column.CanUserResize) return;
            if (column.MaxWidth < width) column.MaxWidth = double.PositiveInfinity;
            column.MinWidth = minimum;
            column.Width = new DataGridLength(width);
            column.MaxWidth = width;
            column.CanUserResize = false;
        }

        private double BoundContentWidth(DataGridTextColumn column, CellTextWidth metrics, bool summariesOnly = false)
        {
            if (column.Binding == null) return 0;
            // Use the column binding itself so converters, formats, and fallback values match the rendered text.
            var probe = new TextBlock { Language = metrics.Language, FlowDirection = metrics.Direction };
            probe.Style = column.ElementStyle;
            probe.TextWrapping = TextWrapping.NoWrap;
            probe.TextTrimming = TextTrimming.None;
            probe.FontSize = metrics.FontSize;
            TextOptions.SetTextFormattingMode(probe, metrics.FormattingMode);
            BindingExpressionBase expression = null;
            double width = 0;
            var seen = new HashSet<(string, bool)>();
            foreach (object item in grid.Items)
            {
                if (item == CollectionView.NewItemPlaceholder) continue;
                bool emphasized = statementWidths != null && item is DataRowView row && GridSummaryRows.Contains(row.Row);
                if (summariesOnly && !emphasized) continue;
                probe.DataContext = item;
                expression = expression ?? BindingOperations.SetBinding(probe, TextBlock.TextProperty, column.Binding);
                if (!seen.Add((probe.Text, emphasized))) continue;
                var typeface = metrics.TypefaceFor(emphasized);
                probe.FontFamily = typeface.FontFamily;
                probe.FontStyle = typeface.Style;
                probe.FontWeight = typeface.Weight;
                probe.FontStretch = typeface.Stretch;
                probe.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                width = Math.Max(width, Math.Max(probe.DesiredSize.Width, metrics.Measure(probe.Text, emphasized)));
            }
            return width;
        }
    }
}
