using System;
using System.Data;
using System.Drawing;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.Integration;
using dataAcess;
using dataAcess.Presentation;
using DevComponents.DotNetBar;

namespace Station_System.PL
{
    internal sealed class InvoiceHistoryView : Panel
    {
        internal InvoiceTabs Tabs { get; } = new InvoiceTabs();
        internal ElementHost TabHost { get; }
        internal RecordLedger Grid { get; }
        private readonly PetroXPeriodField period;
        private readonly ButtonX refresh;
        private readonly OpeningRecords records;
        private readonly OpeningRecords details;
        private readonly Func<string, CancellationToken, SqlParameter[], Task<DataTable>> readRecords = Requests.ReadOpeningRecordsAsync;
        internal event Action<DataRow> InvoiceSelected;

        internal InvoiceHistoryView(string name, RecordLedger grid, ComboBox selector, DateTimePicker date, ButtonX refresh)
        {
            Name = name + "HistoryView";
            RightToLeft = RightToLeft.No;
            Visible = false;
            this.refresh = refresh;
            refresh.Dock = DockStyle.None;
            selector.TabStop = date.TabStop = true;
            selector.AccessibleName = "نوع العرض";
            date.AccessibleName = "تاريخ العرض";
            var caption = new Label { Visible = false };
            period = new PetroXPeriodField(caption, new Control[] { selector, date }, false)
            {
                Name = "period_cmbShow",
                SizeToWidestMode = true
            };
            period.UseVoucherAppearance(true);
            TabHost = new ElementHost { Name = name + "Tabs", Child = Tabs };
            TabHost.PropertyMap.Clear();
            records = new OpeningRecords(Tabs.Dispatcher, this);
            details = new OpeningRecords(Tabs.Dispatcher, this);
            Disposed += (sender, args) => CancelRead();
            Tabs.SelectionChanged += (sender, args) =>
            {
                if (args.Source == Tabs && Tabs.SelectedIndex != 1) CancelRead();
            };
            Grid = grid;
            Grid.AccessibleName = "الفواتير المحفوظة";
            Grid.Dock = DockStyle.None;
            Grid.ReadOnly = true;
            Grid.AllowUserToAddRows = false;
            Grid.AllowUserToDeleteRows = false;
            foreach (DataGridViewColumn column in Grid.Columns) column.ReadOnly = true;
            Grid.ColumnAdded += (sender, args) => args.Column.ReadOnly = true;
            Grid.AutoGenerateColumns = false;
            Grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Grid.MultiSelect = false;
            Controls.AddRange(new Control[] { period, refresh, Grid });
            Grid.CellDoubleClick += (sender, args) =>
            {
                if (args.ColumnIndex >= 0) SelectInvoice(args.RowIndex);
            };
        }

        internal Task ReadAsync(string query, SqlParameter[] parameters, Action<DataTable> bind)
        {
            details.Cancel();
            return records.LoadAsync(token => readRecords(query, token, parameters), bind);
        }

        internal Task ReadDetailsAsync(string query, SqlParameter[] parameters, Action<DataTable> bind, Func<Task<bool>> prepare = null) =>
            details.LoadAsync(async token =>
            {
                if (prepare != null && !await prepare()) return null;
                token.ThrowIfCancellationRequested();
                return await readRecords(query, token, parameters).ConfigureAwait(false);
            }, table =>
            {
                if (table != null) bind(table);
            });

        internal void CancelRead()
        {
            details.Cancel();
            records.Cancel();
        }

        private void SelectInvoice(int index)
        {
            if (Grid.Enabled && index >= 0 && index < Grid.Rows.Count &&
                Grid.Rows[index].DataBoundItem is DataRowView invoice)
            {
                details.Cancel();
                InvoiceSelected?.Invoke(invoice.Row);
            }
        }

        internal void AddColumn(string source, string caption, int weight, string format = null)
        {
            var column = new DataGridViewTextBoxColumn
            {
                Name = source, DataPropertyName = source, HeaderText = caption, FillWeight = weight,
                SortMode = DataGridViewColumnSortMode.Automatic
            };
            if (format != null) column.DefaultCellStyle.Format = format;
            Grid.Columns.Add(column);
        }

        private int Gap => RecordFormLayout.VoucherPixels(7);
        private int RefreshWidth => Math.Max(RecordFormLayout.VoucherPixels(94),
            TextRenderer.MeasureText(refresh.Text, refresh.Font).Width + refresh.Padding.Horizontal + RecordFormLayout.VoucherPixels(40));
        private int FilterWidth => period.MeasurePeriod(false).Width;
        internal int MinimumBarWidth => FilterWidth + Gap + RefreshWidth;

        protected override void OnLayout(LayoutEventArgs le)
        {
            base.OnLayout(le);
            if (Grid == null || ClientSize.Width < 1 || ClientSize.Height < 1) return;
            var size = period.MeasurePeriod(false);
            int buttonWidth = Math.Min(RefreshWidth, ClientSize.Width);
            int buttonHeight = RecordFormLayout.VoucherPixels(RecordDisplay.ActionHeight(PetroXDisplay.Current.Button));
            bool inline = ClientSize.Width >= size.Width + Gap + buttonWidth;
            int barHeight = inline ? Math.Max(buttonHeight, size.Height) : size.Height + Gap + buttonHeight;
            int right = ClientSize.Width;
            period.Location = new Point(Math.Max(0, right - size.Width), inline ? (barHeight - size.Height) / 2 : 0);
            refresh.SetBounds(inline ? right - size.Width - Gap - buttonWidth : right - buttonWidth,
                inline ? (barHeight - buttonHeight) / 2 : size.Height + Gap, buttonWidth, buttonHeight);

            int gridTop = barHeight + Gap;
            Grid.SetBounds(0, gridTop, ClientSize.Width, Math.Max(1, ClientSize.Height - gridTop));
        }
    }
}
