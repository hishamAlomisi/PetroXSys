using System;
using System.Data;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Shapes;
using Forms = System.Windows.Forms;

namespace dataAcess.Presentation
{
    public sealed class WpfAmountHint
    {
        private static readonly ConditionalWeakTable<NumberBox, WpfAmountHint> Attached = new ConditionalWeakTable<NumberBox, WpfAmountHint>();
        private readonly NumberBox editor;
        private readonly ComboBox currency;
        private readonly Popup popup;
        private readonly TextBlock caption;
        private readonly TextBlock number;
        private Forms.Form host;

        public static void Attach(NumberBox editor, ComboBox currency)
        {
            Attached.GetValue(editor, box => new WpfAmountHint(box, currency));
        }

        private WpfAmountHint(NumberBox editor, ComboBox currency)
        {
            this.editor = editor;
            this.currency = currency;
            var surface = new SolidColorBrush(Color.FromRgb(240, 240, 240));
            caption = new TextBlock
            {
                FontWeight = FontWeights.Bold,
                FlowDirection = FlowDirection.RightToLeft,
                TextWrapping = TextWrapping.Wrap
            };
            number = new TextBlock { FlowDirection = FlowDirection.LeftToRight, Margin = new Thickness(0, 12, 0, 2) };
            var text = new StackPanel();
            text.Children.Add(caption);
            text.Children.Add(number);

            var close = new Button
            {
                Content = "×",
                Focusable = false,
                IsTabStop = false,
                Width = 16,
                Height = 16,
                Padding = new Thickness(0),
                Margin = new Thickness(6, 0, 0, 0),
                VerticalAlignment = VerticalAlignment.Top,
                Background = surface
            };
            AutomationProperties.SetName(close, "إغلاق تفقيط المبلغ");

            var content = new DockPanel { LastChildFill = true };
            DockPanel.SetDock(close, Dock.Right);
            content.Children.Add(close);
            content.Children.Add(text);
            var frame = new Border
            {
                MinWidth = 250,
                MaxWidth = 380,
                Padding = new Thickness(6),
                Margin = new Thickness(0, 8, 0, 0),
                BorderBrush = Brushes.Black,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(6),
                Background = surface,
                Child = content
            };
            var pointer = new Polygon
            {
                Points = new PointCollection { new Point(0, 8), new Point(0, 0), new Point(9, 8) },
                Fill = surface,
                Stroke = Brushes.Black,
                Margin = new Thickness(32, 0, 0, 0),
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Top,
                IsHitTestVisible = false
            };
            var shape = new Grid();
            shape.Children.Add(frame);
            shape.Children.Add(pointer);
            popup = new Popup
            {
                PlacementTarget = editor,
                Placement = PlacementMode.Bottom,
                Focusable = false,
                StaysOpen = true,
                AllowsTransparency = true,
                FlowDirection = FlowDirection.LeftToRight,
                Child = shape
            };
            close.Click += (s, e) => Close();
            popup.Opened += (s, e) =>
            {
                var source = PresentationSource.FromVisual(editor) as HwndSource;
                if (source == null || PresentationSource.FromVisual(shape) == null) return;
                pointer.Visibility = shape.PointToScreen(new Point()).Y >= editor.PointToScreen(new Point()).Y
                    ? Visibility.Visible : Visibility.Hidden;
                host = Forms.Control.FromChildHandle(source.Handle)?.FindForm();
                if (host != null) host.Deactivate += OnHostDeactivate;
            };
            popup.Closed += (s, e) =>
            {
                if (host != null) host.Deactivate -= OnHostDeactivate;
                host = null;
            };

            editor.TextChanged += (s, e) => Refresh();
            if (currency != null) currency.SelectionChanged += (s, e) => { if (popup.IsOpen) Refresh(); };
            editor.LostKeyboardFocus += (s, e) => Close();
            editor.IsEnabledChanged += (s, e) => { if (!editor.IsEnabled) Close(); };
            editor.IsVisibleChanged += (s, e) => { if (!editor.IsVisible) Close(); };
            editor.Unloaded += (s, e) => Close();
            editor.PreviewKeyDown += (s, e) =>
            {
                if (e.Key != Key.Escape || !popup.IsOpen) return;
                Close();
                e.Handled = true;
            };
        }

        private string SelectedCurrency()
        {
            if (currency == null) return string.Empty;
            if (currency.SelectedItem is DataRowView row && row.Row.Table.Columns.Contains(currency.DisplayMemberPath))
                return Convert.ToString(row[currency.DisplayMemberPath]);
            if (currency.SelectedItem is ComboBoxItem item) return Convert.ToString(item.Content);
            if (currency.SelectedItem is string name) return name;
            return currency.SelectedIndex >= 0 ? currency.Text : "";
        }

        private void Refresh()
        {
            if (!editor.IsKeyboardFocused || !editor.IsVisible || !editor.IsEnabled || editor.IsReadOnly ||
                !editor.TryNumber(out decimal value) ||
                !AmountInWords.TryDescribe(value, SelectedCurrency(), out string words, out string formatted))
            {
                Close();
                return;
            }
            caption.Text = words;
            number.Text = formatted;
            popup.IsOpen = true;
        }

        private void OnHostDeactivate(object sender, EventArgs e) => Close();

        private void Close() => popup.IsOpen = false;
    }
}
