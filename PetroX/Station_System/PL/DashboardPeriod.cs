using dataAcess;
using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Station_System.PL
{
    public enum DashboardPeriodKind { ThroughDay, Day, Month, Year, Range }
    public sealed class DashboardPeriod
    {
        public DashboardPeriodKind Kind { get; set; }
        public DateTime Date { get; set; }
        public DateTime From { get; set; }
        public DateTime To { get; set; }
        public bool IncludeAllRevenueExpenses { get; set; }
        public static DashboardPeriod Today() { return new DashboardPeriod { Kind = DashboardPeriodKind.Day, Date = DateTime.Today, From = DateTime.Today, To = DateTime.Today, IncludeAllRevenueExpenses = false }; }
        public DashboardPeriod Copy()
        {
            return new DashboardPeriod { Kind = Kind, Date = Date, From = From, To = To, IncludeAllRevenueExpenses = IncludeAllRevenueExpenses };
        }
        public DateTime Start
        {
            get { return Kind == DashboardPeriodKind.ThroughDay ? DateTime.MinValue : Kind == DashboardPeriodKind.Month ? new DateTime(Date.Year, Date.Month, 1) : Kind == DashboardPeriodKind.Year ? new DateTime(Date.Year, 1, 1) : Kind == DashboardPeriodKind.Range ? From.Date : Date.Date; }
        }
        public DateTime End
        {
            get { return Kind == DashboardPeriodKind.Month ? new DateTime(Date.Year, Date.Month, System.DateTime.DaysInMonth(Date.Year, Date.Month)) : Kind == DashboardPeriodKind.Year ? new DateTime(Date.Year, 12, 31) : Kind == DashboardPeriodKind.Range ? To.Date : Date.Date; }
        }
        public string Caption
        {
            get
            {
                var c = CultureInfo.InvariantCulture;
                if (Kind == DashboardPeriodKind.ThroughDay) return "حتى يوم " + BusinessDate.Display(End);
                if (Kind == DashboardPeriodKind.Month) return "خلال شهر " + Date.ToString("yyyy/MM", c);
                if (Kind == DashboardPeriodKind.Year) return "خلال سنة " + Date.ToString("yyyy", c);
                if (Kind == DashboardPeriodKind.Range) return "من " + BusinessDate.Display(Start) + " إلى " + BusinessDate.Display(End);
                return "خلال يوم " + BusinessDate.Display(Date);
            }
        }
    }

    public sealed class DashboardPeriodDialog :dataAcess.BaseForm
    {
        private readonly ComboBox kind;
        private readonly DateTimePicker date, from, to;
        private readonly Label dateLabel, fromLabel, toLabel, error;
        private readonly CheckBox includeAllRevenueExpenses;
        public DashboardPeriod Selection { get; private set; }
        public DashboardPeriodDialog(DashboardPeriod current, bool dark)
        {
            current = current ?? DashboardPeriod.Today();
            Text = "تحديد فترة الإحصائية";
            Icon = PetroXBrand.Icon;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96, 96);
            ClientSize = new Size(420, 366);
            RightToLeft = RightToLeft.Yes;
            Font = PetroXTypography.Create(11);
            BackColor = dark ? PetroXBrand.Navy : Color.FromArgb(241, 246, 252);
            ForeColor = dark ? Color.White : PetroXBrand.Navy;
            var title = new Label { Text = "تاريخ ونوع العرض", Font = PetroXTypography.Create(16, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight, Bounds = new Rectangle(20, 10, 380, 38) };
            kind = new ComboBox { Name = "periodKind", DropDownStyle = ComboBoxStyle.DropDownList, DrawMode = DrawMode.OwnerDrawFixed, ItemHeight = 24, ForeColor = PetroXBrand.Navy, BackColor = Color.White, Bounds = new Rectangle(22, 57, 376, 32), TabIndex = 0 };
            kind.DrawItem += delegate(object sender, DrawItemEventArgs e)
            {
                e.DrawBackground();
                if (e.Index >= 0) TextRenderer.DrawText(e.Graphics, kind.Items[e.Index].ToString(), kind.Font, e.Bounds,
                    (e.State & DrawItemState.Selected) != 0 ? SystemColors.HighlightText : PetroXBrand.Navy,
                    TextFormatFlags.Right | TextFormatFlags.RightToLeft | TextFormatFlags.VerticalCenter);
                e.DrawFocusRectangle();
            };
            kind.Items.AddRange(new object[] { "حتى يوم", "خلال يوم", "خلال شهر", "خلال سنة", "خلال الفترة من إلى" });
            date = Picker("periodDate", 128, current.Date);
            from = Picker("periodFrom", 128, current.From);
            to = Picker("periodTo", 128, current.To);
            date.TabIndex = 1; from.TabIndex = 2; to.TabIndex = 3;
            from.Width = to.Width = 184; from.Left = 214; to.Left = 22;
            fromLabel = new Label { Text = "من", TextAlign = ContentAlignment.MiddleRight, Bounds = new Rectangle(214, 98, 184, 25) };
            toLabel = new Label { Text = "إلى", TextAlign = ContentAlignment.MiddleRight, Bounds = new Rectangle(22, 98, 184, 25) };
            dateLabel = new Label { Text = "تاريخ العرض", TextAlign = ContentAlignment.MiddleRight, Bounds = new Rectangle(22, 98, 376, 25) };
            includeAllRevenueExpenses = new CheckBox
            {
                Name = "includeAllRevenueExpenses", Text = "عرض كافة الإيرادات والمصروفات",
                AccessibleName = "عرض كافة الإيرادات والمصروفات",
                Checked = current.IncludeAllRevenueExpenses, CheckAlign = ContentAlignment.MiddleRight,
                TextAlign = ContentAlignment.MiddleRight, Bounds = new Rectangle(22, 183, 376, 34), TabIndex = 4
            };
            error = new Label { TextAlign = ContentAlignment.MiddleRight, ForeColor = Color.FromArgb(255, 151, 117), Bounds = new Rectangle(22, 226, 376, 36) };
            var show = new PetroXButton { Name = "showPeriod", Text = "عرض", Primary = true, Bounds = new Rectangle(214, 281, 184, 47), TabIndex = 5 };
            var cancel = new PetroXButton { Text = "إلغاء", DialogResult = DialogResult.Cancel, Bounds = new Rectangle(22, 281, 184, 47), TabIndex = 6 };
            show.Click += Apply_Click;
            kind.SelectedIndexChanged += delegate { SetDateMode(); };
            Controls.AddRange(new Control[] { title, kind, dateLabel, date, fromLabel, toLabel, from, to, includeAllRevenueExpenses, error, show, cancel });
            AcceptButton = show; CancelButton = cancel;
            kind.SelectedIndex = (int)current.Kind;
        }
        private static DateTimePicker Picker(string name, int top, DateTime value)
        {
            return new DateTimePicker { Name = name, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Bounds = new Rectangle(22, top, 376, 30), Value = value < new DateTime(1753, 1, 1) ? DateTime.Today : value };
        }
        private void SetDateMode()
        {
            bool range = kind.SelectedIndex == (int)DashboardPeriodKind.Range;
            date.Visible = dateLabel.Visible = !range;
            from.Visible = to.Visible = fromLabel.Visible = toLabel.Visible = range;
            date.CustomFormat = kind.SelectedIndex == 2 ? "yyyy/MM" : kind.SelectedIndex == 3 ? "yyyy" : "dd/MM/yyyy";
            date.ShowUpDown = kind.SelectedIndex == 2 || kind.SelectedIndex == 3;
            error.Text = "";
        }
        private void Apply_Click(object sender, EventArgs e)
        {
            var selected = new DashboardPeriod { Kind = (DashboardPeriodKind)kind.SelectedIndex, Date = date.Value.Date, From = from.Value.Date, To = to.Value.Date, IncludeAllRevenueExpenses = includeAllRevenueExpenses.Checked };
            if (selected.Start > selected.End) { error.Text = "يجب أن يكون تاريخ البداية قبل تاريخ النهاية أو مساويًا له."; return; }
            Selection = selected;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
