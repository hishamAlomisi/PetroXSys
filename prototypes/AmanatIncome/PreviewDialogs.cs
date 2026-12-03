using System;
using System.Globalization;
using System.Printing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Media;

namespace PetroX.AmanatPreview
{
    internal static class PreviewDialogs
    {
        private static readonly Brush Navy = new SolidColorBrush(Color.FromRgb(13, 40, 78));
        private static readonly Brush Blue = new SolidColorBrush(Color.FromRgb(227, 238, 253));

        private static Window Dialog(PreviewWindow owner, string title, int width, int height) => new Window
        {
            Owner = owner, Title = title, Width = Math.Min(width, SystemParameters.WorkArea.Width),
            Height = Math.Min(height, SystemParameters.WorkArea.Height), WindowStartupLocation = WindowStartupLocation.CenterOwner,
            FlowDirection = FlowDirection.RightToLeft, FontFamily = owner.FontFamily, Foreground = Navy,
            Background = new SolidColorBrush(Color.FromRgb(241, 246, 254)), ShowInTaskbar = false
        };

        private static Button Button(PreviewWindow owner, string caption, string theme, string icon)
        {
            return new Button
            {
                Style = (Style)owner.FindResource("Action"), Content = caption, Tag = owner.FindResource(icon + "Icon"),
                Background = (Brush)owner.FindResource(theme + "Fill"), Foreground = Navy,
                BorderBrush = new SolidColorBrush(Color.FromRgb(167, 190, 218)), Width = 112, Height = 34
            };
        }

        public static bool ConfirmDelete(PreviewWindow owner, IncomeRecord record)
        {
            var dialog = Dialog(owner, "حذف سجل أمانات", 405, 190);
            dialog.ResizeMode = ResizeMode.NoResize;
            var panel = new StackPanel { Margin = new Thickness(20, 14, 20, 12) };
            panel.Children.Add(new TextBlock { Text = "حذف السجل رقم " + record.Id + "؟", FontWeight = FontWeights.Bold, FontSize = 17 });
            panel.Children.Add(new TextBlock { Text = record.Account + "  ·  " + record.QuantityText + " لتر", Margin = new Thickness(0, 5, 0, 15) });
            var actions = new StackPanel { Orientation = Orientation.Horizontal };
            var remove = Button(owner, "حذف", "Remove", "Remove");
            remove.Click += (s, e) => dialog.DialogResult = true;
            var cancel = Button(owner, "إلغاء", "Edit", "Exit");
            cancel.IsCancel = true;
            cancel.Click += (s, e) => dialog.DialogResult = false;
            actions.Children.Add(remove);
            actions.Children.Add(cancel);
            panel.Children.Add(actions);
            dialog.Content = panel;
            return dialog.ShowDialog() == true;
        }

        private static Paragraph Line(string text, double size, bool bold = false)
        {
            return new Paragraph(new Run(text))
            {
                Margin = new Thickness(0), FontSize = size, FontWeight = bold ? FontWeights.Bold : FontWeights.Normal
            };
        }

        private static FlowDocument Receipt(IncomeRecord record)
        {
            var doc = new FlowDocument
            {
                FlowDirection = FlowDirection.RightToLeft, FontFamily = new FontFamily("Segoe UI"), Foreground = Navy,
                Language = XmlLanguage.GetLanguage("ar-EG"), PagePadding = new Thickness(30), ColumnWidth = double.PositiveInfinity
            };
            doc.Blocks.Add(Line("PetroX", 18, true));
            doc.Blocks.Add(Line("سند استلام كمية أمانات", 24, true));
            var subtitle = Line("سند تجريبي رقم " + record.Id.ToString(CultureInfo.InvariantCulture), 13);
            subtitle.Margin = new Thickness(0, 5, 0, 16);
            doc.Blocks.Add(subtitle);
            var table = new Table { CellSpacing = 0 };
            table.Columns.Add(new TableColumn { Width = new GridLength(112) });
            table.Columns.Add(new TableColumn());
            var rows = new TableRowGroup();
            table.RowGroups.Add(rows);
            string[,] fields = { { "التاريخ", record.DateText }, { "حساب الأمانات", record.Account }, { "المادة", record.Material },
                { "الكمية باللتر", record.QuantityText }, { "نسبة الفائدة ٪", record.PercentText }, { "ملاحظات", record.Note },
                { "المستخدم", record.User }, { "وقت الإدخال", record.TimeText } };
            for (int i = 0; i < fields.GetLength(0); i++)
            {
                var row = new TableRow();
                rows.Rows.Add(row);
                for (int j = 0; j < 2; j++)
                    row.Cells.Add(new TableCell(Line(fields[i, j], 14, j == 0))
                    {
                        Background = j == 0 ? Blue : Brushes.White, Padding = new Thickness(8, 6, 8, 6),
                        BorderBrush = Blue, BorderThickness = new Thickness(0, 0, 0, 1)
                    });
            }
            doc.Blocks.Add(table);
            return doc;
        }

        public static void ShowReceipt(PreviewWindow owner, IncomeRecord record)
        {
            var dialog = Dialog(owner, "معاينة سند الأمانات", 570, 610);
            dialog.MinWidth = 360;
            dialog.MinHeight = 300;
            var layout = new DockPanel { Margin = new Thickness(14) };
            var actions = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 10, 0, 0) };
            DockPanel.SetDock(actions, Dock.Bottom);
            layout.Children.Add(actions);
            var print = Button(owner, "طباعة", "Print", "Print");
            print.Click += (s, e) =>
            {
                try
                {
                    var printer = new PrintDialog();
                    if (printer.ShowDialog() == true)
                    {
                        var printable = Receipt(record);
                        printable.PageWidth = printer.PrintableAreaWidth;
                        printable.PageHeight = printer.PrintableAreaHeight;
                        printer.PrintDocument(((IDocumentPaginatorSource)printable).DocumentPaginator, dialog.Title);
                    }
                }
                catch (PrintSystemException)
                {
                    MessageBox.Show(dialog, "تعذّر الوصول إلى الطابعة. تحقق من إعداداتها ثم أعد المحاولة.", "طباعة السند", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            };
            var close = Button(owner, "إغلاق", "Exit", "Exit");
            close.IsCancel = true;
            close.Click += (s, e) => dialog.Close();
            actions.Children.Add(print);
            actions.Children.Add(close);
            layout.Children.Add(new FlowDocumentScrollViewer
            {
                Document = Receipt(record), Background = Brushes.White, VerticalScrollBarVisibility = ScrollBarVisibility.Auto
            });
            dialog.Content = layout;
            dialog.ShowDialog();
        }
    }
}
