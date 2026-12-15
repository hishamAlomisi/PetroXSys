using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;

namespace Station_System
{
    internal static class PetroXDisplay
    {
        private sealed class ControlState
        {
            public int Revision = -1;
            public FontStyle OriginalStyle;
            public DisplayElement? Element;
            public bool Applying;
            public bool Hooked;
            public bool GridEditor;
            public Color? SemanticBackground;
            public Color FocusColor = Color.LightSkyBlue;
            public Color TitleBack1, TitleBack2;
            public bool TitleBackgroundCaptured;
            public Color OriginalBack, OriginalFore;
            public bool ButtonColorsApplied, OriginalVisualStyle;
            public bool GridRefreshPending;
            public FlatStyle OriginalFlatStyle;
            public eDotNetBarStyle OriginalDotNetStyle;
            public eButtonColor OriginalButtonColor;
            public ColorScheme OriginalButtonScheme;
            public Color OriginalButtonText;
        }

        private sealed class ColumnState
        {
            public Color LastBack, LastFore;
            public bool SemanticBack, SemanticFore;
        }

        private static readonly ConditionalWeakTable<Control, ControlState> states = new ConditionalWeakTable<Control, ControlState>();
        private static readonly ConditionalWeakTable<DateTimePicker, DateFieldWindow> dates = new ConditionalWeakTable<DateTimePicker, DateFieldWindow>();
        private static readonly ConditionalWeakTable<DataGridViewColumn, ColumnState> columns = new ConditionalWeakTable<DataGridViewColumn, ColumnState>();
        private static readonly Dictionary<string, Font> fonts = new Dictionary<string, Font>(StringComparer.Ordinal);
        private static DisplayPreferences current;
        private static int revision;
        private static bool initialized;
        private static bool applying;
        private static string sharedDatabaseKey;
        private static long sharedRevision;
        private static bool sharedLoaded;
        private static Timer sharedRefreshTimer;
        private static bool refreshingShared;
        private static readonly System.Threading.SemaphoreSlim sharedOperations = new System.Threading.SemaphoreSlim(1, 1);
        internal static string SharedSettingsError { get; private set; }
        internal static long SharedRevision => sharedRevision;
        private static readonly string[] spacingProperties = { "MarginLeft", "MarginTop", "MarginRight", "MarginBottom",
            "PaddingLeft", "PaddingTop", "PaddingRight", "PaddingBottom" };

        internal static string SettingsPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PetroX", "DisplaySettings.xml");
        internal static DisplayPreferences Current => current ?? (current = LoadFromPath(SettingsPath));

        internal static void InitializeApplication()
        {
            if (initialized) return;
            initialized = true;
            current = LoadFromPath(SettingsPath);
            dataAcess.dataClass.PrepareAccountSuggestions = PrepareAccountSuggestions;
            dataAcess.BaseForm.BeforeDisplayLoad += Apply;
            dataAcess.BaseForm.AfterDisplayLoad += ScreenFieldNavigation.Install;
            Application.Idle += delegate
            {
                if (applying) return;
                var forms = Application.OpenForms.Cast<Form>().ToArray();
                var shell = forms.FirstOrDefault(form => form is PL.frm_container && form.Visible);
                if (PetroXDpi.RefreshWorkArea(shell ?? Form.ActiveForm))
                {
                    current = Current.Clone();
                    revision++;
                }
                foreach (Form form in forms)
                {
                    ControlState state;
                    if (!form.IsDisposed && (!states.TryGetValue(form, out state) || state.Revision != revision)) Apply(form);
                }
            };
            Application.ApplicationExit += delegate
            {
                foreach (Font font in fonts.Values) font.Dispose();
                fonts.Clear();
            };
        }

        internal static bool PrepareAccountSuggestions(ComboBox editor)
        {
            RecordAccountSuggestions.Attach(editor, "");
            return RecordAccountSuggestions.HasPopup(editor);
        }

        internal static async Task SaveAtRevisionAsync(DisplayPreferences preferences, long expectedRevision)
        {
            if (preferences == null) throw new ArgumentNullException(nameof(preferences));
            var connection = dataAcess.dataAccessLayer.con;
            string databaseKey = DisplaySettingsRepository.KeyFor(connection);
            if (databaseKey == null)
                throw new InvalidOperationException("لم يُضبط اتصال قاعدة البيانات؛ لا يمكن حفظ إعدادات العرض المشتركة.");
            var snapshot = preferences.Clone();
            string userId = dataAcess.clsSettings.userID;
            await sharedOperations.WaitAsync();
            try
            {
                VerifySaveSession(connection, databaseKey);
                snapshot.Validate();
                SharedDisplaySettings saved;
                try
                {
                    saved = await Task.Run(() => DisplaySettingsRepository.Save(connection, snapshot, expectedRevision, userId));
                }
                catch (SqlException error)
                {
                    VerifySaveSession(connection, databaseKey);
                    await Task.Run(() => SaveToPathCore(snapshot, SettingsPath, false));
                    VerifySaveSession(connection, databaseKey);
                    UsePreferences(snapshot);
                    SharedSettingsError = SharedSaveError(error);
                    throw new InvalidOperationException(SharedSettingsError, error);
                }
                VerifySaveSession(connection, databaseKey);
                string warning = await Task.Run(() => CacheShared(saved.Preferences));
                VerifySaveSession(connection, databaseKey);
                AcceptSharedSettings(databaseKey, saved, warning);
            }
            finally { sharedOperations.Release(); }
        }

        private static string SharedSaveError(SqlException error) =>
            error.Errors.Cast<SqlError>().Any(item => item.Number == 50000 && item.State == 73)
                ? "يجب عليك الدخول من فرع الإدارة لحفظ هذه الإعدادات. حُفظت التغييرات محلياً فقط."
                : "حُفظت الإعدادات محلياً فقط؛ تعذر حفظها في قاعدة البيانات. أعد الحفظ بعد استعادة الاتصال.";

        private static void VerifySaveSession(SqlConnection connection, string databaseKey)
        {
            if (!ReferenceEquals(connection, dataAcess.dataAccessLayer.con) ||
                (sharedDatabaseKey != null && sharedDatabaseKey != databaseKey))
                throw new InvalidOperationException("تغيرت قاعدة البيانات؛ أغلق شاشة إعدادات العرض وأعد فتحها.");
        }

        private static void UsePreferences(DisplayPreferences preferences)
        {
            current = preferences.Clone();
            revision++;
            foreach (Form form in Application.OpenForms.Cast<Form>().ToArray())
                if (!form.IsDisposed) Apply(form);
        }

        private static string CacheShared(DisplayPreferences preferences)
        {
            try { SaveToPathCore(preferences, SettingsPath, false); }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            { return "حُفظت الإعدادات في قاعدة البيانات؛ تعذر تحديث النسخة المحلية الاحتياطية."; }
            return null;
        }

        internal static void StartSharedSession(Form owner)
        {
            if (sharedRefreshTimer != null) sharedRefreshTimer.Dispose();
            var connection = dataAcess.dataAccessLayer.con;
            string key = DisplaySettingsRepository.KeyFor(connection);
            if (key != null)
            {
                SelectSharedDatabase(key);
                try
                {
                    var settings = DisplaySettingsRepository.LoadOrMigrate(connection, LoadFromPath(SettingsPath), dataAcess.clsSettings.userID);
                    AcceptSharedSettings(key, settings, CacheShared(settings.Preferences));
                }
                catch (Exception error) when (error is SqlException || error is InvalidOperationException || error is ArgumentException)
                { SharedSettingsError = SharedReadError; }
            }
            var timer = new Timer { Interval = 30000 };
            sharedRefreshTimer = timer;
            timer.Tick += async delegate
            {
                if (refreshingShared || owner.IsDisposed || DisplaySettingsRepository.DatabaseKey == null ||
                    DisplaySettingsRepository.DatabaseKey != sharedDatabaseKey) return;
                refreshingShared = true;
                try
                {
                    string databaseKey = sharedDatabaseKey;
                    if (!await ReloadSharedSettingsAsync() || owner.IsDisposed || !ReferenceEquals(sharedRefreshTimer, timer) ||
                        DisplaySettingsRepository.DatabaseKey != databaseKey || sharedDatabaseKey != databaseKey) return;
                    var basic = await Task.Run(PL.BasicSystemSettingsRepository.LoadRuntimePreferences);
                    if (owner.IsDisposed || !ReferenceEquals(sharedRefreshTimer, timer) || DisplaySettingsRepository.DatabaseKey != databaseKey) return;
                    dataAcess.Presentation.AccountSearchPreferences.MatchAnywhere = basic.AccountSearchMatchAnywhere;
                    if (dataAcess.DisplayNumbers.Places != basic.DisplayDecimalPlaces)
                    {
                        dataAcess.DisplayNumbers.Places = basic.DisplayDecimalPlaces;
                        foreach (Form open in Application.OpenForms) open.Invalidate(true);
                    }
                }
                catch (Exception error) when (error is SqlException || error is InvalidOperationException || error is ArgumentException)
                { SharedSettingsError = SharedReadError; }
                finally { refreshingShared = false; }
            };
            owner.FormClosed += delegate { timer.Dispose(); if (ReferenceEquals(sharedRefreshTimer, timer)) sharedRefreshTimer = null; };
            timer.Start();
        }

        private const string SharedReadError = "تعذر تحميل إعدادات العرض المشتركة؛ تُستخدم النسخة المحلية حتى استعادة الاتصال.";

        internal static async Task<bool> ReloadSharedSettingsAsync()
        {
            var connection = dataAcess.dataAccessLayer.con;
            string key = DisplaySettingsRepository.KeyFor(connection);
            if (key == null) return false;
            string userId = dataAcess.clsSettings.userID;
            await sharedOperations.WaitAsync();
            try
            {
                if (!ReferenceEquals(connection, dataAcess.dataAccessLayer.con)) return false;
                SelectSharedDatabase(key);
                bool initialLoad = !sharedLoaded;
                var loaded = await Task.Run(() => initialLoad
                    ? DisplaySettingsRepository.LoadOrMigrate(connection, LoadFromPath(SettingsPath), userId)
                    : DisplaySettingsRepository.ReadShared(connection));
                if (!ReferenceEquals(connection, dataAcess.dataAccessLayer.con) || loaded == null) return false;
                if (initialLoad || loaded.Revision > sharedRevision)
                {
                    string warning = await Task.Run(() => CacheShared(loaded.Preferences));
                    if (!ReferenceEquals(connection, dataAcess.dataAccessLayer.con)) return false;
                    AcceptSharedSettings(key, loaded, warning);
                }
                else SharedSettingsError = null;
                return true;
            }
            catch (Exception error) when (error is SqlException || error is InvalidOperationException || error is ArgumentException)
            {
                if (ReferenceEquals(connection, dataAcess.dataAccessLayer.con)) SharedSettingsError = SharedReadError;
                return false;
            }
            finally { sharedOperations.Release(); }
        }

        private static void SelectSharedDatabase(string databaseKey)
        {
            if (sharedDatabaseKey == databaseKey) return;
            sharedDatabaseKey = databaseKey;
            sharedRevision = 0;
            sharedLoaded = false;
        }

        private static void AcceptSharedSettings(string databaseKey, SharedDisplaySettings settings, string warning)
        {
            sharedDatabaseKey = databaseKey;
            sharedRevision = settings.Revision;
            sharedLoaded = true;
            SharedSettingsError = warning;
            UsePreferences(settings.Preferences);
        }

        internal static DisplayPreferences LoadFromPath(string path)
        {
            DisplayPreferences result;
            if (TryLoad(path, out result) || TryLoad(path + ".bak", out result)) return result;
            return DisplayPreferences.CreateDefaults();
        }

        private static bool TryLoad(string path, out DisplayPreferences result)
        {
            result = null;
            try
            {
                if (!File.Exists(path)) return false;
                var readerSettings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = 65536 };
                XDocument document;
                using (XmlReader reader = XmlReader.Create(path, readerSettings)) document = XDocument.Load(reader);
                XElement root = document.Root;
                if (root == null || root.Name != "PetroXDisplay" || (string)root.Attribute("version") != "1") return false;
                var loaded = DisplayPreferences.CreateDefaults();
                loaded.ScreenBackArgb = ParseInt(root.Attribute("screenBack"));
                if (root.Attribute("gridBack") != null) loaded.GridBackArgb = ParseInt(root.Attribute("gridBack"));
                if (root.Attribute("fieldBorder") != null) loaded.FieldBorderArgb = ParseInt(root.Attribute("fieldBorder"));
                if (root.Attribute("buttonColors") != null) loaded.ButtonColorsConfigured = bool.Parse((string)root.Attribute("buttonColors"));
                if (root.Attribute("buttonFillAvailableSpace") != null) loaded.ButtonFillAvailableSpace = bool.Parse((string)root.Attribute("buttonFillAvailableSpace"));
                if (root.Attribute("screenDesignPercent") != null) loaded.ScreenDesignPercent = ParseInt(root.Attribute("screenDesignPercent"));
                if (root.Attribute("fieldLabelAlignment") != null)
                    loaded.FieldLabelAlignment = (FieldLabelAlignment)ParseInt(root.Attribute("fieldLabelAlignment"));
                foreach (DisplayElement element in Enum.GetValues(typeof(DisplayElement)))
                {
                    XElement node = root.Element(element.ToString());
                    // Version-one files written before header customization retain all seven saved categories.
                    if (node == null && (element == DisplayElement.MainMenu || element == DisplayElement.Button)) continue;
                    if (node == null) return false;
                    DisplayStyle style = loaded.GetStyle(element);
                    style.FontFamily = (string)node.Attribute("font");
                    style.FontSize = float.Parse((string)node.Attribute("size"), CultureInfo.InvariantCulture);
                    style.FontStyle = (FontStyle)ParseInt(node.Attribute("style"));
                    style.ForeArgb = ParseInt(node.Attribute("fore"));
                    style.BackArgb = ParseInt(node.Attribute("back"));
                    foreach (string property in spacingProperties)
                        if (node.Attribute(property) != null) typeof(DisplayStyle).GetProperty(property).SetValue(style, ParseInt(node.Attribute(property)), null);
                }
                loaded.ValidateStored();
                result = loaded;
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is XmlException || ex is ArgumentException || ex is FormatException || ex is OverflowException)
            { return false; }
        }

        private static int ParseInt(XAttribute attribute) { return int.Parse((string)attribute, CultureInfo.InvariantCulture); }

        // The explicit path also permits persistence verification without touching a user's preferences.
        internal static void SaveToPath(DisplayPreferences preferences, string path)
        { SaveToPathCore(preferences, path, true); }

        private static void SaveToPathCore(DisplayPreferences preferences, string path, bool requireAvailableFonts)
        {
            if (requireAvailableFonts) preferences.Validate(); else preferences.ValidateStored();
            string fullPath = Path.GetFullPath(path);
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
            var root = new XElement("PetroXDisplay", new XAttribute("version", "1"), new XAttribute("screenBack", preferences.ScreenBackArgb));
            root.Add(new XAttribute("gridBack", preferences.GridBackArgb), new XAttribute("fieldBorder", preferences.FieldBorderArgb),
                new XAttribute("buttonColors", preferences.ButtonColorsConfigured),
                new XAttribute("buttonFillAvailableSpace", preferences.ButtonFillAvailableSpace),
                new XAttribute("screenDesignPercent", preferences.ScreenDesignPercent),
                new XAttribute("fieldLabelAlignment", (int)preferences.FieldLabelAlignment));
            foreach (DisplayElement element in Enum.GetValues(typeof(DisplayElement)))
            {
                DisplayStyle style = preferences.GetStyle(element);
                var node = new XElement(element.ToString(), new XAttribute("font", style.FontFamily),
                    new XAttribute("size", style.FontSize.ToString("0.###", CultureInfo.InvariantCulture)),
                    new XAttribute("style", (int)style.FontStyle), new XAttribute("fore", style.ForeArgb), new XAttribute("back", style.BackArgb));
                foreach (string property in spacingProperties)
                    node.Add(new XAttribute(property, typeof(DisplayStyle).GetProperty(property).GetValue(style, null)));
                root.Add(node);
            }
            string temporary = fullPath + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    new XDocument(new XDeclaration("1.0", "utf-8", null), root).Save(stream);
                    stream.Flush(true);
                }
                if (File.Exists(fullPath)) File.Replace(temporary, fullPath, fullPath + ".bak", true);
                else File.Move(temporary, fullPath);
            }
            finally { if (File.Exists(temporary)) File.Delete(temporary); }
        }

        internal static bool Excluded(Control control)
        {
            // Recursive styling from an enclosing menu tab stops at the record surface.
            // Its components receive their styles directly from the record page.
            if (control is RecordFormLayout) return true;
            for (Control node = control; node != null; node = node.Parent)
            {
                string name = node.GetType().Name;
                if (node is dataAcess.Presentation.IRecordPageHost || name == "PetroXHeader" || name == "frm_login" || name == "frmSplash" || name == "frm_dashboard" || name.StartsWith("Dashboard", StringComparison.Ordinal) ||
                    (node.GetType().FullName ?? "").StartsWith("Microsoft.Reporting.WinForms.", StringComparison.Ordinal) ||
                    name == "frm_DisplaySettings" || string.Equals(node.Tag as string, "PetroX.DisplayPreview", StringComparison.Ordinal)) return true;
            }
            return false;
        }

        internal static float DesignPercentFactor(Control control)
        {
            if (control == null) return 1f;
            Form owner = control as Form ?? control.FindForm();
            if (owner is PL.frm_container) return 1f;
            return Current.ScreenDesignPercent / 100f;
        }

        internal static float DesignScaleFactor(Control control)
        { return PetroXDpi.ScaleFactor * DesignPercentFactor(control); }

        internal static void Apply(Control root)
        {
            if (root?.GetType().FullName == "dataAcess.Presentation.ScreenNavigationDialog") return;
            if (root is Form form && !PetroXBrand.IsDesignMode(form))
            {
                EditableComboSelection.AttachTree(form);
                dataAcess.BaseForm.MoveEntryFocus = RecordTabOrder.Move;
                if (!(form is dataAcess.BaseForm)) ScreenFieldNavigation.Watch(form);
            }
            if (root is PL.frm_login login && !login.IsDisposed && !PetroXBrand.IsDesignMode(login))
            {
                login.ApplyCredentialSpacing(Current);
                return;
            }
            if (root is dataAcess.Presentation.IRecordPageHost host && host.Page!=null && !root.IsDisposed && !root.Disposing)
            {
                var state=states.GetValue(root,CaptureState);
                if (state.Revision != revision)
                {
                    RecordDisplay.Apply(host.Page, Current);
                    if (root is dataAcess.forms.frmMultiReceipt voucher)
                        RecordDisplay.ApplyCompactGrid(host.Page, voucher.HistoryRecords, Current);
                    if (root is Form nativeOwner && host.Page.CustomLedger is System.Windows.Forms.Integration.WindowsFormsHost nativeHost &&
                        nativeHost.Child is DataGridView nativeLedger)
                        RecordNativeStyle.ApplyGrid(nativeLedger, Current, nativeOwner);
                    state.Revision = revision;
                }
                if (root is Form pageForm)
                {
                    dataAcess.Presentation.BranchRecordScreen.AttachHeading(pageForm, host.Page.Heading);
                    if (host.Page.CustomLedger == null) WpfGridCommands.Attach(host.Page.Records, pageForm);
                    if (root is dataAcess.forms.frmMultiReceipt voucher)
                        WpfGridCommands.Attach(voucher.HistoryRecords, pageForm);
                }
                return;
            }
            if (root is Form native && !applying)
            {
                applying=true;
                try
                {
                    if (RecordFormLayout.TryApply(native,Current))
                    {
                        NativeFieldPin.Install(native);
                        states.GetValue(root,CaptureState).Revision=revision;
                        return;
                    }
                }
                finally { applying=false; }
            }
            else if (root!=null && RecordFormLayout.IsInstalled(root.FindForm())) return;
            if (root is PL.PetroXHeader header && !root.IsDisposed && !root.Disposing)
            {
                header.ApplyDisplayStyle(Current.MainMenu, StyleFont(Current.MainMenu));
                return;
            }
            if (root == null || root.IsDisposed || root.Disposing || Excluded(root) || PetroXBrand.IsDesignMode(root)) return;
            bool previous = applying;
            applying = true;
            try
            {
                if ((root as Form ?? root.FindForm()) is PL.frmDailySalesPayment)
                {
                    // The payment dialog measures its own summary, header and footer rows.
                    PetroXDpi.Apply(root);
                    CaptureTree(root);
                    ApplyTree(root);
                    return;
                }
                PL.PetroXMenuLayout.InstallKnownPage(root);
                Control compactRoot = root is Form ? root : root.Parent ?? root;
                using (var batch = new PetroXLayoutBatch(root is Form ? root : root.Parent ?? root))
                {
                PetroXDpi.Apply(root);
                CaptureTree(root);
                ApplyTree(root);
                PetroXCompactFields.Apply(compactRoot);
                PetroXPeriodFields.Apply(compactRoot);
                PetroXCompactFields.ReplaceWithComponents(compactRoot);
                PetroXDpi.RefreshMetrics(root);
                PetroXCompactFields.Refresh(compactRoot);
                }
                PL.PetroXMenuLayout.Refresh(compactRoot);
                PetroXActionLayout.Refresh(compactRoot);
            }
            finally { applying = previous; }
        }

        private static void ApplyTree(Control control)
        {
            if (control is dataAcess.Presentation.IRecordPageHost) { Apply(control); return; }
            if (control is PL.PetroXHeader header && !control.IsDisposed && !control.Disposing)
            {
                header.ApplyDisplayStyle(Current.MainMenu, StyleFont(Current.MainMenu));
                return;
            }
            if (control.IsDisposed || control.Disposing || Excluded(control)) return;
            RecordTabStyle.Apply(control);
            if (control is DataGridView records && records.FindForm() is Form owner &&
                (owner.GetType().Assembly == typeof(RecordFormLayout).Assembly || owner.GetType().Assembly == typeof(dataAcess.BaseForm).Assembly))
            {
                RecordNativeStyle.ApplyGrid(records,Current,owner);
                return;
            }
            ControlState state = states.GetValue(control, CaptureState);
            if (!state.Hooked)
            {
                state.Hooked = true;
                control.ControlAdded += delegate(object sender, ControlEventArgs e)
                {
                    if (!applying) Apply(e.Control);
                };
                if (control is Form form)
                {
                    form.Load += delegate { if (state.Revision != revision) Apply(form); };
                    form.Shown += delegate { if (state.Revision != revision) Apply(form); };
                }
                control.FontChanged += delegate
                {
                    if (!state.Applying && !applying && !control.IsDisposed && !control.Disposing && !Excluded(control)) { state.Revision = -1; Apply(control); }
                };
                if (IsInput(state.Element)) HookFocus(control, state);
                if (control is DataGridView grid) HookGrid(grid);
            }
            if (state.Revision != revision)
            {
                state.Applying = true;
                try
                {
                    ApplyStyle(control, state);
                    state.Revision = revision;
                }
                finally { state.Applying = false; }
            }
            foreach (Control child in control.Controls.Cast<Control>().ToArray()) ApplyTree(child);
        }

        private static ControlState CaptureState(Control control)
        {
            var state = new ControlState { OriginalStyle = control.Font.Style, Element = Classify(control), OriginalBack = CaptureOriginalBackground(control), OriginalFore = control.ForeColor,
                SemanticBackground = DiagnosticField(control) && !OrdinaryBack(control.BackColor) && control.BackColor.ToArgb() != Color.LightSkyBlue.ToArgb() ? (Color?)control.BackColor : null };
            if (control is Button button) { state.OriginalVisualStyle = button.UseVisualStyleBackColor; state.OriginalFlatStyle = button.FlatStyle; }
            if (control is ButtonX dotNet) { state.OriginalDotNetStyle = dotNet.Style; state.OriginalButtonColor = dotNet.ColorTable; state.OriginalButtonScheme = dotNet.ColorScheme; state.OriginalButtonText = dotNet.TextColor; }
            return state;
        }

        private static void CaptureTree(Control root)
        {
            if (root.IsDisposed || Excluded(root)) return;
            states.GetValue(root, CaptureState);
            foreach (Control child in root.Controls.Cast<Control>().ToArray()) CaptureTree(child);
        }

        private static Color CaptureOriginalBackground(Control control)
        {
            if ((control is Label || control is LabelX) && !TypeDescriptor.GetProperties(control)["BackColor"].ShouldSerializeValue(control)) return Color.Transparent;
            return control.BackColor;
        }

        private static DisplayElement? Classify(Control control)
        {
            if (control is DataGridView) return DisplayElement.GridCell;
            if (control is TextBoxBase || control is NumericUpDown) return DisplayElement.TextBox;
            if (control is ComboBox) return DisplayElement.ComboBox;
            if (control is DateTimePicker) return DisplayElement.DateTime;
            if (control is Button || control is ButtonX || control is PL.PetroXButton) return DisplayElement.Button;
            if (control is GroupBox || control is GroupPanel || control is PanelEx && !string.IsNullOrWhiteSpace(control.Text)) return DisplayElement.Title;
            if (control is Label || control is LabelX)
            {
                string name = (control.Name ?? "").ToLowerInvariant();
                return control.Font.SizeInPoints >= 12f || name.Contains("title") || name.Contains("heading") || name.Contains("header")
                    ? DisplayElement.Title : DisplayElement.Label;
            }
            return null;
        }

        private static bool IsInput(DisplayElement? element)
        { return element == DisplayElement.TextBox || element == DisplayElement.ComboBox || element == DisplayElement.DateTime; }

        internal static void ApplySpacing(Control control)
        {
            if (control == null || control.IsDisposed || Excluded(control)) return;
            ControlState state;
            DisplayElement? element = states.TryGetValue(control, out state) ? state.Element : Classify(control);
            if (!element.HasValue) return;
            DisplayStyle style = Current.GetStyle(element.Value);
            float scale = DesignScaleFactor(control);
            control.Margin = style.GetMargin(scale);
            System.Windows.Forms.Padding padding = style.GetPadding(scale);
            control.Padding = element == DisplayElement.Button ? PetroXActionLayout.ButtonPadding(control, padding) : padding;
            if (IsInput(element)) PetroXCompactFields.ApplyInputSpacing(control);
        }

        internal static bool HasSemanticInputBackground(Control control)
        {
            ControlState state;
            return control != null && states.TryGetValue(control, out state) && state.SemanticBackground.HasValue;
        }

        internal static FontStyle OriginalInputFontStyle(Control control)
        {
            ControlState state;
            return states.TryGetValue(control, out state) ? state.OriginalStyle : control.Font.Style;
        }

        internal static Font StyleFont(DisplayStyle style, FontStyle original = FontStyle.Regular, Control control = null)
        {
            // Monetary and total fields retain their emphasis while sharing the category family and point size.
            FontStyle extra = original & FontStyle.Bold;
            float pointSize = Math.Max(1f, style.FontSize * PetroXDpi.PointScale * DesignPercentFactor(control));
            string key = style.FontFamily + "|" + pointSize.ToString(CultureInfo.InvariantCulture) + "|" + (int)(style.FontStyle | extra);
            Font font;
            if (!fonts.TryGetValue(key, out font)) { font = style.CreateFont(extra, pointSize); fonts.Add(key, font); }
            return font;
        }

        internal static void SetControlFont(Control control, Font font)
        {
            if (SameFont(control.Font, font)) return;
            bool previous = applying;
            applying = true;
            try
            {
                control.Font = font;
                if (!SameFont(control.Font, font))
                {
                    using (var sentinel = new Font(font.FontFamily, font.SizeInPoints + 12f, font.Style, GraphicsUnit.Point))
                    { control.Font = sentinel; control.Font = font; }
                }
            }
            finally { applying = previous; }
        }

        private static bool SameFont(Font actual, Font expected)
        {
            return actual != null && expected != null &&
                string.Equals(actual.FontFamily.Name, expected.FontFamily.Name, StringComparison.OrdinalIgnoreCase) &&
                Math.Abs(actual.SizeInPoints - expected.SizeInPoints) < .0001f && actual.Style == expected.Style && actual.Unit == expected.Unit;
        }

        private static void ApplyTitleSurface(PanelEx panel, Color background)
        {
            panel.ColorSchemeStyle = eDotNetBarStyle.Office2007;
            panel.Style.Alignment = StringAlignment.Center;
            panel.Style.Border = eBorderType.SingleLine;
            panel.Style.BorderColor.ColorSchemePart = eColorSchemePart.PanelBorder;
            panel.Style.GradientAngle = 255;
            panel.Style.BackColor1.Alpha = panel.Style.BackColor2.Alpha = 255;
            panel.Style.BackgroundImage = Properties.Resources.inner;
            panel.Style.BackgroundImagePosition = eBackgroundImagePosition.Tile;
            panel.Style.BackgroundImageAlpha = 30;
            if (background.A == 0)
            {
                panel.Style.BackColor1.Color = panel.Style.BackColor2.Color = Color.Empty;
                panel.Style.BackColor1.ColorSchemePart = eColorSchemePart.PanelBackground;
                panel.Style.BackColor2.ColorSchemePart = eColorSchemePart.PanelBackground2;
            }
            else
            {
                panel.Style.BackColor1.Color = background;
                panel.Style.BackColor2.Color = ControlPaint.Light(background, 0.2f);
            }
        }

        private static void ApplyStyle(Control control, ControlState state)
        {
            ApplySpacing(control);
            Color screen = Color.FromArgb(Current.ScreenBackArgb);
            if (control is Form || control is Panel || control is TableLayoutPanel || control is FlowLayoutPanel || control is TabPage)
            {
                // Containers follow the screen background; input and title surfaces are styled separately below.
                if (!(control is GroupPanel) && !(control is PanelEx && !string.IsNullOrWhiteSpace(control.Text))) control.BackColor = screen;
            }
            if (control is DataGridView grid) { ApplyGrid(grid); return; }
            if (state.Element.HasValue)
            {
                DisplayStyle style = Current.GetStyle(state.Element.Value);
                SetControlFont(control, StyleFont(style, state.Element == DisplayElement.Button ? FontStyle.Regular : state.OriginalStyle, control));
                control.ForeColor = Color.FromArgb(style.ForeArgb);
                Color back = Color.FromArgb(style.BackArgb);
                if (IsInput(state.Element) || state.GridEditor)
                {
                    dataAcess.events.ConfigureFocusBackground(control, back);
                    control.BackColor = control.Focused ? state.FocusColor : state.SemanticBackground ?? back;
                }
                else if (state.Element == DisplayElement.Button) ApplyButtonStyle(control, style, state);
                else if (state.Element == DisplayElement.Label) control.BackColor = OrdinaryBack(state.OriginalBack) ? Color.Transparent : state.OriginalBack;
                else control.BackColor = back.A == 0 ? Color.Transparent : back;
                if (control is PanelEx panel)
                {
                    ApplyTitleSurface(panel, back);
                    panel.Style.ForeColor.Color = Color.FromArgb(style.ForeArgb);
                    SetProperty(panel.Style, "PaddingLeft", control.Padding.Left);
                    SetProperty(panel.Style, "PaddingTop", control.Padding.Top);
                    SetProperty(panel.Style, "PaddingRight", control.Padding.Right);
                    SetProperty(panel.Style, "PaddingBottom", control.Padding.Bottom);
                    SetProperty(panel.Style, "Font", control.Font);
                }
                else if (control is GroupPanel group)
                {
                    if (!state.TitleBackgroundCaptured)
                    {
                        state.TitleBack1 = group.Style.BackColor;
                        state.TitleBack2 = group.Style.BackColor2;
                        state.TitleBackgroundCaptured = true;
                    }
                    if (back.A != 0) { group.Style.BackColor = back; group.Style.BackColor2 = back; }
                    else { group.Style.BackColor = state.TitleBack1; group.Style.BackColor2 = state.TitleBack2; }
                    group.Style.TextColor = Color.FromArgb(style.ForeArgb);
                    group.Style.Font = control.Font;
                }
                if (control is ComboBox combo)
                    combo.ItemHeight = Math.Max(18, TextRenderer.MeasureText("إجمالي البيع", combo.Font).Height + 2);
                if (control is DateTimePicker picker) ApplyDatePreview(picker, style);
            }
            else if (control is ButtonBase)
            {
                // Button fonts inherit the quick-entry reference without changing action colors or symbols.
                SetControlFont(control, StyleFont(Current.Label, state.OriginalStyle, control));
            }
            if (control.Parent?.Name == "menuHeadingBox" && control is Label) control.BackColor = Color.Transparent;
            if (control is PanelEx menuTitle && menuTitle.Name == "menuHeadingBox")
                ApplyTitleSurface(menuTitle, Color.FromArgb(Current.Title.BackArgb));
            else if (control is PanelEx plainPanel && string.IsNullOrWhiteSpace(control.Text))
            {
                plainPanel.Style.BackColor1.Color = screen;
                plainPanel.Style.BackColor2.Color = screen;
            }
            if (control is ToolStrip strip)
            {
                SetControlFont(strip, StyleFont(Current.Label, FontStyle.Regular, strip));
                foreach (ToolStripItem item in strip.Items) ApplyToolStripItem(item);
            }
            // Tab captions keep their original tab-control theme. Title settings
            // belong to the screen heading, never the main navigation tabs.
        }

        private static void ApplyButtonStyle(Control control, DisplayStyle style, ControlState state)
        {
            bool custom = Current.ButtonColorsConfigured;
            Color back = Color.FromArgb(style.BackArgb), fore = Color.FromArgb(style.ForeArgb);
            if (control is PL.PetroXButton petro) petro.ApplyDisplayStyle(custom, back, fore);
            if (custom)
            {
                control.BackColor = back;
                control.ForeColor = fore;
                if (control is Button button)
                {
                    button.UseVisualStyleBackColor = false;
                    button.FlatStyle = FlatStyle.Flat;
                    button.FlatAppearance.BorderSize = 1;
                    button.FlatAppearance.BorderColor = Color.FromArgb(Current.FieldBorderArgb);
                }
                if (control is ButtonX dotNet)
                {
                    // Each button owns its palette; changing it never alters the login's shared theme.
                    var scheme = new ColorScheme(eDotNetBarStyle.Office2000);
                    scheme.ItemBackground = scheme.ItemBackground2 = back;
                    scheme.ItemText = scheme.ItemHotText = scheme.ItemPressedText = fore;
                    scheme.ItemHotBackground = scheme.ItemHotBackground2 = ControlPaint.Light(back, .08f);
                    scheme.ItemPressedBackground = scheme.ItemPressedBackground2 = ControlPaint.Dark(back, .08f);
                    scheme.ItemHotBorder = scheme.ItemPressedBorder = Color.FromArgb(Current.FieldBorderArgb);
                    scheme.ItemDisabledBackground = back;
                    scheme.ItemDisabledText = SystemColors.GrayText;
                    dotNet.Style = eDotNetBarStyle.Office2000;
                    dotNet.ColorTable = eButtonColor.Flat;
                    dotNet.ColorScheme = scheme;
                    dotNet.TextColor = fore;
                }
            }
            else
            {
                control.BackColor = state.OriginalBack;
                control.ForeColor = state.OriginalFore;
                if (state.ButtonColorsApplied && control is Button button) { button.FlatStyle = state.OriginalFlatStyle; button.UseVisualStyleBackColor = state.OriginalVisualStyle; }
                if (state.ButtonColorsApplied && control is ButtonX dotNet)
                {
                    dotNet.Style = state.OriginalDotNetStyle; dotNet.ColorTable = state.OriginalButtonColor;
                    dotNet.ColorScheme = state.OriginalButtonScheme; dotNet.TextColor = state.OriginalButtonText;
                }
            }
            state.ButtonColorsApplied = custom;
            if (control is Button compactStandard) PetroXCompactStandardButtonWindow.Apply(compactStandard);
            if (control is ButtonX compactButton) PetroXCompactButtonWindow.Apply(compactButton);
            control.Invalidate();
        }

        private static void ApplyToolStripItem(ToolStripItem item)
        {
            Font font = StyleFont(Current.Label, item.Font.Style, item.Owner);
            if (!SameFont(item.Font, font)) { item.Font = null; item.Font = font; }
            float scale = DesignScaleFactor(item.Owner);
            item.Margin = Current.MainMenu.GetMargin(scale);
            item.Padding = Current.MainMenu.GetPadding(scale);
            if (item is ToolStripDropDownItem menu)
                foreach (ToolStripItem child in menu.DropDownItems) ApplyToolStripItem(child);
        }

        private static void HookFocus(Control control, ControlState state)
        {
            state.FocusColor = Color.FromArgb(225,246,223);
            control.GotFocus += delegate
            {
                RestoreInputColor(control, state);
            };
            control.LostFocus += delegate { RestoreInputColor(control, state); };
            control.Leave += delegate { if (!control.IsDisposed && control.IsHandleCreated) control.BeginInvoke((Action)(() => RestoreInputColor(control, state))); };
            control.BackColorChanged += delegate
            {
                // Read-only variance and validation fields may turn red/green outside focus events.
                // Restore the configured baseline when legacy leave handlers write white or focus colors.
                Color back = control.BackColor;
                if (state.Applying || control.Focused) return;
                if (OrdinaryBack(back) || back.ToArgb() == state.FocusColor.ToArgb())
                {
                    state.SemanticBackground = null;
                    RestoreInputColor(control, state);
                }
                else if (DiagnosticField(control) && back.ToArgb() != Current.GetStyle(state.Element.Value).BackArgb)
                    state.SemanticBackground = back;
            };
        }

        private static bool DiagnosticField(Control control)
        { return control is TextBoxBase && (((TextBoxBase)control).ReadOnly || !control.Enabled); }

        private static void RestoreInputColor(Control control, ControlState state)
        {
            if (control.IsDisposed || Excluded(control) || !state.Element.HasValue) return;
            if (!control.Focused) state.SemanticBackground = null;
            Color color = control.Focused ? state.FocusColor : Color.FromArgb(Current.GetStyle(state.Element.Value).BackArgb);
            if (control.BackColor.ToArgb() == color.ToArgb()) return;
            bool previous = state.Applying;
            state.Applying = true;
            try { control.BackColor = color; control.Invalidate(); }
            finally { state.Applying = previous; }
        }

        // The edit controls and several accounting screens read FormattedValue. Supply
        // the display precision only to the real cell's native Paint override.
        private delegate void TextCellPainter(DataGridViewTextBoxCell cell, Graphics graphics, Rectangle clipBounds,
            Rectangle cellBounds, int rowIndex, DataGridViewElementStates state, object value, object formattedValue,
            string errorText, DataGridViewCellStyle style, DataGridViewAdvancedBorderStyle border, DataGridViewPaintParts parts);
        private static readonly TextCellPainter paintTextCell = (TextCellPainter)typeof(DataGridViewTextBoxCell)
            .GetMethod("Paint", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly)
            .CreateDelegate(typeof(TextCellPainter));

        private static void HookGrid(DataGridView grid)
        {
            // DataGridViewX otherwise paints the raw selected-cell text and marks the paint
            // event handled before any of the application's cell painters receive it.
            if (grid is DataGridViewX themedGrid) themedGrid.PaintEnhancedSelection = false;
            grid.ColumnAdded += delegate { ScheduleGridStyle(grid); };
            grid.DataBindingComplete += delegate { ScheduleGridStyle(grid); };
            grid.HandleCreated += delegate
            {
                ControlState state;
                if (states.TryGetValue(grid, out state) && state.GridRefreshPending)
                { state.GridRefreshPending = false; ScheduleGridStyle(grid); }
            };
            grid.EditingControlShowing += delegate(object sender, DataGridViewEditingControlShowingEventArgs e)
            {
                if (e.Control == null) return;
                if (e.Control is DataGridViewTextBoxEditingControl numberEditor)
                    NumericEditorDisplay.AttachGrid(numberEditor, grid);
                Apply(e.Control);
                ControlState editorState = states.GetValue(e.Control, c => new ControlState { OriginalStyle = c.Font.Style });
                editorState.Element = DisplayElement.GridCell;
                editorState.GridEditor = true;
                SetControlFont(e.Control, StyleFont(Current.GridCell, FontStyle.Regular, grid));
                e.Control.Padding = Current.GridCell.GetPadding(DesignScaleFactor(grid));
                e.Control.Margin = System.Windows.Forms.Padding.Empty;
                PetroXCompactFields.ApplyInputSpacing(e.Control);
                e.Control.ForeColor = Color.FromArgb(Current.GridCell.ForeArgb);
                dataAcess.events.ConfigureFocusBackground(e.Control, Color.FromArgb(Current.GridCell.BackArgb));
                e.Control.BackColor = Color.LightSkyBlue;
            };
            NativeDateGrid.Attach(grid);
            grid.CellFormatting += delegate(object sender, DataGridViewCellFormattingEventArgs e)
            {
                DisplayStyle style = Current.GridCell;
                SetGridFont(e.CellStyle, grid.DefaultCellStyle.Font);
                e.CellStyle.Padding = grid.DefaultCellStyle.Padding;
                // Keep warning, total and material colors that carry a business meaning.
                if (OrdinaryBack(e.CellStyle.BackColor)) e.CellStyle.BackColor = Color.FromArgb(style.BackArgb);
                if (OrdinaryFore(e.CellStyle.ForeColor)) e.CellStyle.ForeColor = Color.FromArgb(style.ForeArgb);
            };
            grid.CellToolTipTextNeeded += delegate(object sender, DataGridViewCellToolTipTextNeededEventArgs e)
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
                var column = grid.Columns[e.ColumnIndex];
                string display = dataAcess.DisplayNumbers.CellText(grid.Rows[e.RowIndex].Cells[e.ColumnIndex].Value,
                    column.HeaderText + " " + column.DataPropertyName);
                if (display != null) e.ToolTipText = display;
            };
            grid.CellPainting += delegate(object sender, DataGridViewCellPaintingEventArgs e)
            {
                var style = e.RowIndex < 0 || e.ColumnIndex < 0 ? Current.GridHeader : Current.GridCell;
                var margin = style.GetMargin(DesignScaleFactor(grid));
                if (!e.Handled && e.RowIndex >= 0 && e.ColumnIndex >= 0 &&
                    e.FormattedValue is string formatted && !string.IsNullOrWhiteSpace(formatted) &&
                    grid.Rows.SharedRow(e.RowIndex).Cells[e.ColumnIndex] is DataGridViewTextBoxCell cell)
                {
                    string display = dataAcess.DisplayNumbers.CellText(e.Value, grid.Columns[e.ColumnIndex].HeaderText);
                    if (display != null && display != formatted)
                    {
                        paintTextCell(cell, e.Graphics, e.ClipBounds, e.CellBounds, e.RowIndex, e.State,
                            e.Value, display, e.ErrorText, e.CellStyle, e.AdvancedBorderStyle, e.PaintParts);
                        e.Handled = true;
                    }
                }
                if (margin == System.Windows.Forms.Padding.Empty) return;
                if (!e.Handled) e.Paint(e.ClipBounds, e.PaintParts);
                DrawCellMargins(e.Graphics, e.CellBounds, margin, grid.BackgroundColor);
                e.Handled = true;
            };
        }

        private static void ScheduleGridStyle(DataGridView grid)
        {
            if (grid.IsDisposed || grid.Disposing) return;
            ControlState state = states.GetValue(grid, CaptureState);
            if (state.GridRefreshPending) return;
            state.GridRefreshPending = true;
            if (!grid.IsHandleCreated) return;
            try
            {
                grid.BeginInvoke(new Action(delegate
                {
                    state.GridRefreshPending = false;
                    if (!grid.IsDisposed && !grid.Disposing) ApplyGrid(grid);
                }));
            }
            catch (InvalidOperationException) { state.GridRefreshPending = false; }
        }

        internal static void DrawCellMargins(Graphics graphics, Rectangle bounds, System.Windows.Forms.Padding margin, Color background)
        {
            using (var brush = new SolidBrush(background))
            {
                graphics.FillRectangle(brush, bounds.Left, bounds.Top, Math.Min(margin.Left, bounds.Width), bounds.Height);
                graphics.FillRectangle(brush, Math.Max(bounds.Left, bounds.Right - margin.Right), bounds.Top, Math.Min(margin.Right, bounds.Width), bounds.Height);
                graphics.FillRectangle(brush, bounds.Left, bounds.Top, bounds.Width, Math.Min(margin.Top, bounds.Height));
                graphics.FillRectangle(brush, bounds.Left, Math.Max(bounds.Top, bounds.Bottom - margin.Bottom), bounds.Width, Math.Min(margin.Bottom, bounds.Height));
            }
        }

        private static bool OrdinaryBack(Color color)
        { return color.IsEmpty || color.ToArgb() == SystemColors.Window.ToArgb() || color.ToArgb() == SystemColors.Control.ToArgb() || color.ToArgb() == Color.White.ToArgb(); }
        private static bool OrdinaryFore(Color color)
        { return color.IsEmpty || color.ToArgb() == SystemColors.ControlText.ToArgb() || color.ToArgb() == SystemColors.WindowText.ToArgb() || color.ToArgb() == Color.Black.ToArgb(); }

        internal static void SetGridFont(DataGridViewCellStyle style, Font font)
        {
            if (font == null || ReferenceEquals(style.Font, font) || SameFont(style.Font, font)) return;
            bool previous = applying;
            applying = true;
            try
            {
                style.Font = font;
                // Some WinForms controls compare GDI pixel sizes. A distinct temporary size
                // forces the exact point metadata when 9.75 and 10 compare equal at 96 DPI.
                if (!SameFont(style.Font, font))
                {
                    using (var sentinel = new Font(font.FontFamily, font.SizeInPoints + 12f, font.Style, GraphicsUnit.Point))
                    { style.Font = sentinel; style.Font = font; }
                }
            }
            finally { applying = previous; }
        }

        private static void ApplyGrid(DataGridView grid)
        {
            DisplayStyle cell = Current.GridCell, header = Current.GridHeader;
            SetControlFont(grid, StyleFont(cell, FontStyle.Regular, grid));
            // Legacy designers sometimes share one style among multiple grids. Work on detached
            // clones so an owned style's change notifications cannot restore another grid's font.
            DataGridViewCellStyle defaultStyle = grid.DefaultCellStyle.Clone();
            SetGridFont(defaultStyle, StyleFont(cell, FontStyle.Regular, grid));
            defaultStyle.ForeColor = Color.FromArgb(cell.ForeArgb);
            defaultStyle.BackColor = Color.FromArgb(cell.BackArgb);
            defaultStyle.Padding = CellInsets(cell, grid);
            grid.DefaultCellStyle = defaultStyle;
            grid.BackgroundColor = Color.FromArgb(Current.GridBackArgb);
            grid.EnableHeadersVisualStyles = false;
            DataGridViewCellStyle columnHeaderStyle = grid.ColumnHeadersDefaultCellStyle.Clone();
            SetGridFont(columnHeaderStyle, StyleFont(header, FontStyle.Regular, grid));
            columnHeaderStyle.ForeColor = Color.FromArgb(header.ForeArgb);
            columnHeaderStyle.BackColor = Color.FromArgb(header.BackArgb);
            columnHeaderStyle.Padding = CellInsets(header, grid);
            grid.ColumnHeadersDefaultCellStyle = columnHeaderStyle;
            DataGridViewCellStyle rowHeaderStyle = grid.RowHeadersDefaultCellStyle.Clone();
            SetGridFont(rowHeaderStyle, StyleFont(header, FontStyle.Regular, grid));
            rowHeaderStyle.ForeColor = Color.FromArgb(header.ForeArgb);
            rowHeaderStyle.BackColor = Color.FromArgb(header.BackArgb);
            rowHeaderStyle.Padding = CellInsets(header, grid);
            grid.RowHeadersDefaultCellStyle = rowHeaderStyle;
            foreach (DataGridViewColumn column in grid.Columns)
            {
                ColumnState state = columns.GetValue(column, c => new ColumnState
                {
                    SemanticBack = !OrdinaryBack(c.DefaultCellStyle.BackColor),
                    SemanticFore = !OrdinaryFore(c.DefaultCellStyle.ForeColor),
                    LastBack = c.DefaultCellStyle.BackColor,
                    LastFore = c.DefaultCellStyle.ForeColor
                });
                SetGridFont(column.HeaderCell.Style, StyleFont(header, FontStyle.Regular, grid));
                column.HeaderCell.Style.ForeColor = Color.FromArgb(header.ForeArgb);
                column.HeaderCell.Style.BackColor = Color.FromArgb(header.BackArgb);
                column.HeaderCell.Style.Padding = CellInsets(header, grid);
                column.DefaultCellStyle.Padding = CellInsets(cell, grid);
                SetGridFont(column.DefaultCellStyle, defaultStyle.Font);
                if (!state.SemanticBack && (OrdinaryBack(column.DefaultCellStyle.BackColor) || column.DefaultCellStyle.BackColor.ToArgb() == state.LastBack.ToArgb()))
                {
                    column.DefaultCellStyle.BackColor = Color.FromArgb(cell.BackArgb);
                    state.LastBack = column.DefaultCellStyle.BackColor;
                }
                if (!state.SemanticFore && (OrdinaryFore(column.DefaultCellStyle.ForeColor) || column.DefaultCellStyle.ForeColor.ToArgb() == state.LastFore.ToArgb()))
                {
                    column.DefaultCellStyle.ForeColor = Color.FromArgb(cell.ForeArgb);
                    state.LastFore = column.DefaultCellStyle.ForeColor;
                }
            }
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            float scale = DesignScaleFactor(grid);
            grid.RowTemplate.MinimumHeight = Math.Max((int)Math.Ceiling(22 * scale), TextRenderer.MeasureText("إجمالي البيع", grid.Font).Height + (int)Math.Ceiling(6 * scale) + CellInsets(cell, grid).Vertical);
            grid.Invalidate();
        }

        private static void SetProperty(object target, string name, object value)
        {
            PropertyInfo property = target?.GetType().GetProperty(name, BindingFlags.Public | BindingFlags.Instance);
            if (property != null && property.CanWrite) property.SetValue(target, value, null);
        }

        internal static System.Windows.Forms.Padding CellInsets(DisplayStyle style, Control control = null)
        {
            float scale = DesignScaleFactor(control);
            var margin = style.GetMargin(scale);
            var padding = style.GetPadding(scale);
            return new System.Windows.Forms.Padding(margin.Left + padding.Left, margin.Top + padding.Top,
                margin.Right + padding.Right, margin.Bottom + padding.Bottom);
        }

        internal static void ApplyDatePreview(DateTimePicker picker, DisplayStyle style)
        {
            if (picker == null || picker.IsDisposed || style == null) return;
            ApplyDateFormat(picker);
            SetControlFont(picker, StyleFont(style, FontStyle.Regular, picker));
            picker.ForeColor = Color.FromArgb(style.ForeArgb);
            picker.BackColor = Color.FromArgb(style.BackArgb);
            if (!SameFont(picker.CalendarFont, picker.Font)) { picker.CalendarFont = null; picker.CalendarFont = picker.Font; }
            picker.CalendarForeColor = Color.FromArgb(style.ForeArgb);
            picker.CalendarMonthBackground = Color.FromArgb(style.BackArgb);
            picker.CalendarTitleForeColor = Color.FromArgb(style.ForeArgb);
            picker.CalendarTitleBackColor = Color.FromArgb(style.BackArgb);
            dates.GetValue(picker, p => new DateFieldWindow(p)).SetStyle(style);
            picker.Invalidate();
        }

        internal static void ApplyDateFormat(DateTimePicker picker)
        {
            if (picker == null || picker.IsDisposed || picker.Format == DateTimePickerFormat.Time) return;
            string format = DateEditorFormat(picker);
            if (picker.RightToLeftLayout) picker.RightToLeftLayout = false;
            if (picker.RightToLeft != RightToLeft.No) picker.RightToLeft = RightToLeft.No;
            if (picker.CustomFormat != format) picker.CustomFormat = format;
            if (picker.Format != DateTimePickerFormat.Custom) picker.Format = DateTimePickerFormat.Custom;
        }

        private static string DateEditorFormat(DateTimePicker picker)
        {
            string format = "dd/MM/yyyy";
            string previous = picker.CustomFormat ?? "";
            if (picker.Format == DateTimePickerFormat.Custom && previous.Length > 0 && previous.IndexOf('d') < 0) return previous;
            int time = previous.IndexOf("HH", StringComparison.Ordinal);
            if (time < 0) time = previous.IndexOf("hh", StringComparison.Ordinal);
            if (time >= 0) format += "   " + previous.Substring(time);
            return format;
        }

        internal static string DateNativeFormat(string format, bool rightToLeft)
        {
            if (!rightToLeft) return format;
            return string.Concat(Regex.Matches(format, @"'[^']*'|[a-zA-Z]+|[^a-zA-Z']+")
                .Cast<Match>().Reverse().Select(part => part.Value));
        }

        // Both focus states use the same native date formatter and segment layout.
        // Only its ordinary text/background colors are mapped to the saved palette;
        // native selection, checkbox, arrow and calendar behavior remain intact.
        private sealed class DateFieldWindow : NativeWindow
        {
            private readonly DateTimePicker picker;
            private DisplayStyle style;
            private bool rendering;
            public DateFieldWindow(DateTimePicker picker)
            {
                this.picker = picker;
                picker.HandleCreated += delegate
                {
                    if (Handle == picker.Handle) return;
                    if (Handle != IntPtr.Zero) ReleaseHandle();
                    AssignHandle(picker.Handle);
                    ApplyNativeFormat();
                };
                picker.HandleDestroyed += delegate { if (Handle != IntPtr.Zero) ReleaseHandle(); };
                picker.ValueChanged += delegate { picker.Invalidate(); };
                picker.FormatChanged += delegate { ApplyDateFormat(picker); };
                picker.GotFocus += delegate { picker.Invalidate(); };
                picker.LostFocus += delegate { picker.Invalidate(); };
                picker.Disposed += delegate { if (Handle != IntPtr.Zero) ReleaseHandle(); };
                if (picker.IsHandleCreated) AssignHandle(picker.Handle);
            }
            internal void SetStyle(DisplayStyle value) { style = value.Clone(); ApplyNativeFormat(); }
            private string NativeFormat()
            {
                var layout = new StringBuilder(8);
                bool rightToLeft = GetLocaleInfoEx(null, 0x70, layout, layout.Capacity) > 0 && layout.ToString() == "1";
                return DateNativeFormat(DateEditorFormat(picker), rightToLeft);
            }
            private void ApplyNativeFormat()
            {
                if (Handle == IntPtr.Zero || picker.IsDisposed || picker.Format != DateTimePickerFormat.Custom) return;
                SendDateFormat(Handle, 0x1032, IntPtr.Zero, NativeFormat());
            }
            protected override void WndProc(ref Message message)
            {
                if ((message.Msg == 0x1032 || message.Msg == 0x1005) && picker.Format == DateTimePickerFormat.Custom)
                {
                    IntPtr original = message.LParam;
                    IntPtr format = message.Msg == 0x1032 ? Marshal.StringToHGlobalUni(NativeFormat()) : Marshal.StringToHGlobalAnsi(NativeFormat());
                    try { message.LParam = format; base.WndProc(ref message); }
                    finally { message.LParam = original; Marshal.FreeHGlobal(format); }
                    return;
                }
                if (style == null || picker.IsDisposed || rendering)
                { base.WndProc(ref message); return; }
                if (picker.Format == DateTimePickerFormat.Custom &&
                    (message.Msg == 0x0F || message.Msg == 0x318 || message.Msg == 0x07))
                    ApplyDateFormat(picker);
                if (message.Msg == 0x0F)
                {
                    DatePaintInfo paint;
                    IntPtr dc = BeginPaint(picker.Handle, out paint);
                    try { if (dc != IntPtr.Zero) RenderNativeDate(dc); }
                    finally { EndPaint(picker.Handle, ref paint); }
                    message.Result = IntPtr.Zero;
                    return;
                }
                if (message.Msg == 0x318 && message.WParam != IntPtr.Zero)
                {
                    RenderNativeDate(message.WParam);
                    message.Result = IntPtr.Zero;
                    return;
                }
                base.WndProc(ref message);
                if (message.Msg == 0x001A) ApplyNativeFormat();
            }
            private void RenderNativeDate(IntPtr target)
            {
                Size size = picker.ClientSize;
                if (size.Width < 1 || size.Height < 1) return;
                rendering = true;
                try
                {
                    // GDI writes no alpha channel, so use an opaque RGB bitmap.
                    using (var bitmap = new Bitmap(size.Width, size.Height, System.Drawing.Imaging.PixelFormat.Format24bppRgb))
                    {
                        using (Graphics graphics = Graphics.FromImage(bitmap))
                        {
                            graphics.Clear(SystemColors.Window);
                            IntPtr dc = graphics.GetHdc();
                            try
                            {
                                Message nativePaint = Message.Create(picker.Handle, 0x318, dc, new IntPtr(0x1C));
                                base.WndProc(ref nativePaint);
                            }
                            finally { graphics.ReleaseHdc(dc); }
                        }
                        TintDateArea(bitmap);
                        // WM_PRINT supplies an RTL-layout DC for mirrored controls, while
                        // this bitmap already contains the native physical text layout.
                        // Keep the destination physical so printing cannot mirror glyphs.
                        uint originalLayout = SetLayout(target, 0);
                        try { using (Graphics graphics = Graphics.FromHdc(target)) graphics.DrawImageUnscaled(bitmap, Point.Empty); }
                        finally { SetLayout(target, originalLayout); }
                    }
                }
                finally { rendering = false; }
            }
            private void TintDateArea(Bitmap bitmap)
            {
                DateTimePickerInfo info = new DateTimePickerInfo { cbSize = Marshal.SizeOf(typeof(DateTimePickerInfo)) };
                SendMessage(picker.Handle, 0x100E, IntPtr.Zero, ref info);
                Rectangle area = new Rectangle(1, 1, Math.Max(0, bitmap.Width - 2), Math.Max(0, bitmap.Height - 2));
                if (info.rcButton.Right > info.rcButton.Left)
                {
                    if (info.rcButton.Left < bitmap.Width / 2) { int right = area.Right; area.X = Math.Max(area.X, info.rcButton.Right + 1); area.Width = Math.Max(0, right - area.X); }
                    else area.Width = Math.Max(0, Math.Min(area.Right, info.rcButton.Left) - area.X);
                }
                if (picker.ShowCheckBox && info.rcCheck.Right > info.rcCheck.Left)
                {
                    if (info.rcCheck.Left < bitmap.Width / 2) { int right = area.Right; area.X = Math.Max(area.X, info.rcCheck.Right + 1); area.Width = Math.Max(0, right - area.X); }
                    else area.Width = Math.Max(0, Math.Min(area.Right, info.rcCheck.Left) - area.X);
                }
                area.Intersect(new Rectangle(Point.Empty, bitmap.Size));
                if (area.Width < 1 || area.Height < 1) return;
                Rectangle selection = Rectangle.Empty;
                Color selected = SystemColors.Highlight;
                if (picker.Focused)
                {
                    for (int y = area.Top; y < area.Bottom; y++)
                        for (int x = area.Left; x < area.Right; x++)
                        {
                            Color pixel = bitmap.GetPixel(x, y);
                            if (pixel.R == selected.R && pixel.G == selected.G && pixel.B == selected.B)
                                selection = selection.IsEmpty ? new Rectangle(x, y, 1, 1) : Rectangle.Union(selection, new Rectangle(x, y, 1, 1));
                        }
                }
                Color back = picker.Focused && picker.BackColor.A == 255 ? picker.BackColor : Color.FromArgb(style.BackArgb);
                bool editable = picker.Enabled && (!picker.ShowCheckBox || picker.Checked);
                Color fore = editable ? Color.FromArgb(style.ForeArgb) : SystemColors.GrayText;
                Color nativeFore = editable ? SystemColors.WindowText : SystemColors.GrayText;
                int nativeBackBrightness = (SystemColors.Window.R * 77 + SystemColors.Window.G * 150 + SystemColors.Window.B * 29 + 128) / 256;
                int nativeForeBrightness = (nativeFore.R * 77 + nativeFore.G * 150 + nativeFore.B * 29 + 128) / 256;
                int nativeContrast = nativeBackBrightness - nativeForeBrightness;
                var data = bitmap.LockBits(new Rectangle(Point.Empty, bitmap.Size), System.Drawing.Imaging.ImageLockMode.ReadWrite, System.Drawing.Imaging.PixelFormat.Format24bppRgb);
                try
                {
                    byte[] pixels = new byte[data.Stride * data.Height];
                    Marshal.Copy(data.Scan0, pixels, 0, pixels.Length);
                    for (int y = area.Top; y < area.Bottom; y++)
                        for (int x = area.Left; x < area.Right; x++)
                        {
                            if (!selection.IsEmpty && selection.Contains(x, y)) continue;
                            int offset = y * data.Stride + x * 3;
                            int blue = pixels[offset], green = pixels[offset + 1], red = pixels[offset + 2];
                            // ClearType also has colored edge pixels. Convert its coverage
                            // before tinting so disabled text cannot retain colored fringes.
                            // The complete selected segment was excluded above; the native
                            // checkbox and drop-down button are outside this text area.
                            int brightness = (red * 77 + green * 150 + blue * 29 + 128) / 256;
                            int coverage = nativeContrast == 0 ? 0 : (int)Math.Round(255.0 * (nativeBackBrightness - brightness) / nativeContrast);
                            coverage = Math.Max(0, Math.Min(255, coverage));
                            pixels[offset] = (byte)(back.B + (fore.B - back.B) * coverage / 255);
                            pixels[offset + 1] = (byte)(back.G + (fore.G - back.G) * coverage / 255);
                            pixels[offset + 2] = (byte)(back.R + (fore.R - back.R) * coverage / 255);
                        }
                    Marshal.Copy(pixels, 0, data.Scan0, pixels.Length);
                }
                finally { bitmap.UnlockBits(data); }
            }
        }

        [StructLayout(LayoutKind.Sequential)] private struct NativeRect { public int Left, Top, Right, Bottom; }
        [StructLayout(LayoutKind.Sequential)] private struct DateTimePickerInfo
        {
            public int cbSize;
            public NativeRect rcCheck;
            public int stateCheck;
            public NativeRect rcButton;
            public int stateButton;
            public IntPtr hwndEdit, hwndUD, hwndDropDown;
        }
        [StructLayout(LayoutKind.Sequential)] private struct DatePaintInfo
        {
            public IntPtr dc;
            public int erase;
            public NativeRect paint;
            public int restore, update;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)] public byte[] reserved;
        }
        [DllImport("user32.dll")] private static extern IntPtr BeginPaint(IntPtr window, out DatePaintInfo paint);
        [DllImport("user32.dll")] private static extern bool EndPaint(IntPtr window, ref DatePaintInfo paint);
        [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, ref DateTimePickerInfo info);
        [DllImport("gdi32.dll")] private static extern uint SetLayout(IntPtr dc, uint layout);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] private static extern int GetLocaleInfoEx(string locale, uint type, StringBuilder value, int length);
        [DllImport("user32.dll", EntryPoint = "SendMessageW", CharSet = CharSet.Unicode)] private static extern IntPtr SendDateFormat(IntPtr window, int message, IntPtr parameter, string format);
    }
}
