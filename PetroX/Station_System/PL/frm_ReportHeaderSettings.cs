using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using dataAcess;
using dataAcess.Presentation;
using Forms = System.Windows.Forms;

namespace Station_System.PL
{
    public sealed class frm_ReportHeaderSettings : BaseForm, IRecordPageHost
    {
        private readonly TextBox arabicName, englishName, arabicAddress, englishAddress, phones;
        private readonly Image logoImage, headerPreview;
        private readonly TextBlock status, previewStatus;
        private readonly Button save, reset, chooseLogo, clearLogo, close;
        private byte[] logoPng;
        private readonly long branchID;
        private bool busy;
        private bool ready;

        public RecordPage Page { get; }

        public frm_ReportHeaderSettings()
        {
            Name = nameof(frm_ReportHeaderSettings);
            Text = "إعدادات ترويسة التقارير";
            FormBorderStyle = Forms.FormBorderStyle.None;
            AutoScaleMode = Forms.AutoScaleMode.None;
            branchID = clsSettings.BranchID;

            Page = new RecordPage { Title = Text, PreferredCardWidth = 1010, MinimumFieldsWidth = 760 };
            var fields = new Grid { Name = "ReportHeaderFields", FlowDirection = FlowDirection.RightToLeft };
            fields.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            fields.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(18) });
            fields.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            for (int row = 0; row < 6; row++) fields.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var branch = new TextBlock
            {
                Text = "الفرع الحالي: " + (branchID > 0 ? clsSettings.BranchName : "غير محدد"),
                Margin = new Thickness(2, 0, 2, 8), FontWeight = FontWeights.SemiBold,
                VerticalAlignment = VerticalAlignment.Center, FlowDirection = FlowDirection.RightToLeft
            };
            Grid.SetColumnSpan(branch, 3);
            fields.Children.Add(branch);

            arabicName = Editor("ArabicName", ReportHeaderSettingsRepository.NameLength, 0, FlowDirection.RightToLeft);
            englishName = Editor("EnglishName", ReportHeaderSettingsRepository.NameLength, 1, FlowDirection.LeftToRight);
            arabicAddress = Editor("ArabicAddress", ReportHeaderSettingsRepository.AddressLength, 2, FlowDirection.RightToLeft);
            englishAddress = Editor("EnglishAddress", ReportHeaderSettingsRepository.AddressLength, 3, FlowDirection.LeftToRight);
            phones = Editor("Phones", ReportHeaderSettingsRepository.PhonesLength, 4, FlowDirection.LeftToRight);
            AddField(fields, "اسم المؤسسة بالعربية", arabicName, 0, 1);
            AddField(fields, "اسم المؤسسة بالإنجليزية", englishName, 2, 1);
            AddField(fields, "العنوان بالعربية", arabicAddress, 0, 2);
            AddField(fields, "العنوان بالإنجليزية", englishAddress, 2, 2);
            AddField(fields, "أرقام الهواتف", phones, 0, 3, 3);

            logoImage = new Image { Name = "ReportHeaderLogoPreview", Width = 132, Height = 78, Stretch = Stretch.Uniform,
                HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
            var logoActions = new StackPanel { Name = "ReportHeaderLogoActions", Orientation = Orientation.Horizontal, FlowDirection = FlowDirection.RightToLeft,
                VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 0, 0) };
            chooseLogo = SmallButton("اختيار شعار");
            clearLogo = SmallButton("مسح الشعار");
            chooseLogo.Click += (sender, args) => ChooseLogo();
            clearLogo.Click += (sender, args) => { logoPng = null; logoImage.Source = null; };
            logoActions.Children.Add(chooseLogo);
            logoActions.Children.Add(clearLogo);
            AddField(fields, "شعار المؤسسة", logoImage, 0, 4, 2);
            Grid.SetRow(logoActions, 4);
            Grid.SetColumn(logoActions, 2);
            logoActions.HorizontalAlignment = HorizontalAlignment.Center;
            fields.Children.Add(logoActions);

            status = new TextBlock { Name = "ReportHeaderStatus", TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(2, 6, 2, 0), Foreground = new SolidColorBrush(Color.FromRgb(80, 99, 123)),
                FlowDirection = FlowDirection.RightToLeft };
            Grid.SetColumnSpan(status, 3);
            Grid.SetRow(status, 5);
            fields.Children.Add(status);
            Page.Fields = fields;

            var preview = new Grid { Name = "ReportHeaderPreviewPanel", FlowDirection = FlowDirection.RightToLeft, Margin = new Thickness(10) };
            preview.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            preview.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            preview.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            var previewTitle = new TextBlock { Text = "معاينة الترويسة التي ستظهر في التقارير", FontSize = 18,
                FontWeight = FontWeights.SemiBold, Margin = new Thickness(8, 6, 8, 4) };
            previewStatus = new TextBlock { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(8, 0, 8, 8),
                Foreground = new SolidColorBrush(Color.FromRgb(80, 99, 123)) };
            headerPreview = new Image { Name = "ReportHeaderPreviewImage", Stretch = Stretch.Uniform,
                HorizontalAlignment = HorizontalAlignment.Stretch, VerticalAlignment = VerticalAlignment.Top };
            var previewBorder = new Border { Background = Brushes.White, BorderBrush = new SolidColorBrush(Color.FromRgb(174, 197, 228)),
                BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(5), Padding = new Thickness(12),
                VerticalAlignment = VerticalAlignment.Top, Child = headerPreview };
            preview.Children.Add(previewTitle);
            Grid.SetRow(previewStatus, 1);
            preview.Children.Add(previewStatus);
            Grid.SetRow(previewBorder, 2);
            preview.Children.Add(previewBorder);
            Page.UseLedger(preview);

            save = RecordTemplates.AddAction(Page, RecordAction.Save, "حفظ");
            reset = RecordTemplates.AddAction(Page, RecordAction.Remove, "استخدام ترويسة الإدارة");
            close = RecordTemplates.AddAction(Page, RecordAction.Exit, "خروج");
            save.Name = "btnSaveReportHeader";
            reset.Name = "btnUseAdministrationHeader";
            close.Name = "btnCloseReportHeader";
            save.Click += async (sender, args) =>
            {
                if (BranchPermissions.Check(this, "Save")) await SaveAsync();
            };
            reset.Click += async (sender, args) =>
            {
                if (BranchPermissions.Check(this, "Reset")) await UseAdministrationHeaderAsync();
            };
            close.Click += (sender, args) => Close();

            Controls.Add(RecordTemplates.Host(Page, "reportHeaderSettingsScreen"));
            Shown += (sender, args) => LoadCachedValues();
            ready = branchID > 0;
            SetBusy(false);
        }

        private TextBox Editor(string name, int maxLength, int tabIndex, FlowDirection direction)
        {
            var editor = new TextBox { Name = name, Style = (Style)Page.FindResource("TextEntry"),
                FlowDirection = direction, MaxLength = maxLength, TabIndex = tabIndex,
                VerticalContentAlignment = VerticalAlignment.Center };
            if (direction == FlowDirection.LeftToRight) editor.TextAlignment = TextAlignment.Left;
            AutomationProperties.SetName(editor, name);
            return editor;
        }

        private static void AddField(Grid grid, string caption, FrameworkElement editor, int column, int row, int span = 1)
        {
            var field = new InputField { Caption = caption, CaptionGroup = "ReportHeader", Content = editor,
                VerticalAlignment = VerticalAlignment.Top };
            Grid.SetRow(field, row);
            Grid.SetColumn(field, column);
            Grid.SetColumnSpan(field, span);
            grid.Children.Add(field);
        }

        private Button SmallButton(string caption)
        {
            var button = new Button { Content = caption, Style = (Style)Page.FindResource("Action"), MinWidth = 122,
                Height = 38, Margin = new Thickness(4), Padding = new Thickness(10, 3, 10, 3) };
            AutomationProperties.SetName(button, caption);
            return button;
        }

        private void LoadCachedValues()
        {
            if (branchID <= 0)
            {
                status.Text = "تعذّر تحديد الفرع الحالي. أعد تسجيل الدخول ثم افتح الشاشة.";
                SetBusy(true);
                return;
            }
            if (!ReportHeaderCache.IsAvailable)
            {
                status.Text = "يتطلب استخدام هذه الشاشة تثبيت جدول ترويسات التقارير. شغّل «تحديث البيانات» ثم أعد فتحها.";
                ready = false;
                SetBusy(false);
                return;
            }
            Populate(ReportHeaderCache.GetBranch(branchID));
            ready = true;
            RefreshPreview();
            status.Text = ReportHeaderCache.GetBranch(branchID) == null
                ? "لا يوجد سجل خاص بهذا الفرع. الحفظ يضيف الترويسة، ويمكن استعادة ترويسة الإدارة في أي وقت."
                : "تم تحميل إعدادات هذا الفرع من التخزين المؤقت.";
            UpdateActions();
        }

        private void Populate(ReportHeaderRecord record)
        {
            arabicName.Text = record?.ArabicName ?? string.Empty;
            englishName.Text = record?.EnglishName ?? string.Empty;
            arabicAddress.Text = record?.ArabicAddress ?? string.Empty;
            englishAddress.Text = record?.EnglishAddress ?? string.Empty;
            phones.Text = record?.Phones ?? string.Empty;
            logoPng = record?.CopyLogoPng();
            logoImage.Source = Bitmap(logoPng);
        }

        private static BitmapImage Bitmap(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0) return null;
            using (var stream = new MemoryStream(bytes, false))
            {
                var image = new BitmapImage();
                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.StreamSource = stream;
                image.EndInit();
                image.Freeze();
                return image;
            }
        }

        private void RefreshPreview()
        {
            ReportHeaderRecord effective = ReportHeaderCache.GetForBranch(branchID);
            headerPreview.Source = Bitmap(ReportHeaderPreview.Render(effective));
            previewStatus.Text = effective == null || !effective.HasContent
                ? "لا توجد بيانات ترويسة لهذا الفرع أو لفرع الإدارة."
                : effective.BranchID == branchID
                    ? "المعاينة من سجل الفرع الحالي."
                    : "لا يوجد سجل خاص بهذا الفرع، لذلك تستخدم التقارير ترويسة فرع الإدارة.";
        }

        private void ChooseLogo()
        {
            using var dialog = new Forms.OpenFileDialog
            {
                Title = "اختيار شعار المؤسسة", Filter = "صور PNG أو JPEG أو BMP|*.png;*.jpg;*.jpeg;*.bmp|كل الملفات|*.*",
                CheckFileExists = true, Multiselect = false
            };
            if (dialog.ShowDialog(this) != Forms.DialogResult.OK) return;
            try
            {
                logoPng = ReportHeaderSettingsRepository.NormalizeLogo(File.ReadAllBytes(dialog.FileName));
                logoImage.Source = Bitmap(logoPng);
                status.Text = "تم تحميل الشعار. اضغط حفظ لتطبيقه على تقارير هذا الفرع.";
            }
            catch (Exception error)
            {
                Forms.MessageBox.Show(this, error.Message, Text, Forms.MessageBoxButtons.OK, Forms.MessageBoxIcon.Error);
            }
        }

        private async Task SaveAsync()
        {
            if (busy || !ready) return;
            SetBusy(true);
            try
            {
                string arabic = arabicName.Text, english = englishName.Text;
                string arabicLocation = arabicAddress.Text, englishLocation = englishAddress.Text, phoneList = phones.Text;
                byte[] logo = logoPng == null ? null : (byte[])logoPng.Clone();
                using (OperationProgress.Begin(this, "جاري حفظ ترويسة التقارير..."))
                {
                    ReportHeaderRecord saved = await Task.Run(() => ReportHeaderSettingsRepository.Save(branchID,
                        arabic, english, arabicLocation, englishLocation, phoneList, logo));
                    ReportHeaderCache.Upsert(saved);
                    Populate(saved);
                    RefreshPreview();
                    status.Text = "تم حفظ ترويسة الفرع وتحديث التخزين المؤقت المستخدم في الطباعة.";
                }
            }
            catch (Exception error)
            {
                status.Text = "لم يتم حفظ الترويسة.";
                Forms.MessageBox.Show(this, error.Message, Text, Forms.MessageBoxButtons.OK, Forms.MessageBoxIcon.Error);
            }
            finally { SetBusy(false); }
        }

        private async Task UseAdministrationHeaderAsync()
        {
            if (busy || !ready || branchID == clsSettings.AdministrationBranchID) return;
            if (Forms.MessageBox.Show(this, "سيُحذف إعداد هذا الفرع، وستستخدم تقاريره ترويسة فرع الإدارة.", Text,
                    Forms.MessageBoxButtons.YesNo, Forms.MessageBoxIcon.Question) != Forms.DialogResult.Yes) return;
            SetBusy(true);
            try
            {
                using (OperationProgress.Begin(this, "جاري استعادة ترويسة الإدارة..."))
                {
                    await Task.Run(() => ReportHeaderSettingsRepository.UseAdministrationHeader(branchID));
                    ReportHeaderCache.Remove(branchID);
                    Populate(null);
                    RefreshPreview();
                    status.Text = "حُذف سجل هذا الفرع، وعادت التقارير إلى ترويسة الإدارة.";
                }
            }
            catch (Exception error)
            {
                status.Text = "تعذّر استعادة ترويسة الإدارة.";
                Forms.MessageBox.Show(this, error.Message, Text, Forms.MessageBoxButtons.OK, Forms.MessageBoxIcon.Error);
            }
            finally { SetBusy(false); }
        }

        private void UpdateActions()
        {
            save.IsEnabled = ready && !busy;
            reset.IsEnabled = ready && !busy && branchID != clsSettings.AdministrationBranchID && ReportHeaderCache.GetBranch(branchID) != null;
            close.IsEnabled = !busy;
            foreach (TextBox editor in new[] { arabicName, englishName, arabicAddress, englishAddress, phones }) editor.IsEnabled = ready && !busy;
            chooseLogo.IsEnabled = clearLogo.IsEnabled = ready && !busy;
        }

        private void SetBusy(bool value)
        {
            busy = value;
            UpdateActions();
        }
    }
}
