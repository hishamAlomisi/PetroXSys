using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace PetroX.AmanatPreview
{
    public sealed class IncomeRecord
    {
        public int Id { get; set; }
        public string Account { get; set; }
        public string Material { get; set; }
        public decimal Quantity { get; set; }
        public decimal Percent { get; set; }
        public DateTime Date { get; set; }
        public string Note { get; set; }
        public string User { get; set; }
        public DateTime Entered { get; set; }
        public string QuantityText => NumberBox.Format(Quantity);
        public string PercentText => NumberBox.Format(Percent);
        public string DateText => Date.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);
        public string TimeText => Entered.ToString("HH:mm", CultureInfo.InvariantCulture);
    }

    public partial class PreviewWindow : Window
    {
        private readonly ObservableCollection<IncomeRecord> records = new ObservableCollection<IncomeRecord>();
        private readonly ListCollectionView view;
        private int nextId = 1;

        public PreviewWindow()
        {
            InitializeComponent();
            Width = Math.Min(Width, SystemParameters.WorkArea.Width);
            Height = Math.Min(Height, SystemParameters.WorkArea.Height);
            Material.ItemsSource = new[] { "بنزين", "ديزل", "كيروسين" };
            Account.ItemsSource = new[] { "أمانات المحطة الشمالية", "أمانات المحطة الجنوبية", "أمانات المستودع" };
            FilterMode.ItemsSource = new[] { "عرض حسب تاريخ", "عرض كل السجلات" };
            FilterMode.SelectedIndex = 0;
            var today = DateTime.Today;
            Seed(today.AddDays(-1), 1, 0, 600.25m, 0, "توريد تجريبي", 15, 30);
            Seed(today, 0, 0, 600m, 0, "استلام صباحي", 8, 15);
            Seed(today, 1, 1, 50000.5m, 1.5m, "توريد دفعة ثانية", 9, 40);
            Seed(today, 2, 0, 600.8888m, 0, "استلام المستودع", 10, 05);
            view = new ListCollectionView(records) { Filter = MatchesDate };
            Ledger.IsSynchronizedWithCurrentItem = false;
            Ledger.ItemsSource = view;
            Paper.Grid = Ledger;
            Ledger.SizeChanged += (s, e) => Paper.InvalidateVisual();
            foreach (var col in Ledger.Columns)
            {
                System.ComponentModel.DependencyPropertyDescriptor.FromProperty(DataGridColumn.WidthProperty, typeof(DataGridColumn))
                    .AddValueChanged(col, ColumnWidthChanged);
            }
            Closed += (s, e) =>
            {
                foreach (var col in Ledger.Columns)
                    System.ComponentModel.DependencyPropertyDescriptor.FromProperty(DataGridColumn.WidthProperty, typeof(DataGridColumn))
                        .RemoveValueChanged(col, ColumnWidthChanged);
            };
            Quantity.TextChanged += (s, e) => UpdateInterest();
            Percent.TextChanged += (s, e) => UpdateInterest();
            FilterMode.SelectionChanged += (s, e) => ApplyFilter();
            FilterDate.ValueChanged += (s, e) => ApplyFilter();
            Ledger.SelectionChanged += (s, e) =>
            {
                if (Ledger.SelectedItem is IncomeRecord record)
                {
                    Material.SelectedItem = record.Material;
                    Account.SelectedItem = record.Account;
                    Quantity.SetNumber(record.Quantity);
                    Percent.SetNumber(record.Percent);
                    EntryDate.Value = record.Date;
                    Notes.Text = record.Note;
                    Feedback.Text = "";
                }
            };
            ResetEditors();
        }

        private void ColumnWidthChanged(object sender, EventArgs e) => Paper.InvalidateVisual();

        private void Seed(DateTime date, int account, int material, decimal quantity, decimal percent, string note, int hour, int minute)
        {
            records.Insert(0, new IncomeRecord
            {
                Id = nextId++, Date = date, Account = (string)Account.Items[account], Material = (string)Material.Items[material],
                Quantity = quantity, Percent = percent, Note = note, User = "مستخدم تجريبي", Entered = date.AddHours(hour).AddMinutes(minute)
            });
        }

        private bool MatchesDate(object item) => FilterMode.SelectedIndex == 1 || ((IncomeRecord)item).Date == FilterDate.Value;

        private void ApplyFilter()
        {
            view.Refresh();
            FilterDateBorder.Visibility = FilterMode.SelectedIndex == 0 ? Visibility.Visible : Visibility.Hidden;
            ResetEditors();
        }

        private void ResetEditors()
        {
            Ledger.SelectedItem = null;
            Material.SelectedIndex = 0;
            Account.SelectedIndex = -1;
            EntryDate.Value = FilterMode.SelectedIndex == 0 ? FilterDate.Value : DateTime.Today;
            Quantity.SetNumber(null);
            Percent.SetNumber(0m);
            Notes.Clear();
            Feedback.Text = "";
        }

        private void UpdateInterest()
        {
            Interest.Text = Quantity.TryNumber(out var quantity) && quantity > 0 && Percent.TryNumber(out var percent) && percent > 0 && percent <= 100
                ? "كمية الفائدة باللتر  " + NumberBox.Format(quantity * (percent / 100m)) : "";
        }

        private bool Alert(string message, Control field = null)
        {
            Feedback.Foreground = Brushes.Maroon;
            Feedback.Text = message;
            field?.Focus();
            return false;
        }

        private void Report(string message)
        {
            Feedback.Foreground = (Brush)FindResource("Ink");
            Feedback.Text = message;
        }

        private bool TryRead(out IncomeRecord record)
        {
            record = null;
            if (Material.SelectedIndex < 0) return Alert("اختر المادة.", Material);
            if (!Quantity.TryNumber(out var quantity) || quantity <= 0) return Alert("أدخل كمية باللتر أكبر من صفر.", Quantity);
            if (Account.SelectedIndex < 0) return Alert("اختر حساب الأمانات.", Account);
            decimal percent = 0;
            if (!string.IsNullOrWhiteSpace(Percent.Text) && (!Percent.TryNumber(out percent) || percent < 0 || percent > 100))
                return Alert("أدخل نسبة من 0 إلى 100.", Percent);
            record = new IncomeRecord
            {
                Account = (string)Account.SelectedItem, Material = (string)Material.SelectedItem,
                Quantity = quantity, Percent = percent, Note = Notes.Text.Trim(), Date = EntryDate.Value,
                Entered = DateTime.Now, User = "مستخدم تجريبي"
            };
            return true;
        }

        private void ShowSaved(IncomeRecord record, string message)
        {
            if (FilterMode.SelectedIndex == 0 && FilterDate.Value != record.Date) FilterDate.Value = record.Date;
            Ledger.SelectedItem = record;
            Ledger.ScrollIntoView(record);
            Report(message);
        }

        private void AddClick(object sender, RoutedEventArgs e)
        {
            if (!TryRead(out var record)) return;
            record.Id = nextId++;
            records.Insert(0, record);
            ShowSaved(record, "أُضيف السجل.");
        }

        private void EditClick(object sender, RoutedEventArgs e)
        {
            if (!(Ledger.SelectedItem is IncomeRecord original)) { Alert("اختر سجلًا من الجدول لتعديله."); return; }
            if (!TryRead(out var record)) return;
            record.Id = original.Id;
            record.Entered = original.Entered;
            records[records.IndexOf(original)] = record;
            ShowSaved(record, "حُفظ التعديل.");
        }

        private void RemoveClick(object sender, RoutedEventArgs e)
        {
            if (!(Ledger.SelectedItem is IncomeRecord record)) { Alert("اختر سجلًا من الجدول لحذفه."); return; }
            if (!PreviewDialogs.ConfirmDelete(this, record)) return;
            records.Remove(record);
            ResetEditors();
            Report("حُذف السجل.");
        }

        private void RefreshClick(object sender, RoutedEventArgs e)
        {
            view.Refresh();
            ResetEditors();
            Report("تم تحديث الجدول.");
        }

        private void PrintClick(object sender, RoutedEventArgs e)
        {
            if (!(Ledger.SelectedItem is IncomeRecord record)) { Alert("اختر سجلًا لمعاينة سنده."); return; }
            PreviewDialogs.ShowReceipt(this, record);
        }

        private void ExitClick(object sender, RoutedEventArgs e) => Close();
    }
}
