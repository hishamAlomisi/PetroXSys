using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using System.Xml.Linq;

internal static class SpacingSettingsRegression
{
    private static Assembly product;
    private static readonly BindingFlags all = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
    private static int passed;
    private static Type Type(string name) { return product.GetType("Station_System." + name, true); }
    private static object Get(object value, string name) { var t = value as Type ?? value.GetType(); var p = t.GetProperty(name, all); return p != null ? p.GetValue(value is Type ? null : value, null) : t.GetField(name, all).GetValue(value is Type ? null : value); }
    private static void Set(object value, string name, object data) { var t = value as Type ?? value.GetType(); var p = t.GetProperty(name, all); if (p != null) p.SetValue(value is Type ? null : value, data, null); else t.GetField(name, all).SetValue(value is Type ? null : value, data); }
    private static object Call(object value, string name, params object[] args) { return (value as Type ?? value.GetType()).GetMethods(all).First(m => m.Name == name && m.GetParameters().Length == args.Length).Invoke(value is Type ? null : value, args); }
    private static void Check(bool value, string name) { if (!value) throw new Exception(name); passed++; }
    private static Control Find(Control root, string name) { return root.Controls.Find(name, true).Single(); }
    private static readonly string[] Categories = { "Title", "Label", "TextBox", "ComboBox", "GridHeader", "GridCell", "DateTime", "MainMenu", "Button" };
    private static readonly string[] Spacing = { "MarginLeft", "MarginTop", "MarginRight", "MarginBottom", "PaddingLeft", "PaddingTop", "PaddingRight", "PaddingBottom" };
    [STAThread]
    private static int Main(string[] args)
    {
        string runtime = Path.GetFullPath(args[0]), output = Path.GetFullPath(args[1]); Directory.CreateDirectory(output);
        AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs e) { string file = Path.Combine(runtime, new AssemblyName(e.Name).Name + ".dll"); return File.Exists(file) ? Assembly.LoadFrom(file) : null; };
        product = Assembly.LoadFrom(Path.Combine(runtime, "PetroX.exe"));
        try
        {
            Application.EnableVisualStyles(); Call(Type("PetroXDpi"), "InitializeApplication");
            object preferences = Call(Type("DisplayPreferences"), "CreateDefaults");
            Check((int)Get(preferences, "ScreenDesignPercent") == 80, "Default screen design percentage starts at 80% for application screens");
            Set(preferences, "ScreenDesignPercent", 70);
            Check(Convert.ToInt32(Get(preferences, "FieldLabelAlignment")) == 0, "Default label alignment points toward its input");
            for (int category = 0; category < Categories.Length; category++)
            {
                object style = Get(preferences, Categories[category]);
                Set(style, "FontFamily", "Segoe UI");
                for (int field = 0; field < Spacing.Length; field++) Set(style, Spacing[field], category + field + 1);
            }
            Set(preferences, "FieldLabelAlignment", Enum.ToObject(Type("FieldLabelAlignment"), 3));
            object clone = Call(preferences, "Clone"); Set(Get(clone, "Label"), "PaddingLeft", 60);
            Check((int)Get(clone, "ScreenDesignPercent") == 70, "Screen design percentage survives draft cloning");
            Check((int)Get(Get(preferences, "Label"), "PaddingLeft") == 6, "Editing cloned spacing leaves saved draft unchanged");
            string file = Path.Combine(output, "spacing-roundtrip.xml"); Call(Type("PetroXDisplay"), "SaveToPath", preferences, file);
            object loaded = Call(Type("PetroXDisplay"), "LoadFromPath", file);
            Check((int)Get(loaded, "ScreenDesignPercent") == 70, "Screen design percentage survives XML round trip");
            string shared = (string)Call(Type("DisplaySettingsRepository"), "Serialize", preferences);
            Check((int)Get(Call(Type("DisplaySettingsRepository"), "Deserialize", shared), "ScreenDesignPercent") == 70,
                "Screen design percentage survives shared JSON round trip without database access");
            Check((int)Get(Call(Type("DisplaySettingsRepository"), "Deserialize", shared.Replace("\"ScreenDesignPercent\":70,", "")), "ScreenDesignPercent") == 80,
                "Older shared settings acquire the current 80% screen default");
            Check(Convert.ToInt32(Get(loaded, "FieldLabelAlignment")) == 3, "Label alignment survives XML round trip");
            foreach (string category in Categories)
                Check(Spacing.All(field => (int)Get(Get(loaded, category), field) == (int)Get(Get(preferences, category), field)), category + " directional spacing survives XML round trip");
            XDocument legacy = XDocument.Load(file);
            legacy.Root.Attributes().Where(a => a.Name.LocalName == "fieldLabelAlignment").Remove();
            legacy.Root.Attributes().Where(a => a.Name.LocalName == "screenDesignPercent").Remove();
            foreach (XElement node in legacy.Root.Elements()) node.Attributes().Where(a => a.Name.LocalName.StartsWith("margin", StringComparison.OrdinalIgnoreCase) || a.Name.LocalName.StartsWith("padding", StringComparison.OrdinalIgnoreCase)).Remove();
            string legacyPath = Path.Combine(output, "spacing-legacy.xml"); legacy.Save(legacyPath);
            object migrated = Call(Type("PetroXDisplay"), "LoadFromPath", legacyPath);
            Check((int)Get(migrated, "ScreenDesignPercent") == 80, "Older XML settings acquire the current 80% screen default");
            foreach (int percentage in new[] { 0, 101 })
            {
                object invalidScale = Call(preferences, "Clone");
                Set(invalidScale, "ScreenDesignPercent", percentage);
                bool invalidScaleRejected = false;
                try { Call(invalidScale, "ValidateStored"); } catch (TargetInvocationException) { invalidScaleRejected = true; }
                Check(invalidScaleRejected, "Screen design percentage rejects out-of-range " + percentage);
            }
            object migrationDefaults = Call(Type("DisplayPreferences"), "CreateDefaults");
            Check(Categories.All(category => Spacing.All(field => (int)Get(Get(migrated, category), field) == (int)Get(Get(migrationDefaults, category), field))), "Older settings acquire default row gaps without changing saved styles");
            Check(Convert.ToInt32(Get(migrated, "FieldLabelAlignment")) == 0, "Older settings use input-facing label alignment");
            Check((string)Get(Get(migrated, "Title"), "FontFamily") == "Segoe UI", "Older settings keep the previously selected font");
            object invalid = Call(preferences, "Clone"); Set(Get(invalid, "Label"), "MarginLeft", -1);
            bool rejected = false; try { Call(invalid, "Validate"); } catch (TargetInvocationException) { rejected = true; }
            Check(rejected, "Negative spacing is rejected");
            invalid = Call(preferences, "Clone"); Set(invalid, "FieldLabelAlignment", Enum.ToObject(Type("FieldLabelAlignment"), 99));
            rejected = false; try { Call(invalid, "Validate"); } catch (TargetInvocationException) { rejected = true; }
            Check(rejected, "Undefined label alignment is rejected");
            Set(Type("PetroXDisplay"), "current", migrated);
            object boldPreferences = Call(migrated, "Clone"); Set(Get(boldPreferences, "TextBox"), "FontStyle", FontStyle.Bold);
            using (Control generated = (Control)Activator.CreateInstance(Type("PetroXTextField")))
            {
                Call(generated, "ApplyPreferences", boldPreferences); Check(((Control)Get(generated, "InputControl")).Font.Bold, "Generated text field accepts configured bold style");
                Call(generated, "ApplyPreferences", migrated); Check(!((Control)Get(generated, "InputControl")).Font.Bold, "Generated text field resets configured bold to regular");
            }
            using (var originalFont = new Font("Segoe UI", 9f, FontStyle.Bold))
            {
                var businessInput = new TextBox { Font = originalFont }; Call(Type("PetroXDisplay"), "CaptureTree", businessInput);
                using (Control adopted = (Control)Activator.CreateInstance(Type("PetroXTextField"), all, null, new object[] { new Label { Text = "الإجمالي" }, new Control[] { businessInput }, true }, null))
                {
                    Call(adopted, "ApplyPreferences", migrated); Check(businessInput.Font.Bold, "Adopted monetary field retains its original bold emphasis");
                }
            }
            using (var configuredFont = new Font("Segoe UI", 9f, FontStyle.Bold))
            {
                var regularInput = new TextBox(); Call(Type("PetroXDisplay"), "CaptureTree", regularInput); regularInput.Font = configuredFont;
                using (Control adopted = (Control)Activator.CreateInstance(Type("PetroXTextField"), all, null, new object[] { new Label { Text = "الاسم" }, new Control[] { regularInput }, true }, null))
                {
                    Call(adopted, "ApplyPreferences", boldPreferences); Call(adopted, "ApplyPreferences", migrated);
                    Check(!regularInput.Font.Bold, "Adopted regular field resets configured bold using its original style");
                }
            }
            using (Form settings = (Form)Activator.CreateInstance(Type("PL.frm_DisplaySettings")))
            {
                settings.Opacity = 0; settings.ShowInTaskbar = false; settings.Show(); Application.DoEvents();
                var designPercent = (NumericUpDown)Find(settings, "screenDesignPercent");
                Check(designPercent.Minimum == 1 && designPercent.Maximum == 100 && designPercent.Value == 80,
                    "Display settings expose the saved percentage as a single-line numeric editor");
                designPercent.Value = 70;
                Check((int)Get(Get(settings, "draft"), "ScreenDesignPercent") == 70 && (int)Get(migrated, "ScreenDesignPercent") == 80,
                    "Editing screen design percentage changes only the unsaved settings draft");
                Call(settings, "LoadDraft", migrated);
                Check(designPercent.Value == 80, "Reloading settings restores the saved screen design percentage");
                var alignment = (ComboBox)Find(settings, "fieldLabelAlignment");
                Check(alignment.Items.Count == 4 && alignment.SelectedIndex == 0, "Only field-label row exposes the alignment choices with input-facing default");
                Check(Categories.All(category => Find(settings, "spacing" + category) is Button), "Every style row has its spacing icon");
                using (var bitmap = new Bitmap(settings.Width, settings.Height)) { settings.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size)); bitmap.Save(Path.Combine(output, "display-settings-spacing.png")); }
                object largePreview = Call(migrated, "Clone");
                foreach (string category in new[] { "Label", "TextBox", "ComboBox", "DateTime" }) Set(Get(largePreview, category), "FontSize", 18f);
                Call(settings, "LoadDraft", largePreview);
                ((TabControl)Find(settings, "displayTabs")).SelectedIndex = 1; Application.DoEvents();
                foreach (string choice in new[] { "Left", "Center", "Right", "TowardInput" })
                {
                    alignment.SelectedIndex = (int)Enum.Parse(Type("FieldLabelAlignment"), choice); Application.DoEvents();
                    Check(((Label)Get(settings, "previewLabel")).TextAlign == (choice == "Center" ? ContentAlignment.MiddleCenter : choice == "Right" ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft), "Large-font preview uses requested " + choice + " label alignment");
                }
                using (var bitmap = new Bitmap(settings.Width, settings.Height)) { settings.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size)); bitmap.Save(Path.Combine(output, "display-preview-large-spacing.png")); }
                int[] largeHeights = settings.Controls.Find("previewField", true).Select(field => field.Height).ToArray();
                ((Button)Find(settings, "resetDisplay")).PerformClick(); Application.DoEvents();
                Check((bool)Get(settings, "dirty") && designPercent.Value == 80,
                    "Restore defaults updates the draft immediately and leaves it pending save");
                int[] resetHeights = settings.Controls.Find("previewField", true).Select(field => field.Height).ToArray();
                Check(resetHeights.Zip(largeHeights, (small, large) => small < large).All(value => value), "Preview fields shrink naturally when returning from 18pt to defaults");
                var refreshHeights = new System.Collections.Generic.List<string>();
                for (int refresh = 0; refresh < 10; refresh++)
                {
                    Call(settings, "RefreshPreview"); Application.DoEvents();
                    refreshHeights.Add(string.Join(",", settings.Controls.Find("previewField", true).Select(field => field.Height)));
                }
                int[] refreshedHeights = settings.Controls.Find("previewField", true).Select(field => field.Height).ToArray();
                string fieldMetrics = string.Join(";", settings.Controls.Find("previewField", true).Select(field =>
                    field.Name + ":" + field.Height + "[" + string.Join(",", field.Controls.Cast<Control>().Select(child =>
                        child.Name + "=" + child.Height + "/" + child.MinimumSize.Height + "/" + child.Font.Height)) + "]"));
                Check(resetHeights.SequenceEqual(refreshedHeights), "Repeated preview refreshes do not grow field heights: " + string.Join(",", resetHeights) + " vs " + string.Join(",", refreshedHeights) + " [" + string.Join(";", refreshHeights) + "] " + fieldMetrics);
                using (var bitmap = new Bitmap(settings.Width, settings.Height)) { settings.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size)); bitmap.Save(Path.Combine(output, "display-preview-default-spacing.png")); }
                Set(settings, "dirty", false);
                settings.Close();
            }
            object sourceStyle = Get(preferences, "TextBox");
            using (Form dialog = (Form)Activator.CreateInstance(Type("PL.DisplaySpacingDialog"), all, null, new object[] { "مربعات النص", sourceStyle }, null))
            {
                Check(((TabControl)Find(dialog, "spacingTabs")).TabPages.Count == 2, "Spacing dialog has separate external and internal tabs");
                Check(!((CheckBox)Find(dialog, "marginAllDirections")).Checked, "Unequal margins open with separate directional editing");
                var allDirections = (CheckBox)Find(dialog, "marginAllDirections"); var allValue = (NumericUpDown)Find(dialog, "marginAllValue");
                allDirections.Checked = true; allValue.Value = 12;
                Check(new[] { "Top", "Right", "Bottom", "Left" }.All(direction => ((NumericUpDown)Find(dialog, "margin" + direction)).Value == 12), "One margin value updates all four directions");
                allDirections.Checked = false; ((NumericUpDown)Find(dialog, "marginLeft")).Value = 7;
                ((CheckBox)Find(dialog, "paddingAllDirections")).Checked = true; ((NumericUpDown)Find(dialog, "paddingAllValue")).Value = 5;
                Check((int)Get(sourceStyle, "MarginTop") == 4, "Dialog edits do not mutate their source before approval");
                dialog.Opacity = 0; dialog.ShowInTaskbar = false; dialog.Show(); Application.DoEvents();
                using (var bitmap = new Bitmap(dialog.Width, dialog.Height)) { dialog.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size)); bitmap.Save(Path.Combine(output, "spacing-dialog.png")); }
                ((Button)Find(dialog, "applySpacing")).PerformClick();
                object result = Get(dialog, "Result");
                Check((int)Get(result, "MarginLeft") == 7 && (int)Get(result, "MarginTop") == 12 && (int)Get(result, "MarginRight") == 12 && (int)Get(result, "MarginBottom") == 12, "Approving dialog returns mixed directional margins");
                Check(new[] { "PaddingTop", "PaddingRight", "PaddingBottom", "PaddingLeft" }.All(direction => (int)Get(result, direction) == 5), "Approving dialog returns uniform padding");
            }
            Console.WriteLine("Passed=" + passed + " Failed=0"); return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }
}
