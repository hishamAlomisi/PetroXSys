using System;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using dataAcess.Presentation;
using Station_System.PL;
using Forms = System.Windows.Forms;

namespace dataAcess.forms
{
    public abstract class frmStationMaterialTransferBase : BaseForm, IRecordPageHost
    {
        internal readonly StationMaterialTransferView view;
        private readonly bool receiving;
        private readonly TextBlock feedback;
        private DataTable records = new DataTable();
        private bool ready, reading;
        private DataRow Current => (Page.Records.SelectedItem as DataRowView)?.Row;
        public RecordPage Page => view.Page;

        protected frmStationMaterialTransferBase(bool receiving)
        {
            this.receiving = receiving;
            Name = GetType().Name;
            Text = receiving ? StationMaterialTransferStore.SupplyDocument : StationMaterialTransferStore.IssueDocument;
            view = new StationMaterialTransferView(receiving);
            feedback = new TextBlock { Foreground = System.Windows.Media.Brushes.Maroon, TextWrapping = TextWrapping.Wrap,
                FlowDirection = FlowDirection.RightToLeft, Visibility = Visibility.Collapsed, Margin = new Thickness(2, 5, 2, 0) };
            var fields = (Grid)Page.Fields;
            fields.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            Grid.SetRow(feedback, fields.RowDefinitions.Count - 1);
            Grid.SetColumnSpan(feedback, 5);
            fields.Children.Add(feedback);
            BuildColumns();
            Controls.Add(RecordTemplates.Host(view, receiving ? "stationMaterialReceiptScreen" : "stationMaterialIssueScreen"));
            view.Add.Click += (sender, args) => Save(false);
            view.Edit.Click += (sender, args) => Save(true);
            view.Remove.Click += (sender, args) => Delete();
            view.Refresh.Click += (sender, args) => LoadData();
            view.Exit.Click += (sender, args) => Close();
            view.Search.Click += (sender, args) => Search();
            view.Print.Click += (sender, args) => Print();
            view.CounterpartBranch.SelectionChanged += (sender, args) => { if (!reading) LoadMaterials(); };
            view.Material.SelectionChanged += (sender, args) => { if (!reading) LoadDependentChoices(); };
            view.Pump.SelectionChanged += (sender, args) => { if (!reading) LoadWorkers(); };
            view.PumpEnabled.Checked += (sender, args) => ApplyAvailability();
            view.PumpEnabled.Unchecked += (sender, args) => ApplyAvailability();
            Page.Records.SelectionChanged += (sender, args) => SelectRecord();
            Load += (sender, args) => LoadData();
            ApplyAvailability();
        }

        public override bool ReuseManagedTab => true;
        public override void PrepareManagedOpen(bool reopening) { if (reopening) LoadData(); }
        public override Task RefreshManagedOpenAsync(bool reopening, CancellationToken token) => Task.CompletedTask;

        public override void ReleaseManagedData()
        {
            ready = false;
            Page.Records.ItemsSource = null;
            records.Dispose();
            records = new DataTable();
            ApplyAvailability();
        }

        private void BuildColumns()
        {
            var columns = new[]
            {
                ("الرقم", 72d), ("التاريخ", 92d), ("المادة", 1.2), ("الكمية", 90d),
                ("الفرع المصدر", 1.1), ("الفرع الهدف", 1.1), ("المخزون المصدر", 1.15),
                ("المخزون الهدف", 1.15), ("خزان المصدر", 1.05), ("خزان الهدف", 1.05),
                ("سعر التكلفة", 95d), ("اسم السائق", 1.1), ("هاتف السائق", 1d), ("رقم الشاحنة", 1d), ("الملاحظات", 1.4)
            };
            foreach (var item in columns)
            {
                bool numeric = item.Item1 == "الرقم" || item.Item1 == "الكمية" || item.Item1 == "سعر التكلفة";
                var binding = new Binding("[" + item.Item1 + "]") { Mode = BindingMode.OneWay };
                if (item.Item1 == "التاريخ") binding.StringFormat = "dd/MM/yyyy";
                if (numeric) binding.Converter = TransferNumberText.Instance;
                Page.Columns.Add(new DataGridTextColumn
                {
                    Header = item.Item1,
                    Binding = binding,
                    Width = item.Item2 >= 10d ? new DataGridLength(item.Item2) : new DataGridLength(item.Item2, DataGridLengthUnitType.Star),
                    MinWidth = numeric ? 68 : 80,
                    ElementStyle = (Style)Page.FindResource(numeric || item.Item1 == "التاريخ" ? "CellNumber" : "CellText")
                });
            }
        }

        private static void Bind(ComboBox combo, DataTable table, string text, string id, bool chooseFirst = true)
        {
            combo.DisplayMemberPath = table.Columns.Contains(text) ? text : "";
            combo.SelectedValuePath = table.Columns.Contains(id) ? id : "";
            combo.ItemsSource = table.DefaultView;
            combo.SelectedIndex = chooseFirst && table.Rows.Count > 0 ? 0 : -1;
        }

        private long SourceBranch => receiving ? ReadId(view.CounterpartBranch.SelectedValue) : clsSettings.BranchID;
        private long DestinationBranch => receiving ? clsSettings.BranchID : ReadId(view.CounterpartBranch.SelectedValue);

        private void LoadData()
        {
            ready = false;
            reading = true;
            try
            {
                if (clsSettings.BranchID <= 1) throw new InvalidOperationException("تعمل شاشتا التحويل من فرع تشغيلي فقط.");
                Bind(view.CounterpartBranch, StationMaterialTransferStore.Branches(), "Caption", "ID", true);
                LoadMaterials();
                ready = true;
                ShowFeedback("");
                BindRecords(StationMaterialTransferStore.Load(receiving));
            }
            catch (Exception error) { ShowFeedback(error.Message); }
            finally { reading = false; ApplyAvailability(); }
        }

        private void LoadMaterials()
        {
            reading = true;
            try
            {
                long source = SourceBranch;
                if (source <= 1)
                {
                    Bind(view.Material, new DataTable(), "materialName", "ID", false);
                    LoadDependentChoices();
                    return;
                }
                Bind(view.Material, StationMaterialTransferStore.Materials(source), "materialName", "ID", true);
                LoadDependentChoices();
            }
            catch (Exception error) { ShowFeedback(error.Message); }
            finally { reading = false; ApplyAvailability(); }
        }

        private void LoadDependentChoices()
        {
            reading = true;
            try
            {
                long material = ReadId(view.Material.SelectedValue), source = SourceBranch, destination = DestinationBranch;
                if (material <= 0 || source <= 1 || destination <= 1)
                {
                    Bind(view.SourceStorage, new DataTable(), "AccountName", "ID", false);
                    Bind(view.DestinationStorage, new DataTable(), "AccountName", "ID", false);
                    Bind(view.SourceTank, new DataTable(), "tankName", "ID", false);
                    Bind(view.DestinationTank, new DataTable(), "tankName", "ID", false);
                    Bind(view.Pump, new DataTable(), "pumpName", "ID", false);
                    Bind(view.Worker, new DataTable(), "workerName", "ID", false);
                    return;
                }
                long selected = ReadId(view.SourceStorage.SelectedValue);
                var sourceStores = StationMaterialTransferStore.Storages(source, material);
                Bind(view.SourceStorage, sourceStores, "AccountName", "ID", true);
                if (selected > 0) view.SourceStorage.SelectedValue = selected;
                Bind(view.DestinationStorage, StationMaterialTransferStore.Storages(destination, material), "AccountName", "ID", true);
                Bind(view.SourceTank, StationMaterialTransferStore.Tanks(source, material), "tankName", "ID", true);
                Bind(view.DestinationTank, StationMaterialTransferStore.Tanks(destination, material), "tankName", "ID", true);
                Bind(view.Pump, StationMaterialTransferStore.Pumps(source, material), "pumpName", "ID", false);
                Bind(view.Worker, new DataTable(), "workerName", "ID", false);
            }
            catch (Exception error) { ShowFeedback(error.Message); }
            finally { reading = false; ApplyAvailability(); }
        }

        private void LoadWorkers()
        {
            reading = true;
            try
            {
                long pump = ReadId(view.Pump.SelectedValue), material = ReadId(view.Material.SelectedValue), source = SourceBranch;
                Bind(view.Worker, pump > 0 && material > 0 && source > 1 ? StationMaterialTransferStore.Workers(source, material, pump) : new DataTable(), "workerName", "ID", false);
            }
            catch (Exception error) { ShowFeedback(error.Message); }
            finally { reading = false; ApplyAvailability(); }
        }

        private void BindRecords(DataTable table)
        {
            DataTable old = records;
            records = table ?? new DataTable();
            Page.Records.ItemsSource = records.DefaultView;
            Page.Records.SelectedItem = null;
            SelectRecord();
            if (!ReferenceEquals(old, records)) old.Dispose();
        }

        private void SelectRecord()
        {
            if (reading) return;
            DataRow row = Current;
            reading = true;
            try
            {
                view.Number.SetNumber(row == null ? (decimal?)null : ReadDecimal(row, "الرقم"));
                view.Quantity.SetNumber(row == null ? (decimal?)null : ReadDecimal(row, "الكمية"));
                view.EntryDate.Value = row == null ? DateTime.Today : BusinessDate.Read(row["التاريخ"]);
                if (row != null)
                {
                    view.CounterpartBranch.SelectedValue = receiving ? row["SourceBranchID"] : row["DestinationBranchID"];
                    Bind(view.Material, StationMaterialTransferStore.Materials(ReadLong(row, "SourceBranchID")), "materialName", "ID", false);
                    view.Material.SelectedValue = row["MaterialID"];
                    long material = ReadLong(row, "MaterialID"), source = ReadLong(row, "SourceBranchID"), destination = ReadLong(row, "DestinationBranchID");
                    Bind(view.SourceStorage, StationMaterialTransferStore.Storages(source, material), "AccountName", "ID", false);
                    Bind(view.DestinationStorage, StationMaterialTransferStore.Storages(destination, material), "AccountName", "ID", false);
                    Bind(view.SourceTank, StationMaterialTransferStore.Tanks(source, material), "tankName", "ID", false);
                    Bind(view.DestinationTank, StationMaterialTransferStore.Tanks(destination, material), "tankName", "ID", false);
                    Bind(view.Pump, StationMaterialTransferStore.Pumps(source, material), "pumpName", "ID", false);
                    view.SourceStorage.SelectedValue = row["SourceStorageID"];
                    view.DestinationStorage.SelectedValue = row["DestinationStorageID"];
                    view.SourceTank.SelectedValue = row["SourceTankID"];
                    view.DestinationTank.SelectedValue = row["DestinationTankID"];
                    view.PumpEnabled.IsChecked = ReadLong(row, "PumpID") > 0;
                    if (ReadLong(row, "PumpID") > 0)
                    {
                        view.Pump.SelectedValue = row["PumpID"];
                        Bind(view.Worker, StationMaterialTransferStore.Workers(source, material, ReadLong(row, "PumpID")), "workerName", "ID", false);
                        view.Worker.SelectedValue = row["WorkerID"];
                    }
                    view.DriverName.Text = Convert.ToString(row["اسم السائق"]);
                    view.DriverPhone.Text = Convert.ToString(row["هاتف السائق"]);
                    view.TruckNumber.Text = Convert.ToString(row["رقم الشاحنة"]);
                    view.Notes.Text = Convert.ToString(row["ملاحظات"]);
                }
                else
                {
                    view.Number.SetNumber(null);
                    view.Quantity.SetNumber(null);
                    view.EntryDate.Value = DateTime.Today;
                    view.PumpEnabled.IsChecked = false;
                    view.DriverName.Text = view.DriverPhone.Text = view.TruckNumber.Text = view.Notes.Text = "";
                }
                view.EntryDate.ResetText();
            }
            catch (Exception error) { ShowFeedback(error.Message); }
            finally { reading = false; ApplyAvailability(); }
        }

        private void ApplyAvailability()
        {
            bool selected = Current != null;
            bool owner = !selected || ReadLong(Current, "BranchID") == clsSettings.BranchID;
            view.Page.Fields.IsEnabled = ready && owner;
            view.CounterpartBranch.IsEnabled = ready && !selected;
            view.Material.IsEnabled = ready && !selected;
            bool usePump = ready && owner && view.PumpEnabled.IsChecked == true;
            view.PumpField.IsEnabled = usePump;
            view.WorkerField.IsEnabled = usePump && ReadId(view.Pump.SelectedValue) > 0;
            view.Add.IsEnabled = ready;
            view.Edit.IsEnabled = ready && selected;
            view.Remove.IsEnabled = ready && selected;
            view.Print.IsEnabled = ready && selected;
            view.Search.IsEnabled = ready;
            view.Refresh.IsEnabled = true;
            view.Exit.IsEnabled = true;
        }

        private void Save(bool editing)
        {
            if (!BranchPermissions.Check(this, editing ? "Edit" : "Add")) return;
            if (!(editing ? view.Edit : view.Add).IsEnabled) return;
            DataRow selected = editing ? Current : null;
            DataRow displayed = Current;
            if (!editing && displayed != null && ReadLong(displayed, "BranchID") != clsSettings.BranchID)
            {
                string ownerName = Convert.ToString(displayed["اسم فرع الإدخال"]);
                Page.Records.SelectedItem = null;
                ClearDraftAfterRemoteSelection();
                ShowFeedback("هذه العملية تخص فرع «" + ownerName + "». تم إلغاء تحديدها لبدء عملية جديدة.");
                return;
            }
            if (!editing && displayed != null && !msg.questionWarningMsg("سيتم إضافة تحويل جديد باستخدام البيانات المعروضة حالياً. هل ترغب بالإضافة؟")) return;
            if (editing && selected == null) { ShowFeedback("اختر التحويل المراد تعديله."); return; }
            if (selected != null && ReadLong(selected, "BranchID") != clsSettings.BranchID)
            {
                ShowFeedback("هذه العملية تخص فرع «" + Convert.ToString(selected["اسم فرع الإدخال"]) + "» ولا يمكن تعديلها أو حذفها من فرعك الحالي.");
                return;
            }
            if (!view.EntryDate.TryCommit() || !view.Quantity.TryNumber(out decimal quantity) || quantity <= 0 ||
                ReadId(view.Material.SelectedValue) <= 0 || ReadId(view.CounterpartBranch.SelectedValue) <= 0 ||
                ReadId(view.SourceStorage.SelectedValue) <= 0 || ReadId(view.DestinationStorage.SelectedValue) <= 0 ||
                ReadId(view.SourceTank.SelectedValue) <= 0 || ReadId(view.DestinationTank.SelectedValue) <= 0)
            { ShowFeedback("أكمل تحديد الفرع والمادة والكمية ومخزون وخزان كل فرع."); return; }
            bool usePump = view.PumpEnabled.IsChecked == true;
            long pump = usePump ? ReadId(view.Pump.SelectedValue) : 0, worker = usePump ? ReadId(view.Worker.SelectedValue) : 0;
            if (usePump && (pump <= 0 || worker <= 0)) { ShowFeedback("اختر المضخة والعامل عند تفعيل خيار الصرف أو التوريد من مضخة."); return; }
            DateTime priorDate = editing ? BusinessDate.Read(selected["التاريخ"]).Date : DateTime.Today;
            if (!TransactionDate.Confirm(this, view.EntryDate.Value, priorDate, "تاريخ التحويل مختلف. هل ترغب بالمتابعة؟")) return;
            if (!BranchPermissions.CheckDate(this, view.EntryDate.Value)) return;
            if (editing && !msg.questionMsg("هل ترغب في تعديل بيانات التحويل وحركات الفرعين؟")) return;
            try
            {
                long saved = StationMaterialTransferStore.Save(selected, new StationMaterialTransferValues
                {
                    ReceivingScreen = receiving,
                    CounterpartBranch = ReadId(view.CounterpartBranch.SelectedValue),
                    Material = ReadId(view.Material.SelectedValue),
                    Quantity = quantity,
                    Date = view.EntryDate.Value,
                    SourceStorage = ReadId(view.SourceStorage.SelectedValue),
                    DestinationStorage = ReadId(view.DestinationStorage.SelectedValue),
                    SourceTank = ReadId(view.SourceTank.SelectedValue),
                    DestinationTank = ReadId(view.DestinationTank.SelectedValue),
                    DriverName = view.DriverName.Text.Trim(),
                    DriverPhone = view.DriverPhone.Text.Trim(),
                    TruckNumber = view.TruckNumber.Text.Trim(),
                    Notes = view.Notes.Text.Trim(),
                    Pump = pump,
                    Worker = worker
                }, message => msg.questionMsg(message));
                BindRecords(StationMaterialTransferStore.Load(receiving, id: saved));
                ShowFeedback("تم حفظ التحويل وحركات المخزون والخزانات والقيود بين الفرعين.");
            }
            catch (Exception error) { ShowFeedback(error.Message); }
        }

        private void ClearDraftAfterRemoteSelection()
        {
            reading = true;
            try
            {
                view.Number.SetNumber(null);
                view.Quantity.SetNumber(null);
                view.EntryDate.Value = DateTime.Today;
                view.CounterpartBranch.SelectedIndex = -1;
                Bind(view.Material, new DataTable(), "materialName", "ID", false);
                Bind(view.SourceStorage, new DataTable(), "AccountName", "ID", false);
                Bind(view.DestinationStorage, new DataTable(), "AccountName", "ID", false);
                Bind(view.SourceTank, new DataTable(), "tankName", "ID", false);
                Bind(view.DestinationTank, new DataTable(), "tankName", "ID", false);
                Bind(view.Pump, new DataTable(), "pumpName", "ID", false);
                Bind(view.Worker, new DataTable(), "workerName", "ID", false);
                view.PumpEnabled.IsChecked = false;
                view.DriverName.Text = view.DriverPhone.Text = view.TruckNumber.Text = view.Notes.Text = "";
                view.EntryDate.ResetText();
            }
            finally { reading = false; ApplyAvailability(); }
        }

        private void Delete()
        {
            if (!BranchPermissions.Check(this, "Delete")) return;
            DataRow row = Current;
            if (row == null) return;
            if (ReadLong(row, "BranchID") != clsSettings.BranchID)
            {
                ShowFeedback("هذه العملية تخص فرع «" + Convert.ToString(row["اسم فرع الإدخال"]) + "» ولا يمكن تعديلها أو حذفها من فرعك الحالي.");
                return;
            }
            if (!msg.questionMsg("سيتم حذف التحويل وحركتي الخزان والمخزون والقيدين المرتبطين به. هل تريد المتابعة؟")) return;
            try
            {
                StationMaterialTransferStore.Delete(row);
                LoadData();
                ShowFeedback("تم حذف التحويل وكل الحركات والسجلات المرتبطة به.");
            }
            catch (Exception error) { ShowFeedback(error.Message); }
        }

        private void Search()
        {
            if (!BranchPermissions.Check(this, "Search") || !view.Search.IsEnabled) return;
            using var search = new frmSearch(StationMaterialTransferStore.SearchQuery(receiving),
                Page.Columns.Select(column => Convert.ToString(column.Header)), BindRecords);
            search.ShowDialog(this);
        }

        private void Print()
        {
            if (!BranchPermissions.Check(this, "Print") || Current == null) return;
            var row = Current;
            var document = new FlowDocument { FlowDirection = FlowDirection.RightToLeft, FontFamily = new System.Windows.Media.FontFamily("Segoe UI"), FontSize = 13, PagePadding = new Thickness(36) };
            document.Blocks.Add(new Paragraph(new Run(receiving ? "توريد كميات بين الفروع" : "صرف كميات بين الفروع"))
            { FontSize = 20, FontWeight = FontWeights.Bold, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 0, 0, 18) });
            var table = new Table { CellSpacing = 4 };
            table.Columns.Add(new TableColumn { Width = new GridLength(125) });
            table.Columns.Add(new TableColumn { Width = new GridLength(400) });
            var group = new TableRowGroup(); table.RowGroups.Add(group);
            foreach (string field in new[] { "الرقم", "التاريخ", "الفرع المصدر", "الفرع الهدف", "المادة", "الكمية", "المخزون المصدر", "المخزون الهدف", "خزان المصدر", "خزان الهدف", "سعر التكلفة", "اسم السائق", "هاتف السائق", "رقم الشاحنة", "ملاحظات", "المستخدم" })
            {
                var line = new TableRow();
                line.Cells.Add(new TableCell(new Paragraph(new Run(field))) { FontWeight = FontWeights.Bold, Padding = new Thickness(5) });
                line.Cells.Add(new TableCell(new Paragraph(new Run(Convert.ToString(row[field])))) { Padding = new Thickness(5) });
                group.Rows.Add(line);
            }
            document.Blocks.Add(table);
            var dialog = new System.Windows.Controls.PrintDialog();
            if (dialog.ShowDialog() == true) dialog.PrintDocument(((IDocumentPaginatorSource)document).DocumentPaginator, Text);
        }

        private void ShowFeedback(string text)
        {
            feedback.Text = text ?? "";
            feedback.Visibility = string.IsNullOrWhiteSpace(feedback.Text) ? Visibility.Collapsed : Visibility.Visible;
        }

        private static long ReadId(object value) => value == null || value == DBNull.Value ? 0 : long.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), NumberStyles.Integer, CultureInfo.InvariantCulture, out long result) ? result : 0;
        private static long ReadLong(DataRow row, string column) => row == null || !row.Table.Columns.Contains(column) || row.IsNull(column) ? 0 : ReadId(row[column]);
        private static decimal ReadDecimal(DataRow row, string column) => row == null || !row.Table.Columns.Contains(column) || row.IsNull(column) ? 0m : Convert.ToDecimal(row[column], CultureInfo.InvariantCulture);

        private sealed class TransferNumberText : IValueConverter
        {
            internal static readonly TransferNumberText Instance = new TransferNumberText();
            public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => value == null || value == DBNull.Value ? "" : DisplayNumbers.Format(System.Convert.ToDecimal(value, CultureInfo.InvariantCulture));
            public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Binding.DoNothing;
        }
    }

    public sealed class frmStationMaterialIssue : frmStationMaterialTransferBase
    {
        public frmStationMaterialIssue() : base(false) { }
    }

    public sealed class frmStationMaterialReceipt : frmStationMaterialTransferBase
    {
        public frmStationMaterialReceipt() : base(true) { }
    }
}
