using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using dataAcess.Presentation;
using DevComponents.DotNetBar;
using TabControl = System.Windows.Forms.TabControl;
using Padding = System.Windows.Forms.Padding;

namespace Station_System
{
    // Native editors stay on their owning Form so validation, shortcuts and permission lookup
    // continue to operate on the same controls. Structural parents still gate their descendants.
    internal sealed partial class RecordFieldBoard : Panel
    {
        internal sealed class Item
        {
            internal Control Control;
            internal Rectangle Design;
            internal Control[] Parents;
        }

        internal static bool IsSingleEditorHost(Control parent) => parent is Slot;
        private sealed class Slot : Panel
        {
            internal readonly Item Item;
            internal readonly int DesignWidth;
            private readonly Control[] gates;
            private readonly EventHandler changed;
            private readonly ComboBox materialEditor;
            private readonly PetroXPeriodField reportPeriod;
            internal bool HiddenWithFilters;
            internal bool FiltersHidden;
            internal bool FillHeight;
            private int? captionRightInset;

            internal Slot(Item item, bool reportLayout = false, bool stationReport = false)
            {
                Item = item;
                BindingContext=item.Control.BindingContext;
                var input = item.Control;
                DesignWidth = Math.Max(1,item.Design.Width);
                BackColor = RecordFormLayout.Paper;
                TabStop = false;
                TabIndex = input.TabIndex;
                gates = item.Parents;
                changed = (s,e) => Sync();
                foreach (var parent in gates) { parent.VisibleChanged += changed; parent.EnabledChanged += changed; }
                input.VisibleChanged += changed;
                input.TextChanged += CaptionChanged;
                input.Dock = DockStyle.None;
                input.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                input.MinimumSize = Size.Empty;
                input.MaximumSize = Size.Empty;
                PetroXCompactFields.AddToFieldHost(this, input);
                if (input is PetroXPeriodField period && (reportLayout || period.FillWidth))
                {
                    reportPeriod = period;
                    reportPeriod.SizeChanged += MetricsChanged;
                    reportPeriod.PeriodSizeChanged += MetricsChanged;
                }
                if (stationReport && (materialEditor = ReportMaterialEditor(input)) != null)
                {
                    materialEditor.TextChanged += MetricsChanged;
                    materialEditor.SelectedIndexChanged += MetricsChanged;
                }
                Sync();
            }

            private void CaptionChanged(object sender,EventArgs e)
            {
                if (Item.Control is Label || Item.Control is LabelX || Item.Control is PanelEx || RecordFormLayout.IsAction(Item.Control)) Sync(true);
            }

            private void MetricsChanged(object sender, EventArgs e) => Sync(true);

            internal Padding Insets => RecordFormLayout.IsAction(Item.Control) ? PetroXDisplay.Current.Button.GetMargin(PetroXDisplay.DesignScaleFactor(Item.Control)) :
                captionRightInset.HasValue ? new Padding(Item.Control.Margin.Left, Item.Control.Margin.Top, captionRightInset.Value, Item.Control.Margin.Bottom) :
                Item.Control is PetroXLabeledField ? Item.Control.Margin :
                Item.Control is ComboBox ? PetroXDisplay.Current.ComboBox.GetMargin(PetroXDisplay.DesignScaleFactor(Item.Control)) :
                Item.Control is DateTimePicker ? PetroXDisplay.Current.DateTime.GetMargin(PetroXDisplay.DesignScaleFactor(Item.Control)) :
                Item.Control is TextBoxBase || Item.Control is NumericUpDown ? PetroXDisplay.Current.TextBox.GetMargin(PetroXDisplay.DesignScaleFactor(Item.Control)) : Padding.Empty;
            internal void SetCaptionRightInset(int inset)
            {
                if (captionRightInset == inset) return;
                captionRightInset = inset;
                PerformLayout();
            }

            internal bool Included => !FiltersHidden && RecordFormLayout.LocalVisible(Item.Control) && gates.All(RecordFormLayout.LocalVisible);
            internal void Sync(bool metricsChanged = false)
            {
                if (IsDisposed || Disposing) return;
                bool enabled = gates.All(RecordFormLayout.LocalEnabled);
                if (RecordFormLayout.LocalEnabled(this) != enabled) Enabled = enabled;
                bool included = Included;
                // Showing the form raises inherited visibility events without changing which slots belong in the board.
                bool inclusionChanged = RecordFormLayout.LocalVisible(this) != included;
                if (inclusionChanged) Visible = included;
                if (!inclusionChanged && !metricsChanged) return;
                if (Parent != null)
                {
                    bool boardUpdated=false;
                    for(Control p=Parent;p!=null;p=p.Parent)
                    {
                        if(!boardUpdated && p is RecordFieldBoard)
                        {
                            p.PerformLayout();
                            boardUpdated=true;
                        }
                        if(p is RecordFormLayout page){page.RequestMeasure();break;}
                    }
                }
            }

            protected override void OnLayout(LayoutEventArgs e)
            {
                base.OnLayout(e);
                if (Item == null || Item.Control.Parent != this) return;
                var c = Item.Control;
                var margin=Insets;
                if (Parent is RecordFieldBoard board && board.statementList != null &&
                    (this == board.statementList || c.Name == "txtAccountName"))
                {
                    var documentMargin = PetroXDisplay.Current.ComboBox.GetMargin(PetroXDisplay.DesignScaleFactor(Item.Control));
                    margin.Left = documentMargin.Left;
                    margin.Right = documentMargin.Right;
                }
                int h = Math.Max(1,ClientSize.Height-margin.Vertical);
                if(!FillHeight && c is PetroXLabeledField labeled)
                    h=Math.Min(h,labeled.GetPreferredSize(new Size(Math.Max(1,ClientSize.Width-margin.Horizontal),0)).Height);
                if (c is ComboBox combo) h = Math.Min(h,Math.Max(combo.Height,combo.PreferredHeight));
                if (c is DateTimePicker picker) h = Math.Min(h,picker.PreferredHeight);
                if (c is TextBoxBase text && !text.Multiline) h = Math.Min(h,text.PreferredHeight);
                c.Bounds=NativeFieldPin.Reserve(c,new Rectangle(margin.Left,margin.Top+Math.Max(0,(ClientSize.Height-margin.Vertical-h)/2),Math.Max(1,ClientSize.Width-margin.Horizontal),h));
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing)
                {
                    foreach (var gate in gates) {gate.VisibleChanged -= changed; gate.EnabledChanged -= changed;}
                    Item.Control.VisibleChanged -= changed;
                    Item.Control.TextChanged -= CaptionChanged;
                    if (reportPeriod != null)
                    {
                        reportPeriod.SizeChanged -= MetricsChanged;
                        reportPeriod.PeriodSizeChanged -= MetricsChanged;
                    }
                    if (materialEditor != null)
                    {
                        materialEditor.TextChanged -= MetricsChanged;
                        materialEditor.SelectedIndexChanged -= MetricsChanged;
                    }
                }
                base.Dispose(disposing);
            }
        }

        private readonly List<List<Slot>> lines = new List<List<Slot>>();
        private bool arranging;
        private int dialogColumnWidth, dialogColumnHeight;
        private readonly RecordFormLayout page;
        private readonly bool compactStatement;
        private readonly bool stationReport;
        private readonly bool journal;
        private readonly bool singlePumpInvoice;
        internal bool HasReportFilters => lines.SelectMany(line => line).Any(slot => slot.HiddenWithFilters);
        internal RecordFieldBoard(RecordFormLayout page, IEnumerable<Item> items, bool voucher = false, bool statement = false, bool dialogFooter = false, bool singleRow = false)
        {
            this.page = page;
            BackColor = RecordFormLayout.Paper;
            Margin = Padding.Empty;
            compactStatement = statement;
            stationReport = page.IsStationReport;
            journal = page.UsesJournalLayout;
            singlePumpInvoice = page.Owner is PL.frmDailySalse2;
            var groups = items.ToList();
            PairNotes(groups);
            groups = groups.OrderBy(i=>i.Design.Top).ThenByDescending(i=>i.Design.Right).ToList();
            var rows = new List<List<Item>>();
            foreach (var item in groups)
            {
                // Top- and centre-aligned native editors on one designer row may differ in height.
                var row=rows.LastOrDefault();
                if(row==null || !singleRow && item.Design.Top-row.Min(i=>i.Design.Top)>Math.Max(5,Math.Min(15,item.Control.Font.Height*2/3)))
                    rows.Add(row=new List<Item>());
                row.Add(item);
            }
            if (dialogFooter || stationReport)
            {
                var actions = groups.Where(i => RecordFormLayout.IsAction(i.Control)).ToList();
                foreach (var row in rows) row.RemoveAll(actions.Contains);
                rows.RemoveAll(row => row.Count == 0);
                if (actions.Count > 0) rows.Add(actions);
            }
            if (page.Owner is PL.frmBuies || singlePumpInvoice)
            {
                MoveInvoiceAction(rows, "buttonX1", "buttonX6", first: true);
                MoveInvoiceAction(rows, "buttonX2", singlePumpInvoice ? "buttonX5" : "btnTankDistribution", first: false);
            }
            if (journal) SetJournalRows(groups, rows);
            SuspendLayout();
            foreach(var row in rows)
            {
                var slots=new List<Slot>();
                foreach(var item in journal ? row.AsEnumerable() : row.OrderByDescending(i=>i.Design.Right))
                {
                    var slot=new Slot(item, page.UsesReportLayout, stationReport);
                    slot.HiddenWithFilters = !RecordFormLayout.IsAction(item.Control) && item.Control is not DataGridView && !RecordFormLayout.IsTab(item.Control);
                    slots.Add(slot);
                    Controls.Add(slot);
                }
                lines.Add(slots);
            }
            // Each radio keeps a native parent of its own. Reproduce the original radio group.
            foreach(var radioGroup in groups.Where(i=>i.Control is RadioButton).GroupBy(i=>i.Parents.FirstOrDefault()))
            {
                var radios=radioGroup.Select(i=>(RadioButton)i.Control).ToArray();
                foreach(var radio in radios) radio.CheckedChanged+=(s,e)=>{
                    if(radio.Checked) foreach(var peer in radios) if(peer!=radio && peer.Checked) peer.Checked=false;
                };
            }
            if (page.Owner is PL.frm_PersonalInfo) InitializePersonalInformation();
            if (page.UsesAccountMaintenanceLayout) InitializeAccountMaintenance();
            if (page.UsesReportFieldsLayout) InitializeReportFields();
            if (page.UsesCurrencyAndInventoryLayout) InitializeCurrencyAndInventory();
            if (page.UsesFinancialReportLayout) InitializeFinancialReport();
            if (page.UsesAccountNotificationsLayout) InitializeAccountNotifications();
            if (page.UsesStationEntryLayout) InitializeStationEntry();
            if (voucher) InitializeVoucher();
            if (compactStatement)
            {
                statementList=lines.SelectMany(line=>line).FirstOrDefault(s=>s.Item.Control is ListBox);
                if (statementList != null)
                {
                    ((ListBox)statementList.Item.Control).IntegralHeight = false;
                    statementPeriod = lines.SelectMany(line => line).Select(s => s.Item.Control).OfType<PetroXPeriodField>().FirstOrDefault();
                    if (statementPeriod != null)
                        statementPeriod.SizeChanged += (s,e) => { PerformLayout(); page.RequestMeasure(); };
                }
            }
            ResumeLayout(false);
        }

        private static void MoveInvoiceAction(List<List<Item>> rows, string actionName, string peerName, bool first)
        {
            var source = rows.First(row => row.Any(item => item.Control.Name == actionName));
            var target = rows.First(row => row.Any(item => item.Control.Name == peerName));
            var action = source.First(item => item.Control.Name == actionName);
            source.Remove(action);
            action.Design.X = first ? target.Max(item => item.Design.Right) + 1 :
                target.Min(item => item.Design.Right) - action.Design.Width - 1;
            target.Add(action);
            if (source.Count == 0) rows.Remove(source);
        }

        internal void UpdateFilterVisibility()
        {
            var filterSlots = lines.SelectMany(row => row).Where(slot => slot.HiddenWithFilters).ToArray();
            foreach (var slot in filterSlots)
                slot.FiltersHidden = page.ReportFiltersCollapsed;
            foreach (var slot in filterSlots) slot.Sync();
        }

        internal void MeasureCaptions()
        {
            if (stationEntryRight != null)
            {
                MeasureStationEntryCaptions();
                return;
            }
            if (informationRows != null)
            {
                MeasurePersonalInformationCaptions();
                return;
            }
            if (accountFields != null)
            {
                MeasureAccountCaptions();
                return;
            }
            if (reportFields != null)
            {
                MeasureReportCaptions();
                return;
            }
            if (currencyInventoryActions != null)
            {
                MeasureCurrencyAndInventoryCaptions();
                return;
            }
            if (financialActions != null)
            {
                MeasureFinancialReportCaptions();
                return;
            }
            if (notificationFields != null)
            {
                AlignCaptionColumn(notificationFields);
                return;
            }
            // The statement list has no native margin change to trigger layout on a theme update.
            if (statementList != null)
                foreach (var slot in Controls.OfType<Slot>()) slot.PerformLayout();
            var entries=lines.SelectMany(line=>line).Where(slot=>slot.Item.Control is PetroXLabeledField).ToList();
            foreach(var column in entries.GroupBy(slot=>(int)Math.Round(slot.Item.Design.Right/12d)))
            {
                int width=column.Max(slot=>((PetroXLabeledField)slot.Item.Control).PreferredLabelWidth);
                foreach(var slot in column)
                {
                    var field=(PetroXLabeledField)slot.Item.Control;
                    field.LabelWidth=field is PetroXPeriodField period && !period.FillWidth ? field.PreferredLabelWidth : width;
                }
            }
        }

        private void AlignCaptionColumn(params Slot[] slots)
        {
            SetInformationCaptionWidth(0, slots);
            int right = slots.Max(slot => slot.Item.Control.Margin.Right);
            foreach (var slot in slots) slot.SetCaptionRightInset(right);
        }

        private int RowGap(int previous) => Math.Max(1,(int)Math.Round(previous*page.DesignScaleFactor/2d, MidpointRounding.AwayFromZero));
        private int S(int value) => Math.Max(1,(int)Math.Ceiling(value*page.DesignScaleFactor));
        internal int IdealWidth => stationEntryRight != null ? StationEntryWidth() : informationRows != null ? PersonalInformationWidth() :
            accountFields != null ? AccountMaintenanceWidth() : reportFields != null ? ReportFieldsWidth() :
            financialActions != null ? FinancialReportWidth() :
            notificationFields != null ? AccountNotificationsWidth() :
            currencyInventoryActions != null ? CurrencyAndInventoryWidth() : IsVoucher ? VoucherWidth() : lines.Select(row=>row.Where(s=>s.Included)
            .Sum(s=>WidthOf(s)+S(5)+(page.UsesReportLayout?s.Insets.Horizontal:0))).DefaultIfEmpty(0).Max();
        internal int DialogWidth => lines.Select(row => row.Where(s => s.Included)
            .Select(s => WidthOf(s) + s.Insets.Horizontal + S(5)).Sum() - S(5)).DefaultIfEmpty(0).Max();

        private List<Slot>[] VisibleRows() => lines.Select(row => row.Where(slot => slot.Included).ToList())
            .Where(row => row.Count > 0).ToArray();

        private static bool IsActionRow(List<Slot> row) => row.All(slot => RecordFormLayout.IsAction(slot.Item.Control));

        private static bool HasActionPair(List<Slot>[] rows, int index) => index + 1 < rows.Length &&
            IsActionRow(rows[index]) && IsActionRow(rows[index + 1]) &&
            (index == 0 || !IsActionRow(rows[index - 1])) && (index + 2 == rows.Length || !IsActionRow(rows[index + 2]));

        internal int ActionRowsWidth()
        {
            if (notificationFields != null) return 0;
            if (financialActions != null) return FinancialActionRowsWidth(VisibleFinancialActions());
            if (stationEntryRight != null || informationRows != null || currencyInventoryActions != null || IsVoucher || journal || compactStatement && statementList != null) return 0;
            var rows = VisibleRows();
            int width = 0;
            for (int row = 0; row < rows.Length; row++)
                if (HasActionPair(rows, row)) width = Math.Max(width, MeasureActionPair(rows[row], rows[row + 1]).Width);
            return width;
        }

        private sealed class ActionPair
        {
            internal double[][] MinimumWidths;
            internal Padding Insets;
            internal int Gap, ButtonHeight;
            internal int Width => (int)MinimumWidths.Max(row => ActionColumns.Width(row, Gap)) + Insets.Horizontal;
            internal int Height => 2 * ButtonHeight + Gap + Insets.Vertical;
        }

        private ActionPair MeasureActionPair(List<Slot> first, List<Slot> second)
        {
            Slot[] buttons = first.Concat(second).ToArray();
            Padding[] margins = buttons.Select(button => button.Insets).ToArray();
            var insets = new Padding(margins.Max(margin => margin.Left), margins.Max(margin => margin.Top),
                margins.Max(margin => margin.Right), margins.Max(margin => margin.Bottom));
            return new ActionPair
            {
                MinimumWidths = ActionColumns.Match(new[] { first, second }.Select(row => row.Select(slot => (double)WidthOf(slot)).ToArray()).ToArray()),
                ButtonHeight = buttons.Max(slot => HeightOf(slot, 0)),
                Gap = Math.Max(RowGap(5), Math.Max(insets.Horizontal, insets.Vertical)),
                Insets = insets
            };
        }

        private static void ArrangeActionPair(List<Slot>[] rows, int first, ActionPair pair, int right, int top, int width)
        {
            int span = (PetroXDisplay.Current.ButtonFillAvailableSpace ? width : pair.Width) - pair.Insets.Horizontal;
            bool balance = rows[first].Count != rows[first + 1].Count;
            for (int row = 0; row < 2; row++)
            {
                double[] widths = ActionColumns.Distribute(pair.MinimumWidths[row], span, pair.Gap, balance);
                double edge = right - pair.Insets.Right;
                int y = top + pair.Insets.Top + row * (pair.ButtonHeight + pair.Gap);
                for (int index = 0; index < widths.Length; index++)
                {
                    var slot = rows[first + row][index];
                    int end = (int)Math.Round(edge, MidpointRounding.AwayFromZero);
                    edge -= widths[index];
                    int start = (int)Math.Round(edge, MidpointRounding.AwayFromZero);
                    var insets = slot.Insets;
                    slot.SetBounds(start - insets.Left, y - insets.Top, end - start + insets.Horizontal, pair.ButtonHeight + insets.Vertical);
                    edge -= pair.Gap;
                }
            }
        }

        internal void ResetDialogColumns()
        {
            dialogColumnWidth = dialogColumnHeight = 0;
        }

        internal Size MeasureDialog(int minimumWidth, Size available)
        {
            ResetDialogColumns();
            int width = Math.Max(1, Math.Min(available.Width, Math.Max(minimumWidth, DialogWidth)));
            int height = HeightFor(width);
            if (height <= available.Height) return new Size(width, height);

            // On short displays continue the rows in columns, starting on the right.
            int gap = S(10);
            int minimumColumnWidth = lines.SelectMany(row => row).Where(s => s.Included)
                .Select(s => MinimumDialogWidth(s) + s.Insets.Horizontal).DefaultIfEmpty(1).Max();
            for (int count = 2; (count - 1) * gap < available.Width; count++)
            {
                int columnWidth = Math.Min(width, (available.Width - (count - 1) * gap) / count);
                if (columnWidth < minimumColumnWidth || columnWidth < 1) break;
                dialogColumnWidth = columnWidth;
                dialogColumnHeight = available.Height;
                int totalWidth = columnWidth * count + (count - 1) * gap;
                int usedColumns;
                int packedHeight = Arrange(totalWidth, false, out usedColumns);
                if (usedColumns <= count && packedHeight <= available.Height)
                    return new Size(Math.Max(minimumWidth, columnWidth * usedColumns + (usedColumns - 1) * gap), packedHeight);
            }
            ResetDialogColumns();
            return new Size(width, height);
        }

        private int MinimumDialogWidth(Slot slot)
        {
            Control c = slot.Item.Control;
            if (c is PetroXLabeledField field)
                return Math.Min(WidthOf(slot),field.LabelWidth + field.Inputs.Sum(editor => editor is ComboBox choice
                    ? ChoiceWidth(choice) : PetroXDpi.MinimumInputWidth(editor)) + S(8));
            if (c is Label || c is LabelX || c is TextBoxBase || c is PictureBox)
                return Math.Min(WidthOf(slot),S(110));
            return WidthOf(slot);
        }
        private int WidthOf(Slot slot)
        {
            var c=slot.Item.Control;
            if (c is PL.frm_BasicSystemSettings.AccountFieldColumns) return c.GetPreferredSize(Size.Empty).Width;
            if (c is PetroXPeriodField period)
                return page.UsesReportLayout || period.FillWidth ? period.MeasurePeriod(false).Width : period.GetPreferredSize(Size.Empty).Width;
            if (stationReport && ReportMaterialEditor(c) is ComboBox material)
            {
                int caption = c is PetroXLabeledField composite ? composite.LabelWidth + 2 : 0;
                int text = Math.Max(PetroXDpi.TextWidth(material, "كافة المواد"), PetroXDpi.TextWidth(material));
                int editor = Math.Max(S(180), Math.Min(S(300), text + SystemInformation.VerticalScrollBarWidth + material.Padding.Horizontal + S(14)));
                return caption + editor;
            }
            if (page.FitsDialog && c is PanelEx && !c.HasChildren)
                return Math.Max(S(30),TextRenderer.MeasureText(c.Text,c.Font).Width+c.Padding.Horizontal+S(8));
            if (compactStatement && (c is ComboBox || c is TextBoxBase || c is ListBox))
                return Math.Max(S(108), Math.Min(S(170), slot.DesignWidth));
            if(c is PetroXLabeledField field)
            {
                int min=field.PreferredLabelWidth+S(90);
                if (page.FitsDialog && field.InputControl is ComboBox choice)
                    min = Math.Max(min, field.LabelWidth + ChoiceWidth(choice));
                if(field.Inputs.Any(input=>input is DateTimePicker))
                    return Math.Max(field.LabelWidth + 2 + field.Inputs.Where(RecordFormLayout.LocalVisible).Sum(input =>
                        input is DateTimePicker ? PetroXDpi.MinimumInputWidth(input) + input.Padding.Horizontal : S(110)),
                        Math.Min(S(compactStatement ? 190 : 350), slot.DesignWidth));
                return Math.Max(min+field.Inputs.Sum(NativeFieldPin.ExtraWidth),Math.Min(S(compactStatement ? 190 : 350),slot.DesignWidth));
            }
            if(c is TabControl || c is DevComponents.DotNetBar.SuperTabControl) return Math.Max(S(350),TabSize(c,0).Width);
            if(c is DataGridView) return Math.Min(S(480),Math.Max(S(220),slot.DesignWidth));
            if(c is Label || c is LabelX || c is CheckBox || c is RadioButton || RecordFormLayout.IsAction(c))
            {
                int width = TextRenderer.MeasureText(c.Text,c.Font).Width+c.Padding.Horizontal+S(8);
                if(c is CheckBox || c is RadioButton) width+=S(19);
                if(RecordFormLayout.IsAction(c)) width+=S(28);
                return Math.Max(S(22),Math.Min(S(650),width));
            }
            if(c is DateTimePicker) return PetroXDpi.MinimumInputWidth(c) + c.Padding.Horizontal;
            if (page.FitsDialog && c is ComboBox combo)
                return Math.Max(ChoiceWidth(combo), Math.Min(S(400),slot.DesignWidth));
            return Math.Max(S(48),Math.Min(S(400),slot.DesignWidth));
        }

        private static ComboBox ReportMaterialEditor(Control control)
        {
            var combo = (control as PetroXLabeledField)?.InputControl as ComboBox ?? control as ComboBox;
            return combo != null && (combo.Name.Equals("cmbMaterialSale", StringComparison.OrdinalIgnoreCase) ||
                combo.Name.Equals("cmbMaterial", StringComparison.OrdinalIgnoreCase)) ? combo : null;
        }
        private int ChoiceWidth(ComboBox combo)
        {
            // Fixed choices (for example the authentication modes) are known before the dialog opens.
            if (combo.DropDownStyle != ComboBoxStyle.DropDownList || combo.DataSource != null) return S(90);
            return combo.Items.OfType<string>().Select(t => TextRenderer.MeasureText(t,combo.Font).Width)
                .DefaultIfEmpty(0).Max() + SystemInformation.VerticalScrollBarWidth + S(8);
        }
        private Size TabSize(Control tabs,int width)
        {
            var boards=RecordFormLayout.Descendants(tabs).OfType<RecordFieldBoard>().Where(b=>b!=this).ToArray();
            if(boards.Length==0) return new Size(Math.Max(S(270),Math.Min(S(620),tabs.Width)),S(150));
            int w=Math.Max(S(260),boards.Max(b=>b.IdealWidth));
            Control activePage = tabs is TabControl standard ? (Control)standard.SelectedTab :
                ((SuperTabControl)tabs).SelectedTab?.AttachedControl;
            if (page.FitsDialog && activePage != null)
            {
                var selected = boards.FirstOrDefault(activePage.Contains);
                if (selected != null)
                {
                    var client = tabs is TabControl native ? native.DisplayRectangle.Size : activePage.ClientSize;
                    int sides = Math.Max(0, tabs.Width - client.Width);
                    int header = Math.Max(tabs.Font.Height, tabs.Height - client.Height);
                    int natural = selected.DialogWidth + sides + 8;
                    int bodyWidth = Math.Max(1,(width > 0 ? width : natural) - sides - 8);
                    return new Size(natural, selected.HeightFor(bodyWidth) + header + 6);
                }
            }
            if (compactStatement && activePage != null)
            {
                var selected = boards.FirstOrDefault(activePage.Contains);
                if (selected != null)
                {
                    int available = Math.Max(S(140), (width > 0 ? width : selected.IdealWidth + S(12)) - S(10));
                    int header = tabs is SuperTabControl super ? (super.TabFont ?? super.Font).Height + S(8) :
                        ((TabControl)tabs).ItemSize.Height + S(6);
                    if (activePage.IsHandleCreated && activePage.Height > 0 && tabs.Height > activePage.Height)
                        header = Math.Min(S(65), Math.Max(header, tabs.Height - activePage.ClientSize.Height));
                    return new Size(Math.Max(S(300),selected.IdealWidth + S(10)), selected.HeightFor(available) + header + S(8));
                }
            }
            int chrome = activePage != null && tabs.IsHandleCreated && activePage.Height > 0 ?
                Math.Max(S(30), Math.Min(S(80), tabs.Height - activePage.ClientSize.Height)) : S(38);
            int interior = Math.Max(S(140), (width > 0 ? width : w) - S(14) - SystemInformation.VerticalScrollBarWidth);
            int h = boards.Max(b => b.HeightFor(interior));
            return new Size(w + S(15), h + chrome + S(14));
        }

        private int HeightOf(Slot slot,int width)
        {
            var c=slot.Item.Control;
            if (c is PL.frm_BasicSystemSettings.AccountFieldColumns) return c.GetPreferredSize(Size.Empty).Height;
            if (c is PetroXPeriodField period && (page.UsesReportLayout || period.FillWidth))
                return Math.Max(S(27), period.MeasurePeriod(StackReportPeriod(period, width - slot.Insets.Horizontal)).Height);
            if(c is PetroXLabeledField field)
            {
                int height = Math.Max(S(singlePumpInvoice ? 22 : 27), field.MinimumFieldHeight);
                if (singlePumpInvoice && field.InputControl is ComboBox combo)
                    height = Math.Max(height, Math.Max(combo.Height, combo.PreferredHeight) + combo.Padding.Vertical + 2);
                return height;
            }
            if (page.FitsDialog && c is ComboBox choice)
                return Math.Max(S(25), Math.Max(choice.PreferredHeight, choice.Height));
            if(c is TabControl || c is SuperTabControl) return TabSize(c,width).Height;
            if(c is ListBox || c is ListView || c is DataGridView || c is TreeView || c is PictureBox || c is TextBoxBase text && text.Multiline)
                return Math.Max(S(40),Math.Min(S(170),slot.Item.Design.Height));
            if(RecordFormLayout.IsAction(c)) return Math.Max(S(singlePumpInvoice ? 34 : 42),c.Font.Height+c.Padding.Vertical+S(10));
            if(c is Label || c is LabelX || page.FitsDialog && c is PanelEx && !c.HasChildren)
                return Math.Max(S(24),TextRenderer.MeasureText(c.Text,c.Font,new Size(Math.Max(S(20),width),0),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix).Height+S(4));
            return Math.Max(S(singlePumpInvoice ? 22 : 25),c.PreferredSize.Height);
        }

        internal int HeightFor(int width) => Arrange(width,false,out _);

        private int ArrangeFieldRow(int top, bool apply, params (Slot Slot, int Left, int Width)[] row)
        {
            var visible = row.Where(field => field.Slot.Included).ToArray();
            int height = visible.Select(field => RowHeight(field.Slot, field.Width)).DefaultIfEmpty(0).Max();
            if (apply)
                foreach (var field in visible) field.Slot.SetBounds(field.Left, top, field.Width, height);
            return top + height;
        }
        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            if(lines!=null && !arranging) Arrange(ClientSize.Width,true,out _);
        }

        private int Arrange(int width,bool apply,out int usedColumns)
        {
            usedColumns = 1;
            if(width<=0) return 1;
            bool before=arranging;
            arranging=true;
            try
            {
                if (stationEntryRight != null) return ArrangeStationEntry(width, apply);
                if (informationRows != null) return ArrangePersonalInformation(width, apply);
                if (accountFields != null) return ArrangeAccountMaintenance(width, apply);
                if (reportFields != null) return ArrangeReportFields(width, apply);
                if (currencyInventoryActions != null) return ArrangeCurrencyAndInventory(width, apply);
                if (financialActions != null) return ArrangeFinancialReport(width, apply);
                if (notificationFields != null) return ArrangeAccountNotifications(width, apply);
                if (IsVoucher) return ArrangeVoucher(width,apply);
                if (journal) return ArrangeJournal(width, apply);
                if (compactStatement && statementList!=null && !page.ReportFiltersCollapsed) return ArrangeSingleStatement(width,apply);
                int right = width, maxBottom = 0;
                if (dialogColumnWidth > 0) width = Math.Min(width, dialogColumnWidth);
                int y=0,gap=S(5), rowGap=RowGap(singlePumpInvoice ? 2 : 5);
                var rows = VisibleRows();
                for (int row = 0; row < rows.Length; row++)
                {
                    if (HasActionPair(rows, row))
                    {
                        var pair = MeasureActionPair(rows[row], rows[row + 1]);
                        if (pair.Width <= width && (dialogColumnHeight == 0 || pair.Height <= dialogColumnHeight))
                        {
                            if (dialogColumnHeight > 0 && y > 0 && y + pair.Height > dialogColumnHeight)
                            {
                                usedColumns++;
                                right -= width + S(10);
                                y = 0;
                            }
                            if (apply) ArrangeActionPair(rows, row, pair, right, y, width);
                            y += pair.Height + rowGap;
                            maxBottom = Math.Max(maxBottom, y - rowGap);
                            row++;
                            continue;
                        }
                    }
                    var visible = rows[row];
                    bool actionRow = stationReport && visible.Count > 0 && visible.All(s => RecordFormLayout.IsAction(s.Item.Control));
                    int index=0;
                    while(index<visible.Count)
                    {
                        int begin=index,used=0;
                        while(index<visible.Count)
                        {
                            int next=Math.Min(width,WidthOf(visible[index])+visible[index].Insets.Horizontal);
                            if(!actionRow && index>begin && used+gap+next>width) break;
                            used+=(index==begin?0:gap)+next;
                            index++;
                        }
                        var segment=visible.GetRange(begin,index-begin);
                        bool stretchActions=PetroXDisplay.Current.ButtonFillAvailableSpace && segment.All(s=>RecordFormLayout.IsAction(s.Item.Control) && s.Item.Control.Text.Any(char.IsLetter));
                        var grow=segment.Where(s=>stretchActions || IsStretchable(s.Item.Control)).ToArray();
                        int extra=Math.Max(0,width-used);
                        var sizes=segment.Select(s=>Math.Min(width,WidthOf(s)+s.Insets.Horizontal)+(grow.Contains(s)?extra/Math.Max(1,grow.Length):0)).ToArray();
                        if (actionRow && used > width)
                        {
                            int available = Math.Max(segment.Count, width - gap * (segment.Count - 1));
                            int total = sizes.Sum();
                            sizes = sizes.Select(size => Math.Max(1, size * available / total)).ToArray();
                        }
                        int h=segment.Select((s,i)=>HeightOf(s,sizes[i])+s.Insets.Vertical).Max();
                        if (dialogColumnHeight > 0 && y > 0 && y + h > dialogColumnHeight)
                        {
                            usedColumns++;
                            right -= width + S(10);
                            y = 0;
                        }
                        int x = right;
                        for(int i=0;i<segment.Count;i++)
                        {
                            x-=sizes[i];
                            if(apply)
                            {
                                var slot = segment[i];
                                if (page.UsesReportLayout && slot.Item.Control is PetroXPeriodField period && !period.FillWidth)
                                {
                                    bool stack = StackReportPeriod(period, sizes[i] - slot.Insets.Horizontal);
                                    if (period.StackInputs != stack)
                                    {
                                        period.StackInputs = stack;
                                        period.RefreshPeriod();
                                    }
                                }
                                slot.SetBounds(x,y,sizes[i],h);
                            }
                            x-=gap;
                        }
                        y+=h+rowGap;
                        maxBottom = Math.Max(maxBottom,y-rowGap);
                    }
                }
                if(apply)
                {
                    var slots=lines.SelectMany(row=>row).Where(slot=>slot.Included).ToArray();
                    foreach(var note in slots.Where(slot=>slot.Item.Control is PetroXLabeledField f &&
                        f.InputControl is TextBoxBase box && box.Multiline && f.Caption.Contains("ملاحظ")))
                    {
                        int bottom=slots.Where(slot=>slot.Top>=note.Bottom && slot.Left<note.Right && slot.Right>note.Left)
                            .Select(slot=>slot.Top-rowGap).DefaultIfEmpty(y-rowGap).Min();
                        if(bottom>note.Bottom)note.Height=bottom-note.Top;
                    }
                }
                return Math.Max(1,maxBottom);
            }
            finally
            {
                try { if (apply && !before && accountFields == null && currencyInventoryActions == null) AlignNoteCaptions(); }
                finally { arranging=before; }
            }
        }

        private static bool StackReportPeriod(PetroXPeriodField period, int width) => period.MeasurePeriod(false).Width > width;

        private void AlignNoteCaptions()
        {
            var fields = lines.SelectMany(row => row).Where(s => s.Included && s.Item.Control is PetroXLabeledField).ToList();
            foreach (var slot in fields.Where(s => IsMemo(s.Item.Control)))
            {
                var note = (PetroXLabeledField)slot.Item.Control;
                int edge = note.LabelOnRight ? slot.Right : slot.Left;
                var above = fields.Where(s => s.Bottom <= slot.Top && !(s.Item.Control is PetroXPeriodField) &&
                    Math.Abs((note.LabelOnRight ? s.Right : s.Left) - edge) <= S(8))
                    .OrderByDescending(s => s.Bottom).FirstOrDefault();
                if (above != null) note.LabelWidth = ((PetroXLabeledField)above.Item.Control).LabelWidth;
            }
        }

        private static bool IsStretchable(Control c) => c is PetroXLabeledField || c is TextBoxBase || c is ComboBox ||
            c is ListControl || c is TabControl || c is SuperTabControl || c is DataGridView || c is PL.frm_BasicSystemSettings.AccountFieldColumns;
    }
}
