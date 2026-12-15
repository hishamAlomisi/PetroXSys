using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Station_System.PL
{
    public sealed class frm_DisplaySettings : dataAcess.BaseForm
    {
        private sealed class CompactActionButton : Button
        {
            protected override void OnPaint(PaintEventArgs e)
            {
                Color back = Enabled ? BackColor : SystemColors.Control;
                using (var brush = new SolidBrush(back)) e.Graphics.FillRectangle(brush, ClientRectangle);
                using (var pen = new Pen(FlatAppearance.BorderColor.IsEmpty ? SystemColors.ControlDark : FlatAppearance.BorderColor))
                    e.Graphics.DrawRectangle(pen, 0, 0, Math.Max(0, Width - 1), Math.Max(0, Height - 1));
                var content = new Rectangle(Padding.Left, Padding.Top, Math.Max(0, Width - Padding.Horizontal), Math.Max(0, Height - Padding.Vertical));
                var textSize = TextRenderer.MeasureText(Text, Font, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
                int imageWidth = Image == null ? 0 : Image.Width;
                int left = content.Left + Math.Max(1, (content.Width - textSize.Width - imageWidth) / 2);
                if (Image != null)
                {
                    int imageLeft = RightToLeft == RightToLeft.Yes ? left + textSize.Width : left;
                    e.Graphics.DrawImage(Image, new Rectangle(imageLeft, content.Top + (content.Height - Image.Height) / 2, Image.Width, Image.Height));
                    if (RightToLeft != RightToLeft.Yes) left += imageWidth;
                }
                TextRenderer.DrawText(e.Graphics, Text, Font, new Rectangle(left, content.Top + 1, Math.Max(0, Math.Min(textSize.Width, content.Right - left - 1)), Math.Max(0, content.Height - 2)),
                    Enabled ? ForeColor : SystemColors.GrayText, TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter);
                if (Focused && ShowFocusCues && Width > 4 && Height > 4) ControlPaint.DrawFocusRectangle(e.Graphics, new Rectangle(2, 2, Width - 4, Height - 4));
            }
        }

        private sealed class StyleEditor
        {
            internal DisplayElement Element;
            internal ComboBox Family;
            internal NumericUpDown Size;
            internal ComboBox Weight;
            internal Button Foreground;
            internal Button Background;
            internal ComboBox Alignment;
            internal Button Spacing;
            internal string Caption;
        }

        private readonly List<StyleEditor> editors = new List<StyleEditor>();
        private readonly TableLayoutPanel styleRows;
        private readonly ToolTip colorDetails = new ToolTip();
        private readonly Dictionary<Control, Font> sampleFonts = new Dictionary<Control, Font>();
        private Font gridHeaderFont;
        private Font gridCellFont;
        private readonly Label status;
        private readonly Button screenColor;
        private readonly Button gridColor;
        private readonly Button fieldBorderColor;
        private readonly Button save;
        private readonly Button reset;
        private readonly NumericUpDown screenDesignPercent;
        private readonly Panel preview;
        private readonly Label previewTitle;
        private readonly Label previewLabel;
        private readonly TextBox previewText;
        private readonly ComboBox previewCombo;
        private readonly DateTimePicker previewDate;
        private readonly DataGridView previewGrid;
        private readonly Button previewButton;
        private readonly TableLayoutPanel previewSamples;
        private readonly PetroXHeader previewHeader;
        private readonly string draftDatabaseKey;
        private DisplayPreferences draft;
        private long draftRevision;
        private bool loading;
        private bool dirty;
        private bool saving;

        public frm_DisplaySettings()
        {
            Name = "frm_DisplaySettings";
            Text = "إعدادات العرض";
            Icon = PetroXBrand.Icon;
            Font = new Font("Segoe UI", 9f);
            BackColor = SystemColors.Control;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96f, 96f);
            ClientSize = new Size(1010, 520);
            MinimumSize = Size.Empty;
            StartPosition = FormStartPosition.CenterParent;

            var shell = new TableLayoutPanel { Name = "displayShell", Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4,
                Padding = Padding.Empty, Margin = Padding.Empty };
            shell.SuspendLayout();
            shell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            shell.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            shell.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            shell.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            shell.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Controls.Add(shell);
            shell.Controls.Add(new Label { Text = "إعدادات العرض — الخطوط والألوان والمحاذاة والمسافات", Dock = DockStyle.Fill, AutoSize = true, Margin = Padding.Empty,
                TextAlign = ContentAlignment.MiddleLeft, Font = new Font(Font, FontStyle.Bold) }, 0, 0);

            var tabs = new TabControl { Dock = DockStyle.Fill, Name = "displayTabs", Margin = Padding.Empty };
            shell.Controls.Add(tabs, 0, 1);
            var settingsTab = new TabPage("تنسيق العناصر") { BackColor = BackColor, AutoScroll = true };
            var previewTab = new TabPage("المعاينة") { BackColor = BackColor };
            var headerTab = new TabPage("معاينة الشريط العلوي") { BackColor = BackColor };
            tabs.TabPages.AddRange(new[] { settingsTab, previewTab, headerTab });
            var headerPreviewShell = new Panel { Dock = DockStyle.Fill, Tag = "PetroX.DisplayPreview", Padding = new Padding(8) };
            previewHeader = new PetroXHeader { Name = "displayHeaderPreview", Dock = DockStyle.Top };
            var sampleMenu = new MenuStrip();
            sampleMenu.Items.Add(new ToolStripMenuItem("تهيئة") { Name = "ts4" });
            sampleMenu.Items.Add(new ToolStripMenuItem("الحسابات") { Name = "ts5" });
            sampleMenu.Items.Add(new ToolStripMenuItem("التقارير") { Name = "ts6" });
            previewHeader.Menu = sampleMenu;
            headerPreviewShell.Controls.Add(previewHeader);
            headerPreviewShell.Controls.Add(new Label { Dock = DockStyle.Bottom, Height = 50,
                Text = "خلفية الشريط العلوي تشمل القوائم والشعار والبحث والإشعارات والتاريخ والوقت. هذه معاينة؛ يعتمد التغيير عند الحفظ.",
                TextAlign = ContentAlignment.MiddleLeft });
            headerTab.Controls.Add(headerPreviewShell);

            var rows = styleRows = new TableLayoutPanel { Name = "displayStyleEditors", Dock = DockStyle.Top, AutoSize = true,
                ColumnCount = 8, RowCount = 15, Padding = Padding.Empty, Margin = Padding.Empty };
            rows.SuspendLayout();
            rows.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23));
            rows.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28));
            rows.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 72));
            rows.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15));
            rows.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17));
            rows.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17));
            rows.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 136));
            rows.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 46));
            settingsTab.Controls.Add(rows);
            rows.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            rows.Controls.Add(Caption("خلفية الشاشات"), 0, 0);
            screenColor = ColorButton("screenBackground");
            screenColor.Click += delegate { if (!dataAcess.BranchPermissions.Check(this, "ScreenColor")) return; PickColor(screenColor); };
            rows.Controls.Add(screenColor, 1, 0);
            rows.SetColumnSpan(screenColor, 2);
            var reference = Caption("القيم الافتراضية مأخوذة من البيع اليومي — إدخال سريع");
            rows.Controls.Add(reference, 3, 0);
            rows.SetColumnSpan(reference, 5);
            rows.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            rows.Controls.Add(Caption("خلفية جدول البيانات"), 0, 1);
            gridColor = ColorButton("gridBackground");
            gridColor.Click += delegate { if (!dataAcess.BranchPermissions.Check(this, "GridColor")) return; PickColor(gridColor); };
            rows.Controls.Add(gridColor, 1, 1); rows.SetColumnSpan(gridColor, 2);
            var gridHint = Caption("لون المساحة الخالية من السجلات داخل الجدول");
            rows.Controls.Add(gridHint, 3, 1); rows.SetColumnSpan(gridHint, 5);
            rows.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            rows.Controls.Add(Caption("إطار الحقل"), 0, 2);
            fieldBorderColor = ColorButton("fieldBorder");
            fieldBorderColor.Click += delegate { if (!dataAcess.BranchPermissions.Check(this, "FieldColor")) return; PickColor(fieldBorderColor); };
            rows.Controls.Add(fieldBorderColor, 1, 2); rows.SetColumnSpan(fieldBorderColor, 2);
            var borderHint = Caption("الإطار المشترك للتسمية وحقل الإدخال");
            rows.Controls.Add(borderHint, 3, 2); rows.SetColumnSpan(borderHint, 5);
            rows.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            rows.Controls.Add(Caption("ضغط تصميم الشاشات بنسبة"), 0, 3);
            screenDesignPercent = new NumericUpDown { Name = "screenDesignPercent", Minimum = 1, Maximum = 100,
                DecimalPlaces = 0, Increment = 1, Dock = DockStyle.Fill, Margin = Padding.Empty,
                TextAlign = HorizontalAlignment.Center, RightToLeft = RightToLeft.No,
                AccessibleName = "ضغط تصميم الشاشات بنسبة بالمئة" };
            screenDesignPercent.ValueChanged += delegate { Edited(); };
            rows.Controls.Add(screenDesignPercent, 1, 3); rows.SetColumnSpan(screenDesignPercent, 2);
            var designHint = Caption("100% التصميم الأصلي؛ 80% يصغّر أحجام الشاشات وعناصرها. لا يشمل الشاشة الرئيسية وقوائمها.");
            rows.Controls.Add(designHint, 3, 3); rows.SetColumnSpan(designHint, 5);
            rows.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            string[] headers = { "العنصر", "نوع الخط", "الحجم", "نمط الخط", "لون النص", "لون الخلفية", "المحاذاة الأفقية", "هوامش" };
            for (int col = 0; col < headers.Length; col++)
            {
                var label = Caption(headers[col]);
                label.Font = new Font(Font, FontStyle.Bold);
                rows.Controls.Add(label, col, 4);
            }
            string[] families;
            using (var fonts = new InstalledFontCollection()) families = fonts.Families.Select(f => f.Name).OrderBy(n => n).ToArray();
            if (!families.Contains("Tajawal")) families = families.Concat(new[] { "Tajawal" }).OrderBy(n => n).ToArray();
            var kinds = new[] { DisplayElement.Title, DisplayElement.Label, DisplayElement.TextBox, DisplayElement.ComboBox,
                DisplayElement.GridHeader, DisplayElement.GridCell, DisplayElement.DateTime, DisplayElement.MainMenu, DisplayElement.Button };
            string[] captions = { "العناوين", "تسميات الحقول", "مربعات النص", "القوائم المنسدلة", "عناوين أعمدة الجداول", "خلايا سجلات الجداول", "حقول التواريخ", "شريط القوائم العلوي", "الأزرار" };
            for (int index = 0; index < kinds.Length; index++)
            {
                int row = index + 5;
                rows.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
                var editor = new StyleEditor { Element = kinds[index], Caption = captions[index] };
                rows.Controls.Add(Caption(captions[index]), 0, row);
                editor.Family = new ComboBox { Name = "font" + kinds[index], DropDownStyle = ComboBoxStyle.DropDownList,
                    Dock = DockStyle.Fill, Margin = Padding.Empty, AccessibleName = "نوع خط " + captions[index],
                    RightToLeft = RightToLeft.No, IntegralHeight = false, DropDownHeight = 240 };
                editor.Family.Items.AddRange(families);
                editor.Size = new NumericUpDown { Name = "size" + kinds[index], Minimum = 7, Maximum = 18,
                    DecimalPlaces = 2, Increment = .25m, Dock = DockStyle.Fill, Margin = Padding.Empty,
                    AccessibleName = "حجم خط " + captions[index] };
                editor.Weight = new ComboBox { Name = "style" + kinds[index], DropDownStyle = ComboBoxStyle.DropDownList,
                    Dock = DockStyle.Fill, Margin = Padding.Empty, AccessibleName = "نمط خط " + captions[index] };
                editor.Weight.Items.AddRange(new object[] { "عادي", "عريض", "مائل", "عريض مائل" });
                editor.Foreground = ColorButton("fore" + kinds[index]);
                editor.Background = ColorButton("back" + kinds[index]);
                if (kinds[index] == DisplayElement.Title || kinds[index] == DisplayElement.Label)
                {
                    var transparency = new ContextMenuStrip();
                    transparency.Items.Add("خلفية شفافة", null, delegate { SetColor(editor.Background, Color.Transparent.ToArgb()); Edited(); });
                    editor.Background.ContextMenuStrip = transparency;
                }
                editor.Foreground.AccessibleName = "لون نص " + captions[index];
                editor.Background.AccessibleName = "لون خلفية " + captions[index];
                editor.Family.SelectedIndexChanged += delegate { Edited(); };
                editor.Size.ValueChanged += delegate { Edited(); };
                editor.Weight.SelectedIndexChanged += delegate { Edited(); };
                editor.Foreground.Click += delegate { if (!dataAcess.BranchPermissions.Check(this, "Foreground")) return; PickColor(editor.Foreground); };
                editor.Background.Click += delegate { if (!dataAcess.BranchPermissions.Check(this, "Background")) return; PickColor(editor.Background); };
                rows.Controls.Add(editor.Family, 1, row);
                rows.Controls.Add(editor.Size, 2, row);
                rows.Controls.Add(editor.Weight, 3, row);
                rows.Controls.Add(editor.Foreground, 4, row);
                rows.Controls.Add(editor.Background, 5, row);
                if (editor.Element == DisplayElement.Label)
                {
                    editor.Alignment = new ComboBox { Name = "fieldLabelAlignment", DropDownStyle = ComboBoxStyle.DropDownList,
                        Dock = DockStyle.Fill, Margin = Padding.Empty, AccessibleName = "المحاذاة الأفقية لتسميات الحقول" };
                    editor.Alignment.Items.AddRange(new object[] { "باتجاه الحقل", "يسار", "وسط", "يمين" });
                    editor.Alignment.SelectedIndexChanged += delegate { Edited(); };
                    rows.Controls.Add(editor.Alignment, 6, row);
                }
                editor.Spacing = new Button { Name = "spacing" + editor.Element, Dock = DockStyle.Fill,
                    Margin = Padding.Empty, Padding = Padding.Empty, FlatStyle = FlatStyle.Flat,
                    Image = SpacingIcon(), AccessibleName = "الهوامش والمسافة الداخلية لـ" + captions[index] };
                colorDetails.SetToolTip(editor.Spacing, "ضبط الهوامش الخارجية والمسافة الداخلية: " + captions[index]);
                editor.Spacing.Click += delegate { if (!dataAcess.BranchPermissions.Check(this, "Spacing")) return; EditSpacing(editor); };
                rows.Controls.Add(editor.Spacing, 7, row);
                editors.Add(editor);
            }
            rows.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            var hint = Caption("الإحصائية لها تنسيق مستقل. زر الفأرة الأيمن على خلفية العنوان أو التسمية يتيح اختيار خلفية شفافة.");
            rows.Controls.Add(hint, 0, kinds.Length + 5);
            rows.SetColumnSpan(hint, 8);

            preview = new Panel { Name = "displayPreview", Tag = "PetroX.DisplayPreview", Dock = DockStyle.Fill, Padding = Padding.Empty };
            previewTab.Controls.Add(preview);
            var samples = previewSamples = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 6,
                Margin = Padding.Empty, Padding = Padding.Empty };
            samples.SuspendLayout();
            samples.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            samples.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            samples.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            samples.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            samples.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            samples.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            samples.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            samples.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            preview.Controls.Add(samples);
            previewTitle = new Label { Text = "عنوان الشاشة", Dock = DockStyle.Fill, AutoSize = true, Margin = Padding.Empty, TextAlign = ContentAlignment.MiddleLeft };
            samples.Controls.Add(previewTitle, 0, 0); samples.SetColumnSpan(previewTitle, 2);
            previewLabel = new Label { Text = "المبلغ", Margin = Padding.Empty, TextAlign = ContentAlignment.MiddleCenter };
            previewText = new TextBox { Text = "نص تجريبي 1,250.00", BorderStyle = BorderStyle.None, Margin = Padding.Empty };
            var textField = PreviewField(previewLabel, previewText);
            samples.Controls.Add(textField, 0, 1); samples.SetColumnSpan(textField, 2);
            previewCombo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat, Margin = Padding.Empty };
            previewCombo.Items.AddRange(new object[] { "اختيار تجريبي", "اختيار آخر" }); previewCombo.SelectedIndex = 0;
            previewDate = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Margin = Padding.Empty };
            samples.Controls.Add(PreviewField(new Label { Text = "العملة", TextAlign = ContentAlignment.MiddleCenter }, previewCombo), 0, 2);
            samples.Controls.Add(PreviewField(new Label { Text = "التاريخ", TextAlign = ContentAlignment.MiddleCenter }, previewDate), 1, 2);
            previewButton = ActionButton("حفظ", "previewButton");
            previewButton.Image = PetroXIcons.Create("save", 16, SystemColors.ControlText);
            previewButton.TextImageRelation = TextImageRelation.ImageBeforeText;
            samples.Controls.Add(previewButton, 0, 3); samples.SetColumnSpan(previewButton, 2);
            previewGrid = new DataGridView { Dock = DockStyle.Fill, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, EnableHeadersVisualStyles = false,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
                BackgroundColor = SystemColors.Window, Margin = Padding.Empty };
            previewGrid.Columns.Add("material", "المادة"); previewGrid.Columns.Add("amount", "المبلغ");
            previewGrid.Rows.Add("بنزين", "1,250.00"); previewGrid.Rows.Add("ديزل", "2,500.00");
            previewGrid.CellPainting += delegate(object sender, DataGridViewCellPaintingEventArgs args)
            {
                if (draft == null) return;
                var style = args.RowIndex < 0 || args.ColumnIndex < 0 ? draft.GridHeader : draft.GridCell;
                var margin = style.GetMargin(PetroXDpi.ScaleFactor);
                if (margin == Padding.Empty) return;
                args.Paint(args.CellBounds, DataGridViewPaintParts.All);
                PetroXDisplay.DrawCellMargins(args.Graphics, args.CellBounds, margin, previewGrid.BackgroundColor);
                args.Handled = true;
            };
            samples.Controls.Add(previewGrid, 0, 4); samples.SetColumnSpan(previewGrid, 2);
            var previewHint = Caption("انقر الحقول لتجربة لون التركيز؛ مغادرة الحقل تعيد الخلفية المحددة.");
            samples.Controls.Add(previewHint, 0, 5); samples.SetColumnSpan(previewHint, 2);
            var support = new Label { Name = "displaySupport", Dock = DockStyle.Bottom, Height = 43,
                Text = "ترتيب الحقول محفوظ، والجدول يشغل المساحة المتبقية. يتكيف الارتفاع مع الخط وتكبير ويندوز.",
                TextAlign = ContentAlignment.MiddleLeft, Padding = Padding.Empty };
            previewTab.Controls.Add(support);
            support.SendToBack();
            previewText.Enter += delegate { previewText.BackColor = Color.LightSkyBlue; };
            previewText.Leave += delegate { previewText.BackColor = Color.FromArgb(draft.TextBox.BackArgb); };
            previewCombo.Enter += delegate { previewCombo.BackColor = Color.LightSkyBlue; };
            previewCombo.Leave += delegate { previewCombo.BackColor = Color.FromArgb(draft.ComboBox.BackArgb); };

            status = Caption(""); status.Name = "displayStatus"; status.AutoSize = true;
            shell.Controls.Add(status, 0, 2);
            var actions = new FlowLayoutPanel { Name = "displayActions", Dock = DockStyle.Fill, AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink, FlowDirection = FlowDirection.RightToLeft,
                WrapContents = true, Padding = Padding.Empty, Margin = Padding.Empty };
            save = ActionButton("حفظ وتطبيق", "saveDisplay");
            reset = ActionButton("استعادة الافتراضي", "resetDisplay");
            var close = ActionButton("إغلاق", "closeDisplay");
            actions.Controls.AddRange(new Control[] { save, reset, close });
            shell.Controls.Add(actions, 0, 3);
            save.Click += async delegate { if (!dataAcess.BranchPermissions.Check(this, "Save")) return; await SaveAsync(); };
            reset.Click += delegate { if (!dataAcess.BranchPermissions.Check(this, "Reset")) return; LoadDraft(DisplayPreferences.CreateDefaults()); dirty = true; status.Text = "تمت استعادة القيم الافتراضية في المعاينة. اضغط حفظ وتطبيق لاعتمادها."; };
            close.Click += delegate { Close(); };
            AcceptButton = save; CancelButton = close;
            draftDatabaseKey = DisplaySettingsRepository.DatabaseKey;
            draftRevision = PetroXDisplay.SharedRevision;
            LoadDraft(PetroXDisplay.Current);
            samples.ResumeLayout(true);
            rows.ResumeLayout(true);
            shell.ResumeLayout(true);
            if (!string.IsNullOrEmpty(PetroXDisplay.SharedSettingsError)) status.Text = PetroXDisplay.SharedSettingsError;
            FormClosing += delegate(object sender, FormClosingEventArgs args)
            {
                if (args.CloseReason != CloseReason.UserClosing) return;
                if (saving) { args.Cancel = true; return; }
                if (!dirty) return;
                args.Cancel = MessageBox.Show(this, "توجد تغييرات لم تُحفظ. هل تريد إغلاق الشاشة وتجاهلها؟", Text,
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes;
            };
        }

        private Label Caption(string text)
        {
            return new Label { Text = text, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Margin = Padding.Empty };
        }

        private static PetroXLabeledField PreviewField(Label label, Control input)
        {
            PetroXLabeledField field = input is ComboBox ? (PetroXLabeledField)new PetroXComboField(label, new[] { input })
                : input is DateTimePicker ? new PetroXDateField(label, new[] { input })
                : input is NumericUpDown ? new PetroXNumericField(label, new[] { input })
                : new PetroXTextField(label, new[] { input });
            field.Name = "previewField";
            field.Dock = DockStyle.Fill; field.AutoSize = true;
            field.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            return field;
        }

        private static Button ColorButton(string name)
        {
            return new Button { Name = name, Dock = DockStyle.Fill, Margin = Padding.Empty, Padding = Padding.Empty, FlatStyle = FlatStyle.Flat,
                UseVisualStyleBackColor = false, RightToLeft = RightToLeft.No };
        }

        private static Image SpacingIcon()
        {
            var icon = new Bitmap(20, 20);
            using (Graphics graphics = Graphics.FromImage(icon))
            using (var pen = new Pen(Color.FromArgb(6, 76, 78), 1.4f))
            {
                graphics.DrawRectangle(pen, 2, 2, 15, 15);
                pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                graphics.DrawRectangle(pen, 6, 6, 7, 7);
                pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Solid;
                graphics.DrawLine(pen, 9, 0, 9, 4); graphics.DrawLine(pen, 9, 15, 9, 19);
                graphics.DrawLine(pen, 0, 9, 4, 9); graphics.DrawLine(pen, 15, 9, 19, 9);
            }
            return icon;
        }

        private void EditSpacing(StyleEditor editor)
        {
            using (var dialog = new DisplaySpacingDialog(editor.Caption, draft.GetStyle(editor.Element),
                editor.Element == DisplayElement.Button ? (bool?)draft.ButtonFillAvailableSpace : null))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                var style = draft.GetStyle(editor.Element);
                var value = dialog.Result;
                style.MarginLeft = value.MarginLeft; style.MarginTop = value.MarginTop;
                style.MarginRight = value.MarginRight; style.MarginBottom = value.MarginBottom;
                style.PaddingLeft = value.PaddingLeft; style.PaddingTop = value.PaddingTop;
                style.PaddingRight = value.PaddingRight; style.PaddingBottom = value.PaddingBottom;
                if (editor.Element == DisplayElement.Button) draft.ButtonFillAvailableSpace = dialog.FillAvailableSpace;
                Edited();
            }
        }

        private Button ActionButton(string text, string name)
        {
            if (name != "previewButton")
                return new Button { Name = name, Text = text, AutoSize = false,
                    FlatStyle = FlatStyle.Flat, UseVisualStyleBackColor = false, Font = Font };
            var button = new CompactActionButton { Name = name, Text = text, Margin = Padding.Empty, Padding = Padding.Empty,
                FlatStyle = FlatStyle.Flat, UseVisualStyleBackColor = false, Font = Font };
            button.Size = TextRenderer.MeasureText(text, button.Font, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPadding) + new Size(2, 2);
            return button;
        }

        private static void SetColor(Button button, int argb)
        {
            var color = Color.FromArgb(argb);
            button.Tag = color.ToArgb();
            button.BackColor = color.A == 0 ? SystemColors.Control : color;
            button.ForeColor = color.A == 0 ? SystemColors.ControlText : color.GetBrightness() < .52f ? Color.White : Color.Black;
            button.Text = color.A == 0 ? "شفاف" : "#" + color.R.ToString("X2") + color.G.ToString("X2") + color.B.ToString("X2");
        }

        private void PickColor(Button button)
        {
            using (var picker = new ColorDialog { Color = Color.FromArgb((int)button.Tag), FullOpen = true })
            {
                if (picker.ShowDialog(this) != DialogResult.OK) return;
                SetColor(button, picker.Color.ToArgb());
                Edited();
            }
        }

        private void LoadDraft(DisplayPreferences value)
        {
            loading = true;
            styleRows.SuspendLayout();
            try
            {
                draft = value.Clone();
                screenDesignPercent.Value = draft.ScreenDesignPercent;
                SetColor(screenColor, draft.ScreenBackArgb);
                SetColor(gridColor, draft.GridBackArgb);
                SetColor(fieldBorderColor, draft.FieldBorderArgb);
                foreach (var editor in editors)
                {
                    var style = draft.GetStyle(editor.Element);
                    if (!editor.Family.Items.Contains(style.FontFamily)) editor.Family.Items.Add(style.FontFamily);
                    editor.Family.SelectedItem = style.FontFamily;
                    editor.Size.Value = Math.Max(editor.Size.Minimum, Math.Min(editor.Size.Maximum, (decimal)style.FontSize));
                    editor.Weight.SelectedIndex = ((style.FontStyle & FontStyle.Bold) != 0 ? 1 : 0) + ((style.FontStyle & FontStyle.Italic) != 0 ? 2 : 0);
                    if (editor.Alignment != null) editor.Alignment.SelectedIndex = (int)draft.FieldLabelAlignment;
                    SetColor(editor.Foreground, style.ForeArgb); SetColor(editor.Background, style.BackArgb);
                }
                dirty = false;
                status.Text = "نطاق الخط 7–18 نقطة. راجع المعاينة ثم اضغط حفظ وتطبيق.";
            }
            finally { styleRows.ResumeLayout(false); loading = false; }
            RefreshPreview();
        }

        private void Edited()
        {
            if (loading) return;
            draft.ScreenBackArgb = (int)screenColor.Tag;
            draft.GridBackArgb = (int)gridColor.Tag;
            draft.FieldBorderArgb = (int)fieldBorderColor.Tag;
            draft.ScreenDesignPercent = (int)screenDesignPercent.Value;
            foreach (var editor in editors)
            {
                var style = draft.GetStyle(editor.Element);
                if (editor.Element == DisplayElement.Button &&
                    (style.ForeArgb != (int)editor.Foreground.Tag || style.BackArgb != (int)editor.Background.Tag))
                    draft.ButtonColorsConfigured = true;
                style.FontFamily = Convert.ToString(editor.Family.SelectedItem);
                style.FontSize = (float)editor.Size.Value;
                style.FontStyle = (editor.Weight.SelectedIndex % 2 == 1 ? FontStyle.Bold : FontStyle.Regular) |
                    (editor.Weight.SelectedIndex >= 2 ? FontStyle.Italic : FontStyle.Regular);
                style.ForeArgb = (int)editor.Foreground.Tag; style.BackArgb = (int)editor.Background.Tag;
                if (editor.Alignment != null && editor.Alignment.SelectedIndex >= 0)
                    draft.FieldLabelAlignment = (FieldLabelAlignment)editor.Alignment.SelectedIndex;
            }
            dirty = true;
            status.Text = "تغييرات في المعاينة؛ لم تُحفظ بعد.";
            RefreshPreview();
        }

        private static Font MakeFont(DisplayStyle style)
        {
            return style.CreateFont();
        }

        private static bool Matches(Font font, DisplayStyle style)
        {
            return font != null && string.Equals(font.FontFamily.Name, style.FontFamily, StringComparison.OrdinalIgnoreCase) &&
                Math.Abs(font.SizeInPoints - style.FontSize) < .0001f && font.Style == style.FontStyle;
        }

        private void ApplySample(Control control, DisplayStyle style)
        {
            Font previous;
            sampleFonts.TryGetValue(control, out previous);
            var font = Matches(previous, style) ? previous : MakeFont(style);
            PetroXDisplay.SetControlFont(control, font);
            sampleFonts[control] = font;
            if (previous != null && previous != font) previous.Dispose();
            control.ForeColor = Color.FromArgb(style.ForeArgb);
            Color background = Color.FromArgb(style.BackArgb);
            control.BackColor = control is Button && background.A == 0 ? control.Parent.BackColor : background;
        }

        internal void ApplyEditorSpacing(DisplayPreferences committed)
        {
            if (styleRows == null || editors.Count == 0) return;
            float scale = DeviceDpi / 96f;
            var label = committed.Label.GetMargin(scale);
            var combo = committed.ComboBox.GetMargin(scale);
            var number = committed.TextBox.GetMargin(scale);
            int top = Math.Max(label.Top,Math.Max(combo.Top,number.Top));
            int bottom = Math.Max(label.Bottom,Math.Max(combo.Bottom,number.Bottom));
            styleRows.SuspendLayout();
            try
            {
                foreach (Control control in styleRows.Controls)
                {
                    int row=styleRows.GetRow(control);
                    if (row < 5 || row >= editors.Count+5) continue;
                    var margin = new Padding(control.Margin.Left,top,control.Margin.Right,bottom);
                    if (control.Margin != margin) control.Margin = margin;
                }
                for (int i=0;i<editors.Count;i++)
                {
                    var editor=editors[i];
                    int natural=editor.Family.PreferredHeight;
                    int previousExtra=Math.Max(0,editor.Background.Font.Height+2-natural);
                    int height = natural+(previousExtra+1)/2+top+bottom;
                    if (styleRows.RowStyles[i+5].Height != height) styleRows.RowStyles[i+5].Height = height;
                }
            }
            finally { styleRows.ResumeLayout(true); }
        }

        private void RefreshPreview()
        {
            if (draft == null) return;
            styleRows.SuspendLayout();
            previewSamples.SuspendLayout();
            try { RefreshPreviewNow(); }
            finally
            {
                previewSamples.ResumeLayout(true);
                styleRows.ResumeLayout(true);
            }
        }

        private void RefreshPreviewNow()
        {
            for (int index = 0; index < editors.Count; index++)
            {
                StyleEditor editor = editors[index];
                DisplayStyle style = draft.GetStyle(editor.Element);
                ApplySample(editor.Foreground, style);
                ApplySample(editor.Background, style);
                editor.Foreground.Text = "نص";
                editor.Background.Text = Color.FromArgb(style.BackArgb).A == 0 ? "شفاف" : "خلفية";
                colorDetails.SetToolTip(editor.Foreground, "لون النص: " + ColorText(style.ForeArgb));
                colorDetails.SetToolTip(editor.Background, "لون الخلفية: " + ColorText(style.BackArgb));
            }
            ApplyEditorSpacing(PetroXDisplay.Current);
            ApplySample(previewHeader, draft.MainMenu);
            previewHeader.ApplyDisplayStyle(draft.MainMenu, sampleFonts[previewHeader]);
            ApplySampleSpacing(previewHeader, draft.MainMenu);
            preview.BackColor = Color.FromArgb(draft.ScreenBackArgb);
            previewSamples.BackColor = preview.BackColor;
            ApplySample(previewTitle, draft.Title);
            ApplySampleSpacing(previewTitle, draft.Title);
            ApplySample(previewButton, draft.Button);
            ApplySampleSpacing(previewButton, draft.Button);
            previewButton.Height = Math.Max(previewButton.Font.Height, previewButton.Image.Height) + 2 + previewButton.Padding.Vertical;
            previewButton.Width = TextRenderer.MeasureText(previewButton.Text, previewButton.Font, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPadding).Width + previewButton.Image.Width + 2 + previewButton.Padding.Horizontal;
            previewButton.FlatAppearance.BorderColor = Color.FromArgb(draft.FieldBorderArgb);
            previewGrid.BackgroundColor = Color.FromArgb(draft.GridBackArgb);
            var previewFields = previewSamples.Controls.OfType<PetroXLabeledField>().ToArray();
            foreach (var field in previewFields) field.ApplyPreferences(draft);
            int previewLabelWidth = previewFields.Max(field => field.PreferredLabelWidth);
            foreach (var field in previewFields) field.LabelWidth = previewLabelWidth;
            previewDate.CalendarForeColor = Color.FromArgb(draft.DateTime.ForeArgb);
            previewDate.CalendarMonthBackground = Color.FromArgb(draft.DateTime.BackArgb);
            PetroXDisplay.ApplyDatePreview(previewDate, draft.DateTime);
            var oldHeader = gridHeaderFont;
            var oldCell = gridCellFont;
            gridHeaderFont = Matches(oldHeader, draft.GridHeader) ? oldHeader : MakeFont(draft.GridHeader);
            gridCellFont = Matches(oldCell, draft.GridCell) ? oldCell : MakeFont(draft.GridCell);
            PetroXDisplay.SetGridFont(previewGrid.ColumnHeadersDefaultCellStyle, gridHeaderFont);
            previewGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(draft.GridHeader.ForeArgb);
            previewGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(draft.GridHeader.BackArgb);
            previewGrid.ColumnHeadersDefaultCellStyle.Padding = PetroXDisplay.CellInsets(draft.GridHeader);
            PetroXDisplay.SetGridFont(previewGrid.DefaultCellStyle, gridCellFont);
            previewGrid.DefaultCellStyle.ForeColor = Color.FromArgb(draft.GridCell.ForeArgb);
            previewGrid.DefaultCellStyle.BackColor = Color.FromArgb(draft.GridCell.BackArgb);
            previewGrid.DefaultCellStyle.Padding = PetroXDisplay.CellInsets(draft.GridCell);
            if (oldHeader != null && oldHeader != gridHeaderFont) oldHeader.Dispose();
            if (oldCell != null && oldCell != oldHeader && oldCell != gridCellFont) oldCell.Dispose();
            previewGrid.Invalidate();
            if (dataAcess.Presentation.NativeInputState.Focused(previewText)) previewText.BackColor = Color.LightSkyBlue;
            if (dataAcess.Presentation.NativeInputState.Focused(previewCombo)) previewCombo.BackColor = Color.LightSkyBlue;
        }

        private static void ApplySampleSpacing(Control control, DisplayStyle style)
        {
            control.Margin = style.GetMargin(PetroXDpi.ScaleFactor);
            control.Padding = style.GetPadding(PetroXDpi.ScaleFactor);
        }

        private static string ColorText(int argb)
        {
            Color color = Color.FromArgb(argb);
            return color.A == 0 ? "شفاف" : "#" + color.R.ToString("X2") + color.G.ToString("X2") + color.B.ToString("X2");
        }

        private async Task SaveAsync()
        {
            using var operation = dataAcess.Presentation.OperationProgress.Begin(this, "جاري تنفيذ العملية ...");
            if (saving) return;
            saving = true;
            styleRows.Enabled = save.Enabled = reset.Enabled = false;
            status.Text = "جارٍ حفظ إعدادات العرض وتطبيقها…";
            try
            {
                if (draftDatabaseKey != null && draftDatabaseKey != DisplaySettingsRepository.DatabaseKey)
                    throw new InvalidOperationException("تغيرت قاعدة البيانات؛ أغلق شاشة إعدادات العرض وأعد فتحها.");
                await PetroXDisplay.SaveAtRevisionAsync(draft, draftRevision);
                if (IsDisposed || Disposing) return;
                draftRevision = PetroXDisplay.SharedRevision;
                dirty = false;
                status.Text = PetroXDisplay.SharedSettingsError ?? "حُفظت إعدادات العرض في قاعدة البيانات وطُبّقت على الشاشات؛ تظهر على الأجهزة الأخرى والويب والـAPI.";
            }
            catch (Exception error)
            {
                if (IsDisposed || Disposing) return;
                status.Text = "لم تُحفظ الإعدادات: " + error.Message;
                MessageBox.Show(this, status.Text, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                saving = false;
                if (!IsDisposed && !Disposing) styleRows.Enabled = save.Enabled = reset.Enabled = true;
            }
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (!disposing) return;
            foreach (var font in sampleFonts.Values) font.Dispose();
            sampleFonts.Clear();
            if (gridHeaderFont != null) gridHeaderFont.Dispose();
            if (gridCellFont != null) gridCellFont.Dispose();
            if (previewButton.Image != null) previewButton.Image.Dispose();
            foreach (var editor in editors) if (editor.Spacing.Image != null) editor.Spacing.Image.Dispose();
            colorDetails.Dispose();
        }

        protected override void OnLoad(EventArgs e)
        {
            PetroXDpi.Apply(this);
            base.OnLoad(e);
            RefreshPreview();
            _ = LoadSharedDraftAsync();
        }

        private async Task LoadSharedDraftAsync()
        {
            using var operation = dataAcess.Presentation.OperationProgress.Begin(this);
            if (draftDatabaseKey == null) return;
            bool loaded = await PetroXDisplay.ReloadSharedSettingsAsync();
            if (IsDisposed || Disposing || dirty || saving || draftDatabaseKey != DisplaySettingsRepository.DatabaseKey) return;
            if (loaded && draftRevision != PetroXDisplay.SharedRevision)
            {
                draftRevision = PetroXDisplay.SharedRevision;
                LoadDraft(PetroXDisplay.Current);
            }
            if (!string.IsNullOrEmpty(PetroXDisplay.SharedSettingsError)) status.Text = PetroXDisplay.SharedSettingsError;
        }
    }
}
