using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using dataAcess.Presentation;

namespace Station_System.PL
{
    public sealed class frm_BasicSystemSettings : dataAcess.BaseForm
    {
        private static frm_BasicSystemSettings instance;
        public static frm_BasicSystemSettings get_frm_BasicSystemSettings
        {
            get { if (instance == null || instance.IsDisposed) instance = new frm_BasicSystemSettings(); return instance; }
        }

        private readonly Dictionary<string, ComboBox> selectors = new Dictionary<string, ComboBox>();
        private readonly Dictionary<string, string> unresolvedSelections = new Dictionary<string, string>();
        private readonly PetroXButton btnSave;
        private readonly PetroXButton btnRefresh;
        private readonly Label lblStatus;
        private readonly ToolTip tips = new ToolTip();
        private readonly NumericUpDown decimalPlaces = new NumericUpDown { Name = "numDisplayDecimalPlaces",
            AccessibleName = "عدد المنازل العشرية للعرض", Minimum = 0, Maximum = 9, Value = 3, Dock = DockStyle.Top, Enabled = false };
        private readonly CheckBox accountSearchMatchAnywhere = new CheckBox { Name = "chkAccountSearchMatchAnywhere",
            Text = "البحث في الحسابات بأي جزء من النص", Checked = true, AutoSize = true, Enabled = false,
            Dock = DockStyle.Fill, Margin = new Padding(5, 4, 5, 4), TextAlign = ContentAlignment.MiddleLeft };
        private bool ready;
        private bool busy;
        private bool bindingAccounts;

        public frm_BasicSystemSettings()
        {
            Name = "frm_BasicSystemSettings";
            Text = "التهيئة الأساسية للنظام";
            Icon = PetroXBrand.Icon;
            Font = PetroXTypography.Create(11f);
            ForeColor = PetroXBrand.Navy;
            BackColor = Color.FromArgb(241, 246, 252);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96f, 96f);
            ClientSize = new Size(990, 742);
            MinimumSize = new Size(790, 570);
            StartPosition = FormStartPosition.CenterParent;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            DoubleBuffered = true;

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, Padding = new Padding(16) };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            Controls.Add(layout);
            layout.Controls.Add(new Label { Text = Text, Dock = DockStyle.Fill, Font = PetroXTypography.Create(21f, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft }, 0, 0);

            var rows = new AccountFieldColumns { Name = "settingsFields", Dock = DockStyle.Top, AutoSize = true };
            var fieldsScroll = new Panel { Name = "settingsScroll", Dock = DockStyle.Fill, AutoScroll = true };
            fieldsScroll.Controls.Add(rows);
            layout.Controls.Add(fieldsScroll, 0, 1);
            foreach (var field in BasicSystemSettingsRepository.GeneralAccountFields) AddAccountField(rows, field);
            decimalPlaces.TabIndex = rows.Controls.Count;
            rows.Controls.Add(new PetroXNumericField(new Label { Text = decimalPlaces.AccessibleName },new[] { decimalPlaces }) { TabIndex = decimalPlaces.TabIndex });
            foreach (var field in BasicSystemSettingsRepository.DifferenceAccountFields) AddAccountField(rows, field);
            foreach (var field in BasicSystemSettingsRepository.AdditionalAccountFields) AddAccountField(rows, field);
            tips.SetToolTip(decimalPlaces, "تُحسب العمليات بالقيم الأصلية، وتُقرّب النتائج عند العرض والطباعة.");
            accountSearchMatchAnywhere.CheckedChanged += delegate { AccountSearchPreferences.MatchAnywhere = accountSearchMatchAnywhere.Checked; };
            accountSearchMatchAnywhere.TabIndex = rows.Controls.Count;
            layout.Controls.Add(accountSearchMatchAnywhere, 0, 2);
            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Padding = new Padding(2, 7, 2, 2) };
            btnSave = new PetroXButton { Name = "btnSave", Text = "حفظ", Primary = true, Width = 160, Height = 44, Enabled = false, TabIndex = rows.Controls.Count + 1 };
            btnRefresh = new PetroXButton { Name = "btnRefresh", Text = "تحديث", Width = 140, Height = 44, TabIndex = rows.Controls.Count + 2 };
            var close = new PetroXButton { Name = "btnClose", Text = "إغلاق", Width = 140, Height = 44, TabIndex = rows.Controls.Count + 3 };
            buttons.Controls.AddRange(new Control[] { btnSave, btnRefresh, close });
            layout.Controls.Add(buttons, 0, 3);
            lblStatus = new Label { Name = "lblStatus", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true, ForeColor = Color.FromArgb(80, 99, 123) };
            layout.Controls.Add(lblStatus, 0, 4);
            btnSave.Click += async delegate { if (!dataAcess.BranchPermissions.Check(this, "Save")) return; await SaveAsync(); };
            btnRefresh.Click += async delegate { await RefreshAsync(); };
            AccountDirectoryUpdates.Watch(this, RefreshAccountChoices);
            close.Click += delegate { Close(); };
            Shown += async delegate { await RefreshAsync(); };
            AcceptButton = btnSave;
            CancelButton = close;
            Controls.Remove(layout);
            var page = new Panel { Name = "menuPageLayout", Dock = DockStyle.Fill, Margin = Padding.Empty };
            layout.Name = "settingsPageContent";
            page.Controls.Add(layout);
            Controls.Add(page);
            Padding = Padding.Empty;
        }

        private void AddAccountField(AccountFieldColumns rows, BasicSystemAccountField field)
        {
            int position = rows.Controls.Count;
            var label = new Label { Text = field.Caption, TextAlign = ContentAlignment.MiddleRight };
            var combo = new ComboBox { Name = "cmb" + field.Column, Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDown,
                DisplayMember = "Display", ValueMember = "Number", IntegralHeight = false, DropDownHeight = 280, Margin = new Padding(5, 2, 5, 2),
                AccessibleName = field.Caption, TabIndex = position, Enabled = false };
            combo.SelectionChangeCommitted += delegate { ResolveSelection(field); };
            combo.SelectedValueChanged += delegate { if (!bindingAccounts) ResolveSelection(field); };
            selectors.Add(field.Column, combo);
            var accountField = new PetroXComboField(label, new[] { combo }) { TabIndex = position };
            accountField.UseVoucherAppearance();
            RecordAccountSuggestions.Attach(combo, field.Caption);
            rows.Controls.Add(accountField);
        }

        internal sealed class AccountFieldColumns : UserControl
        {
            private int Gap => Math.Max(2,4*DeviceDpi/96);
            private int RowGap => Math.Max(1,2*DeviceDpi/96);
            private int RowHeight => Controls.OfType<PetroXLabeledField>().Select(f=>f.MinimumFieldHeight).DefaultIfEmpty(1).Max();
            private int TopInset => Controls.OfType<PetroXLabeledField>().Select(f=>f.Margin.Top).DefaultIfEmpty().Max();
            private int BottomInset => Controls.OfType<PetroXLabeledField>().Select(f=>f.Margin.Bottom).DefaultIfEmpty().Max();

            public override Size GetPreferredSize(Size proposedSize)
            {
                var fields=Controls.OfType<PetroXLabeledField>().ToArray();
                int rows=(fields.Length+1)/2;
                int caption=fields.Select(f=>f.PreferredLabelWidth).DefaultIfEmpty(0).Max();
                return new Size(2*(caption+200*DeviceDpi/96)+Gap, Math.Max(1,rows*(RowHeight+TopInset+BottomInset+RowGap)-RowGap));
            }

            protected override void OnLayout(LayoutEventArgs e)
            {
                base.OnLayout(e);
                var fields=Controls.OfType<PetroXLabeledField>().OrderBy(f=>f.TabIndex).ToArray();
                int width=Math.Max(1,(ClientSize.Width-Gap)/2), height=RowHeight;
                for(int col=0;col<2;col++)
                {
                    var column=fields.Where((f,i)=>i%2==col).ToArray();
                    int caption=column.Select(f=>f.PreferredLabelWidth).DefaultIfEmpty(0).Max();
                    for(int row=0;row<column.Length;row++)
                    {
                        var field=column[row];
                        field.LabelWidth=caption;
                        field.SetBounds(col==0?ClientSize.Width-width:0,row*(height+TopInset+BottomInset+RowGap)+TopInset,width,height);
                    }
                }
            }
        }

        private void SetBusy(bool value)
        {
            busy = value;
            decimalPlaces.Enabled = ready && !value;
            accountSearchMatchAnywhere.Enabled = ready && !value;
            UseWaitCursor = value;
            btnSave.Enabled = ready && !value && unresolvedSelections.Count == 0;
            btnRefresh.Enabled = !value;
            foreach (var combo in selectors.Values) combo.Enabled = ready && !value;
        }

        private async Task RefreshAsync()
        {
            using var operation = dataAcess.Presentation.OperationProgress.Begin(this);
            using var pinnedFields = dataAcess.Presentation.EntryFieldPins.Preserve(this);
            if (busy) return;
            SetBusy(true);
            lblStatus.Text = "جارٍ تحميل التهيئة والحسابات...";
            try
            {
                var data = await Task.Run(() => new { Values = BasicSystemSettingsRepository.Load(), Accounts = BasicSystemSettingsRepository.LoadAccounts() });
                if (IsDisposed) return;
                BindAccountChoices(data.Accounts, data.Values);
                decimalPlaces.Value = int.Parse(data.Values["DisplayDecimalPlaces"]);
                dataAcess.DisplayNumbers.Places = (int)decimalPlaces.Value;
                accountSearchMatchAnywhere.Checked = bool.Parse(data.Values[BasicSystemSettingsRepository.AccountSearchSetting]);
                AccountSearchPreferences.MatchAnywhere = accountSearchMatchAnywhere.Checked;
                ready = true;
                ShowSelectionStatus();
            }
            catch (Exception ex) { if (!IsDisposed) { lblStatus.Text = "تعذر تحميل التهيئة."; MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); } }
            finally { if (!IsDisposed) SetBusy(false); }
        }

        private void RefreshAccountChoices()
        {
            if (!ready || busy) return;
            var values = selectors.ToDictionary(pair => pair.Key, pair => unresolvedSelections.TryGetValue(pair.Key, out var missing)
                ? missing : Convert.ToString(pair.Value.SelectedValue));
            BindAccountChoices(BasicSystemSettingsRepository.LoadAccounts(), values);
            ShowSelectionStatus();
            SetBusy(false);
        }

        private void BindAccountChoices(List<BasicSystemAccount> accounts, Dictionary<string, string> values)
        {
            bindingAccounts = true;
            unresolvedSelections.Clear();
            foreach (var field in BasicSystemSettingsRepository.Fields)
            {
                var options = BasicSystemSettingsRepository.Filter(accounts, field);
                options.Insert(0, new BasicSystemAccount { Id = 0, Number = "", Name = "", Type = "", ParentNumber = "" });
                var combo = selectors[field.Column];
                combo.DataSource = options;
                string number = values[field.Column] ?? "";
                int index = options.FindIndex(a => a.Number == number);
                combo.SelectedIndex = index >= 0 ? index : 0;
                combo.BackColor = Color.White;
                tips.SetToolTip(combo, null);
                if (index < 0 && number.Length > 0)
                {
                    unresolvedSelections[field.Column] = number;
                    combo.BackColor = Color.FromArgb(255, 238, 218);
                    tips.SetToolTip(combo, field.Caption + ": الحساب المحفوظ " + number + " لم يعد ضمن الحسابات المسموحة. اختر حساباً صحيحاً أو اختر «بدون تحديد» لمسحه صراحةً.");
                }
            }
            bindingAccounts = false;
        }

        private async Task SaveAsync()
        {
            using var operation = dataAcess.Presentation.OperationProgress.Begin(this, "جاري تنفيذ العملية ...");
            if (busy || !ready) return;
            if (unresolvedSelections.Count > 0) { ShowSelectionStatus(); return; }
            if (selectors.Any(p => p.Value.SelectedIndex < 0 || p.Value.Text != p.Value.GetItemText(p.Value.SelectedItem)))
            { MessageBox.Show(this, "اختر حساباً من النتائج أو اختر «بدون تحديد» قبل الحفظ.", Text); return; }
            var values = selectors.ToDictionary(p => p.Key, p => p.Value.SelectedValue == null ? null : p.Value.SelectedValue.ToString());
            int places = (int)decimalPlaces.Value;
            bool matchAnywhere = accountSearchMatchAnywhere.Checked;
            values["DisplayDecimalPlaces"] = places.ToString(System.Globalization.CultureInfo.InvariantCulture);
            values[BasicSystemSettingsRepository.AccountSearchSetting] = matchAnywhere.ToString();
            SetBusy(true);
            lblStatus.Text = "جارٍ حفظ التهيئة...";
            try
            {
                await Task.Run(() => BasicSystemSettingsRepository.Save(values));
                dataAcess.DisplayNumbers.Places = places;
                AccountSearchPreferences.MatchAnywhere = matchAnywhere;
                dataAcess.classes.initialClass.AccountDirectorySaved(this);
                foreach (Form open in Application.OpenForms) open.Invalidate(true);
                if (!IsDisposed) lblStatus.Text = "تم حفظ التهيئة الأساسية للنظام.";
            }
            catch (Exception ex) { if (!IsDisposed) { lblStatus.Text = "لم يتم الحفظ."; MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); } }
            finally { if (!IsDisposed) SetBusy(false); }
        }

        private void ResolveSelection(BasicSystemAccountField field)
        {
            if (busy || !unresolvedSelections.Remove(field.Column)) return;
            selectors[field.Column].BackColor = Color.White;
            tips.SetToolTip(selectors[field.Column], null);
            ShowSelectionStatus();
            SetBusy(false);
        }

        private void ShowSelectionStatus()
        {
            lblStatus.Text = unresolvedSelections.Count == 0 ? "يمكن تعديل الحسابات وحفظ التهيئة. الحقول غير المحددة تُحفظ فارغة." :
                "اختر أو امسح الحسابات غير المتاحة قبل الحفظ: " + string.Join("؛ ", BasicSystemSettingsRepository.Fields
                    .Where(f => unresolvedSelections.ContainsKey(f.Column)).Select(f => f.Caption + " (" + unresolvedSelections[f.Column] + ")"));
            tips.SetToolTip(lblStatus, lblStatus.Text);
        }

        protected override void Dispose(bool disposing)
        { if (disposing) tips.Dispose(); base.Dispose(disposing); }
    }
}
