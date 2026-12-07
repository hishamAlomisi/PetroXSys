using System;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Threading;
using Forms = System.Windows.Forms;

namespace dataAcess.Presentation
{
    internal sealed partial class VoucherControlBindings
    {
        private Forms.DataGridView nativeRecords;
        private bool updatingRecords, recordsQueued, clickedRecord;

        internal void Records(Forms.DataGridView source)
        {
            nativeRecords = source;
            var handle = source.Handle;
            State(source, page.Records);
            source.DataSourceChanged += (sender, args) => { OpeningRecords.Cancel(); BindRecords(); QueueColumns(); };
            source.DataBindingComplete += (sender, args) => { BindRecords(); QueueColumns(); };
            source.ColumnAdded += (sender, args) => QueueColumns();
            source.ColumnRemoved += (sender, args) => QueueColumns();
            source.ColumnStateChanged += (sender, args) => QueueColumns();
            source.SelectionChanged += (sender, args) => ShowCurrentRecord();
            page.Records.SelectionChanged += (sender, args) => SelectNativeRecord();
            BindRecords();
            QueueColumns();
        }

        internal void ShowCurrentRecord()
        {
            if (updatingRecords || nativeRecords.CurrentRow == null) return;
            updatingRecords = true;
            try
            {
                page.Records.SelectedItem = nativeRecords.CurrentRow.DataBoundItem;
                if (page.Records.SelectedItem != null) page.Records.ScrollIntoView(page.Records.SelectedItem);
            }
            finally { updatingRecords = false; }
        }

        private void BindRecords()
        {
            object items = nativeRecords.DataSource is DataTable table ? table.DefaultView : nativeRecords.DataSource;
            if (ReferenceEquals(page.Records.ItemsSource, items)) return;
            updatingRecords = true;
            try
            {
                page.Records.ItemsSource = items as System.Collections.IEnumerable;
                page.Records.SelectedItem = null;
            }
            finally { updatingRecords = false; }
        }

        internal void ClearSelection()
        {
            updatingRecords = true;
            try { page.Records.SelectedItem = null; }
            finally { updatingRecords = false; }
        }

        private void SelectNativeRecord()
        {
            if (updatingRecords || !(page.Records.SelectedItem is DataRowView selected)) return;
            var row = nativeRecords.Rows.Cast<Forms.DataGridViewRow>()
                .FirstOrDefault(candidate => candidate.DataBoundItem is DataRowView bound && bound.Row == selected.Row);
            var column = nativeRecords.Columns.Cast<Forms.DataGridViewColumn>().FirstOrDefault(candidate => candidate.Visible);
            if (row == null || column == null) return;
            updatingRecords = true;
            try
            {
                bool sameCell = nativeRecords.CurrentCell == row.Cells[column.Index];
                nativeRecords.CurrentCell = row.Cells[column.Index];
                row.Selected = true;
                typeof(Forms.DataGridView).GetMethod("OnCellClick", eventFlags).Invoke(nativeRecords,
                    new object[] { new Forms.DataGridViewCellEventArgs(column.Index, row.Index) });
                if (sameCell && clickedRecord)
                    typeof(Forms.DataGridView).GetMethod("OnSelectionChanged", eventFlags).Invoke(nativeRecords, new object[] { EventArgs.Empty });
                clickedRecord = true;
            }
            finally { updatingRecords = false; }
        }

        private void QueueColumns()
        {
            if (recordsQueued || nativeRecords.IsDisposed) return;
            recordsQueued = true;
            page.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(() =>
            {
                recordsQueued = false;
                if (nativeRecords.IsDisposed) return;
                page.Columns.Clear();
                foreach (var column in nativeRecords.Columns.Cast<Forms.DataGridViewColumn>().OrderBy(candidate => candidate.DisplayIndex))
                {
                    if (!column.Visible || column.Name == "EntryID") continue;
                    string header = column.HeaderText;
                    bool amount = header.Contains("مبلغ") || header == "المبلغ";
                    bool number = amount || header == "الرقم" || header == "الطبعات" || header == "التاريخ";
                    var binding = new Binding("[" + (string.IsNullOrEmpty(column.DataPropertyName) ? column.Name : column.DataPropertyName) + "]")
                    {
                        Mode = BindingMode.OneWay,
                        Converter = amount ? LedgerAmount.Instance : null
                    };
                    if (header == "التاريخ")
                    {
                        binding.StringFormat = "yyyy/MM/dd";
                        binding.ConverterCulture = CultureInfo.InvariantCulture;
                    }
                    page.Columns.Add(new DataGridTextColumn
                    {
                        Header = header,
                        Binding = binding,
                        Width = new DataGridLength(header == "اسم الحساب" || header == "ملاحظات" || header == "من حساب" || header == "الى حساب" ? 1.65 : 1, DataGridLengthUnitType.Star),
                        MinWidth = amount || header == "التاريخ" ? 84 : 62,
                        ElementStyle = (Style)page.FindResource(number ? "CellNumber" : "CellText")
                    });
                }
            }));
        }

        private sealed class LedgerAmount : IValueConverter
        {
            internal static readonly LedgerAmount Instance = new LedgerAmount();
            public object Convert(object value, Type type, object parameter, CultureInfo culture)
            {
                if (value == null || value == DBNull.Value) return "";
                if (decimal.TryParse(System.Convert.ToString(value, CultureInfo.InvariantCulture), NumberStyles.Number,
                    CultureInfo.InvariantCulture, out decimal amount)) return DisplayNumbers.Format(amount);
                return value;
            }
            public object ConvertBack(object value, Type type, object parameter, CultureInfo culture) => Binding.DoNothing;
        }
    }
}
