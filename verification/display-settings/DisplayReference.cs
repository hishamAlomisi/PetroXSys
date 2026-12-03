using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using System.Windows.Forms.Integration;
using Microsoft.Win32;
using W = System.Windows;
using WC = System.Windows.Controls;
using WM = System.Windows.Media;
using WI = System.Windows.Media.Imaging;

internal static class DisplayReference
{
    private const BindingFlags Instance = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
    private const BindingFlags Static = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;
    private static Assembly product;
    private static Size viewport;
    private static object displayDefaults;
    private static readonly HashSet<string> LayoutConstructors = new HashSet<string>(StringComparer.Ordinal)
    {
        "Station_System.PL.frm_AccountNotifications", "Station_System.PL.frm_BasicSystemSettings",
        "Station_System.PL.frm_DashboardItems", "Station_System.PL.frm_DashboardPermissions",
        "Station_System.PL.frm_TankConsumptionHistory", "Station_System.PL.frm_TankConsumptionStart",
        "Station_System.PL.frm_TankQuantityReport", "Station_System.PL.frm_TankTransfer",
        "Station_System.PL.frm_TanksSetup", "dataAcess.forms.frmRecivingFound"
    };
    private static readonly HashSet<string> Hosted = new HashSet<string>(StringComparer.Ordinal)
    {
        "frmAccountsReports", "frm_AccountingReport", "frm_TanksSetup", "frm_TankQuantityReport",
        "frm_TankTransfer", "frm_TankConsumptionStart", "frm_TankConsumptionHistory",
        "frm_BasicSystemSettings", "frm_AccountNotifications", "frm_DashboardItems",
        "frm_DashboardPermissions", "frm_accounts", "frm_Users", "frm_RecivingFound",
        "frm_SpeandingFound", "frmBuies", "frmReturnsMaterials", "frmDailySalse3", "frmDailySalse2",
        "frmFirstAmountMaterials", "frmPumps", "frmFirstAmounts", "frmSpending", "frmRecivingFound",
        "frm_BranshesAccounts", "frm_AccountsGroups", "frm_BranchesGroups", "frm_ProtectedAccountException",
        "frm_PersonalInfo", "frm_getContent", "frm_ProfessorNoteBook", "frm_History", "frmIncomMaterials"
    };
    private static readonly HashSet<string> BitmapSamples = new HashSet<string>(StringComparer.Ordinal)
    {
        "frmAccountsReports", "frm_AccountingReport", "frm_TankTransfer", "frm_accounts",
        "frm_RecivingFound", "frmRecivingFound", "frmDailySalse3"
    };

    [STAThread]
    private static int Main(string[] args)
    {
        try
        {
            string runtime = Path.GetFullPath(args[0]);
            string output = Path.GetFullPath(args[1]);
            bool bitmaps = !args.Contains("--skip-bitmaps");
            bool gregorian = args.Contains("--gregorian-calendar");
            var windowsCulture = CultureInfo.CurrentCulture;
            if (gregorian)
                System.Threading.Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("ar-EG");
            Directory.CreateDirectory(output);
            string report = Path.Combine(output, "reference.json");
            if (File.Exists(report)) throw new IOException("An existing reference is immutable: " + report);
            AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs e)
            {
                string dependency = Path.Combine(runtime, new AssemblyName(e.Name).Name + ".dll");
                return File.Exists(dependency) ? Assembly.LoadFrom(dependency) : null;
            };
            product = Assembly.LoadFrom(Path.Combine(runtime, "PetroX.exe"));
            Assembly data = Assembly.LoadFrom(Path.Combine(runtime, "dataAcess.dll"));
            Assembly special = Assembly.LoadFrom(Path.Combine(runtime, "special layout.dll"));
            var assemblies = new[] { product, data, special };
            UseDefaultSettings(product, "Station_System.Properties.Settings");
            UseDefaultSettings(data, "dataAcess.Properties.Settings");
            Call("PetroXDpi", "InitializeApplication");
            Application.EnableVisualStyles();
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
            data.GetType("dataAcess.BaseForm", true).GetField("BeforeDisplayLoad", Static).SetValue(null,
                new Action<Form>(form => { throw new InvalidOperationException("Reference harness dispatched OnLoad: " + form.Name); }));
            var display = ProductType("PetroXDisplay");
            displayDefaults = Call("DisplayPreferences", "CreateDefaults");
            display.GetField("current", Static).SetValue(null, displayDefaults);
            int dpi = (int)ProductType("PetroXDpi").GetProperty("SystemDpi", Static).GetValue(null, null);
            Screen primary = Screen.PrimaryScreen;
            viewport = primary.WorkingArea.Size;
            var snapshots = new List<object>();
            var exclusions = new List<object>();
            int designed = 0, programmatic = 0, hosted = 0;
            foreach (Type type in assemblies.SelectMany(assembly => assembly.GetTypes())
                .Where(type => typeof(Form).IsAssignableFrom(type) && !type.IsAbstract && type.FullName != "dataAcess.BaseForm")
                .OrderBy(type => type.FullName, StringComparer.Ordinal))
            {
                object original = null, displayed = null;
                bool layoutConstructor = LayoutConstructors.Contains(type.FullName);
                try
                {
                    using (Form form = Construct(type))
                        original = CaptureControl(form);
                    if (layoutConstructor) programmatic++;
                    else designed++;
                }
                catch (Exception error)
                {
                    exclusions.Add(new { Type = type.FullName, Stage = "Original", Reason = error.GetBaseException().Message });
                }
                if (original != null && Hosted.Contains(type.Name))
                {
                    try
                    {
                        using (Form form = Construct(type))
                            displayed = CaptureHosted(form, bitmaps && BitmapSamples.Contains(type.Name) ? output : null);
                        hosted++;
                    }
                    catch (Exception error)
                    {
                        exclusions.Add(new { Type = type.FullName, Stage = "Hosted", Reason = error.GetBaseException().Message });
                    }
                }
                if (original != null) snapshots.Add(new { Type = type.FullName,
                    OriginalSource = layoutConstructor ? "Layout constructor" : "InitializeComponent only",
                    Original = original, Hosted = displayed });
            }

            int? configuredTextScale = ReadTextScale();
            var reference = new
            {
                SchemaVersion = 2,
                CapturedUtc = DateTime.UtcNow,
                WindowsCulture = windowsCulture.Name,
                WindowsCalendar = windowsCulture.DateTimeFormat.Calendar.GetType().Name,
                HarnessCulture = CultureInfo.CurrentCulture.Name,
                HarnessCalendar = CultureInfo.CurrentCulture.DateTimeFormat.Calendar.GetType().Name,
                CalendarOverride = gregorian,
                Scope = "Designer controls, audited layout constructors, and selected empty hosted pages with built-in appearance defaults. Production startup, stored preferences, business constructors, and database records are outside this capture.",
                WpfScope = "Visual trees of instantiated WPF hosts. Some forms use WPF headings only. WPF views and grid columns generated exclusively by business data loading are outside this capture.",
                HostedViewport = SizeData(viewport),
                HostedViewportSource = "Primary screen working area used as a synthetic host. The production shell and signed-in tab were excluded.",
                SystemDpi = dpi,
                DisplayScalePercent = Math.Round(dpi * 100d / 96, 2),
                TextScalePercent = configuredTextScale ?? 100,
                TextScaleRegistryValuePresent = configuredTextScale.HasValue,
                WindowsFonts = new { Caption = FontData(SystemFonts.CaptionFont), Menu = FontData(SystemFonts.MenuFont), MessageBox = FontData(SystemFonts.MessageBoxFont), Status = FontData(SystemFonts.StatusFont) },
                Screens = Screen.AllScreens.Select(screen => new { screen.DeviceName, screen.Primary, Bounds = RectData(screen.Bounds), WorkArea = RectData(screen.WorkingArea) }).ToArray(),
                Binaries = assemblies.Select(assembly => new { File = Path.GetFileName(assembly.Location), Sha256 = Sha256(assembly.Location) }).ToArray(),
                DesignerCount = designed,
                LayoutConstructorCount = programmatic,
                HostedCount = hosted,
                Forms = snapshots,
                Exclusions = exclusions
            };
            var serializer = new JavaScriptSerializer { MaxJsonLength = int.MaxValue, RecursionLimit = 256 };
            string temporary = Path.Combine(output, "reference-writing.json");
            File.WriteAllText(temporary, serializer.Serialize(reference));
            File.Move(temporary, report);
            Console.WriteLine("Designer={0} LayoutConstructors={1} Hosted={2} Exclusions={3} Report={4}",
                designed, programmatic, hosted, exclusions.Count, report);
            return designed == 0 ? 1 : 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error);
            return 1;
        }
    }

    private static Type ProductType(string name)
    {
        return product.GetType("Station_System." + name, true);
    }

    private static object Call(string type, string method, params object[] args)
    {
        return ProductType(type).GetMethods(Static).Single(item => item.Name == method &&
            item.GetParameters().Length == args.Length).Invoke(null, args);
    }

    private static void UseDefaultSettings(Assembly assembly, string typeName)
    {
        var settings = (ApplicationSettingsBase)assembly.GetType(typeName, true)
            .GetProperty("Default", Static).GetValue(null, null);
        var provider = new DefaultSettingsProvider();
        provider.Initialize("ReferenceDefaults", null);
        settings.Providers.Clear();
        settings.Providers.Add(provider);
        foreach (SettingsProperty property in settings.Properties) property.Provider = provider;
    }

    private sealed class DefaultSettingsProvider : SettingsProvider
    {
        public override string ApplicationName { get; set; }

        public override SettingsPropertyValueCollection GetPropertyValues(SettingsContext context, SettingsPropertyCollection properties)
        {
            var values = new SettingsPropertyValueCollection();
            foreach (SettingsProperty property in properties) values.Add(new SettingsPropertyValue(property));
            return values;
        }

        public override void SetPropertyValues(SettingsContext context, SettingsPropertyValueCollection values)
        {
            throw new InvalidOperationException("A display reference cannot write application settings.");
        }
    }

    private static Form Construct(Type type)
    {
        if (LayoutConstructors.Contains(type.FullName)) return (Form)Activator.CreateInstance(type);
        MethodInfo initialize = type.GetMethod("InitializeComponent", Instance | BindingFlags.DeclaredOnly, null, Type.EmptyTypes, null);
        if (initialize == null) throw new NotSupportedException("Programmatic form has no audited standalone layout initializer.");
        Type baseType = type.BaseType;
        if (baseType != typeof(Form) && baseType.FullName != "dataAcess.BaseForm")
            throw new NotSupportedException("The base constructor has not been audited for a geometry-only capture.");
        var form = (Form)FormatterServices.GetUninitializedObject(type);
        var constructor = baseType.GetConstructor(Instance, null, Type.EmptyTypes, null);
        var initializeBase = new DynamicMethod("InitializeBase", typeof(void), new[] { typeof(object) }, type, true);
        ILGenerator il = initializeBase.GetILGenerator();
        il.Emit(OpCodes.Ldarg_0);
        il.Emit(OpCodes.Castclass, baseType);
        il.Emit(OpCodes.Call, constructor);
        il.Emit(OpCodes.Ret);
        ((Action<object>)initializeBase.CreateDelegate(typeof(Action<object>)))(form);
        try
        {
            initialize.Invoke(form, null);
            return form;
        }
        catch
        {
            form.Dispose();
            throw;
        }
    }

    private static IEnumerable<Control> Descendants(Control root)
    {
        foreach (Control child in root.Controls)
        {
            yield return child;
            foreach (Control nested in Descendants(child)) yield return nested;
        }
    }

    private static void RemoveEvents(Component component, Type owner, params string[] names)
    {
        var list = (EventHandlerList)typeof(Component).GetProperty("Events", Instance).GetValue(component, null);
        foreach (string name in names)
        {
            FieldInfo field = owner.GetField(name, Static);
            if (field == null) continue;
            object key = field.GetValue(null);
            Delegate handler = list[key];
            if (handler != null) list.RemoveHandler(key, handler);
        }
    }

    private static object CaptureHosted(Form form, string bitmapFolder)
    {
        RemoveEvents(form, typeof(Form), "EVENT_LOAD", "EVENT_SHOWN", "EVENT_ACTIVATED", "EVENT_CLOSING",
            "EVENT_CLOSED", "EVENT_FORMCLOSING", "EVENT_FORMCLOSED");
        foreach (Control control in Descendants(form))
        {
            RemoveEvents(control, typeof(Control), "EventEnter", "EventLeave", "EventGotFocus", "EventLostFocus");
            if (control.Name != "superTabControl1") continue;
            MethodInfo changed = form.GetType().GetMethod("superTabControl1_SelectedTabChanged", Instance);
            EventInfo tabEvent = control.GetType().GetEvent("SelectedTabChanged");
            if (changed != null && tabEvent != null)
                tabEvent.RemoveEventHandler(control, Delegate.CreateDelegate(tabEvent.EventHandlerType, form, changed));
        }

        using (var host = new Form
        {
            ClientSize = viewport, ShowInTaskbar = false, Opacity = 0,
            StartPosition = FormStartPosition.Manual, Location = new Point(-30000, -30000),
            AutoScaleMode = AutoScaleMode.None
        })
        {
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.WindowState = FormWindowState.Normal;
            form.MinimumSize = Size.Empty;
            form.Dock = DockStyle.Fill;
            host.Controls.Add(form);
            host.Show();
            // Showing the WinForms Form itself would dispatch its business OnLoad.
            IntPtr handle = form.Handle;
            typeof(Control).GetMethod("SetState", Instance).Invoke(form, new object[] { 2, true });
            ShowWindow(handle, 4);
            form.WindowState = FormWindowState.Normal;
            form.Bounds = new Rectangle(Point.Empty, viewport);
            PropertyInfo pageProperty = form.GetType().GetProperty("Page", Instance);
            object page = pageProperty == null ? null : pageProperty.GetValue(form, null);
            if (page != null)
            {
                // The WPF display facade also restores saved column settings. Use its appearance stage only.
                if (form.GetType().Name == "frmIncomMaterials")
                    form.GetType().GetMethod("ApplyIncomeDisplay", Instance).Invoke(form, new[] { displayDefaults });
                else Call("RecordDisplay", "Apply", page, displayDefaults);
            }
            else Call("PetroXDisplay", "Apply", form);
            form.PerformLayout();
            Application.DoEvents();
            Call("PetroXDpi", "RefreshMetrics", form);
            form.PerformLayout();
            Call("PL.PetroXMenuLayout", "Refresh", form);
            Application.DoEvents();
            object geometry = CaptureControl(form);
            var wpfHosts = Descendants(form).OfType<ElementHost>().Where(item => item.Child is W.FrameworkElement).ToArray();
            var wpf = wpfHosts.Select(item => new { Host = item.Name, Geometry = CaptureWpf(item.Child) }).ToArray();
            string bitmap = null;
            if (bitmapFolder != null)
            {
                bitmap = form.GetType().FullName + ".png";
                string imagePath = Path.Combine(bitmapFolder, bitmap);
                var fullPage = page == null ? null : wpfHosts.Select(item => (W.FrameworkElement)item.Child)
                    .Where(item => item.ActualWidth > 0 && item.ActualHeight > 0)
                    .OrderByDescending(item => item.ActualWidth * item.ActualHeight).FirstOrDefault();
                if (fullPage != null) RenderWpf(fullPage, imagePath);
                else
                {
                    using (var image = new Bitmap(form.ClientSize.Width, form.ClientSize.Height))
                    {
                        form.DrawToBitmap(image, form.ClientRectangle);
                        image.Save(imagePath, ImageFormat.Png);
                    }
                }
            }
            return new { Geometry = geometry, Wpf = wpf, Bitmap = bitmap };
        }
    }

    private static object CaptureWpf(W.DependencyObject node)
    {
        var element = node as W.FrameworkElement;
        var control = node as WC.Control;
        var text = node as WC.TextBlock;
        var grid = node as WC.DataGrid;
        var panel = node as WC.Grid;
        var image = node as WC.Image;
        return new
        {
            Type = node.GetType().FullName,
            Name = element == null ? null : element.Name,
            Slot = element == null ? null : WpfRect(WC.Primitives.LayoutInformation.GetLayoutSlot(element)),
            Render = element == null ? null : WpfSize(element.RenderSize),
            Desired = element == null ? null : WpfSize(element.DesiredSize),
            Minimum = element == null ? null : WpfSize(new W.Size(element.MinWidth, element.MinHeight)),
            Maximum = element == null ? null : WpfSize(new W.Size(element.MaxWidth, element.MaxHeight)),
            Margin = element == null ? null : WpfThickness(element.Margin),
            Padding = control == null ? null : WpfThickness(control.Padding),
            Font = control != null ? WpfFont(control.FontFamily, control.FontSize, control.FontWeight, control.FontStyle)
                : text != null ? WpfFont(text.FontFamily, text.FontSize, text.FontWeight, text.FontStyle) : null,
            Visibility = element == null ? null : element.Visibility.ToString(),
            Flow = element == null ? null : element.FlowDirection.ToString(),
            Image = image == null || image.Source == null ? null : WpfSize(new W.Size(image.Source.Width, image.Source.Height)),
            Grid = grid == null ? null : new
            {
                ColumnHeaderHeight = Finite(grid.ColumnHeaderHeight), RowHeaderWidth = Finite(grid.RowHeaderWidth),
                RowHeight = Finite(grid.RowHeight), grid.MinRowHeight, grid.FrozenColumnCount,
                Columns = grid.Columns.Select(column => new { column.DisplayIndex, column.ActualWidth,
                    column.MinWidth, MaxWidth = Finite(column.MaxWidth), Unit = column.Width.UnitType.ToString(),
                    Width = Finite(column.Width.Value), Visibility = column.Visibility.ToString() }).ToArray()
            },
            Panel = panel == null ? null : new
            {
                Rows = panel.RowDefinitions.Select(row => new { row.ActualHeight, Mode = row.Height.GridUnitType.ToString(), row.Height.Value }).ToArray(),
                Columns = panel.ColumnDefinitions.Select(column => new { column.ActualWidth, Mode = column.Width.GridUnitType.ToString(), column.Width.Value }).ToArray()
            },
            Children = Enumerable.Range(0, WM.VisualTreeHelper.GetChildrenCount(node))
                .Select(index => CaptureWpf(WM.VisualTreeHelper.GetChild(node, index))).ToArray()
        };
    }

    private static void RenderWpf(W.FrameworkElement visual, string path)
    {
        var dpi = WM.VisualTreeHelper.GetDpi(visual);
        var bitmap = new WI.RenderTargetBitmap((int)Math.Ceiling(visual.ActualWidth * dpi.DpiScaleX),
            (int)Math.Ceiling(visual.ActualHeight * dpi.DpiScaleY), dpi.PixelsPerInchX, dpi.PixelsPerInchY, WM.PixelFormats.Pbgra32);
        bitmap.Render(visual);
        var png = new WI.PngBitmapEncoder();
        png.Frames.Add(WI.BitmapFrame.Create(bitmap));
        using (FileStream file = File.Create(path)) png.Save(file);
    }

    private static double? Finite(double value) { return double.IsNaN(value) || double.IsInfinity(value) ? (double?)null : value; }
    private static object WpfSize(W.Size size) { return new { Width = Finite(size.Width), Height = Finite(size.Height) }; }
    private static object WpfRect(W.Rect rect) { return new { X = Finite(rect.X), Y = Finite(rect.Y), Width = Finite(rect.Width), Height = Finite(rect.Height) }; }
    private static object WpfThickness(W.Thickness inset) { return new { inset.Left, inset.Top, inset.Right, inset.Bottom }; }
    private static object WpfFont(WM.FontFamily family, double size, W.FontWeight weight, W.FontStyle style)
    { return new { Family = family.Source, Size = Finite(size), Weight = weight.ToString(), Style = style.ToString() }; }

    private static object CaptureControl(Control control)
    {
        var form = control as Form;
        var grid = control as DataGridView;
        var table = control as TableLayoutPanel;
        var toolbar = control as ToolStrip;
        var picture = control as PictureBox;
        var button = control as ButtonBase;
        var split = control as SplitContainer;
        var describedProperties = new[] { "AutoSizeMode", "BorderStyle", "DropDownHeight", "DropDownWidth",
            "FlatStyle", "ImageAlign", "ItemHeight", "Multiline", "ScrollBars", "SizeMode", "SymbolSize", "TextAlign" };
        var styles = new Dictionary<string, object>();
        foreach (string name in describedProperties)
        {
            PropertyInfo property = control.GetType().GetProperty(name, BindingFlags.Public | BindingFlags.Instance);
            if (property == null || !property.CanRead || property.GetIndexParameters().Length != 0) continue;
            Type type = property.PropertyType;
            if (type.IsEnum || type == typeof(bool) || type == typeof(int) || type == typeof(float))
                styles.Add(name, Convert.ToString(property.GetValue(control, null), System.Globalization.CultureInfo.InvariantCulture));
        }
        return new
        {
            Type = control.GetType().FullName,
            control.Name,
            Bounds = RectData(control.Bounds),
            Client = RectData(control.ClientRectangle),
            Minimum = SizeData(control.MinimumSize),
            Maximum = SizeData(control.MaximumSize),
            Padding = PaddingData(control.Padding),
            Margin = PaddingData(control.Margin),
            Font = FontData(control.Font),
            BackArgb = control.BackColor.ToArgb(),
            ForeArgb = control.ForeColor.ToArgb(),
            Anchor = control.Anchor.ToString(),
            Dock = control.Dock.ToString(),
            RightToLeft = control.RightToLeft.ToString(),
            control.AutoSize,
            control.TabIndex,
            control.TabStop,
            LocallyVisible = (bool)typeof(Control).GetMethod("GetState", Instance).Invoke(control, new object[] { 2 }),
            Image = ImageData(picture == null ? button == null ? null : button.Image : picture.Image),
            BackgroundImage = ImageData(control.BackgroundImage),
            Styles = styles,
            Form = form == null ? null : new
            {
                Border = form.FormBorderStyle.ToString(),
                State = form.WindowState.ToString(),
                Start = form.StartPosition.ToString(),
                ScaleMode = form.AutoScaleMode.ToString(),
                ReferenceScale = new[] { form.AutoScaleDimensions.Width, form.AutoScaleDimensions.Height },
                form.AutoScroll
            },
            Table = table == null ? null : new
            {
                Rows = table.RowStyles.Cast<RowStyle>().Select(row => new { Mode = row.SizeType.ToString(), Value = row.Height }).ToArray(),
                Columns = table.ColumnStyles.Cast<ColumnStyle>().Select(column => new { Mode = column.SizeType.ToString(), Value = column.Width }).ToArray(),
                Children = table.Controls.Cast<Control>().Select(child => new { child.Name, Row = table.GetRow(child), Column = table.GetColumn(child),
                    RowSpan = table.GetRowSpan(child), ColumnSpan = table.GetColumnSpan(child) }).ToArray()
            },
            Split = split == null ? null : new { split.SplitterDistance, split.SplitterWidth, split.Panel1MinSize, split.Panel2MinSize, Direction = split.Orientation.ToString() },
            Toolbar = toolbar == null ? null : new { Image = SizeData(toolbar.ImageScalingSize), Items = toolbar.Items.Cast<ToolStripItem>().Select(CaptureItem).ToArray() },
            Grid = grid == null ? null : CaptureGrid(grid),
            Children = control.Controls.Cast<Control>().Select(CaptureControl).ToArray()
        };
    }

    private static object CaptureItem(ToolStripItem item)
    {
        var dropDown = item as ToolStripDropDownItem;
        return new { Type = item.GetType().FullName, item.Name, Bounds = RectData(item.Bounds), Font = FontData(item.Font),
            Padding = PaddingData(item.Padding), Margin = PaddingData(item.Margin), Image = ImageData(item.Image),
            Items = dropDown == null || !dropDown.HasDropDownItems ? null : dropDown.DropDownItems.Cast<ToolStripItem>().Select(CaptureItem).ToArray() };
    }

    private static object CaptureGrid(DataGridView grid)
    {
        return new
        {
            ColumnsMode = grid.AutoSizeColumnsMode.ToString(),
            RowsMode = grid.AutoSizeRowsMode.ToString(),
            grid.ColumnHeadersHeight,
            grid.RowHeadersWidth,
            grid.ColumnHeadersVisible,
            grid.RowHeadersVisible,
            RowTemplateHeight = grid.RowTemplate.Height,
            RowTemplateMinimumHeight = grid.RowTemplate.MinimumHeight,
            DefaultStyle = CellStyle(grid.DefaultCellStyle),
            RowStyle = CellStyle(grid.RowsDefaultCellStyle),
            AlternatingStyle = CellStyle(grid.AlternatingRowsDefaultCellStyle),
            RowHeaderStyle = CellStyle(grid.RowHeadersDefaultCellStyle),
            ColumnHeaderStyle = CellStyle(grid.ColumnHeadersDefaultCellStyle),
            Columns = grid.Columns.Cast<DataGridViewColumn>().Select(column => new
            {
                Type = column.GetType().FullName, column.Name, column.Width, column.MinimumWidth,
                column.DisplayIndex, column.FillWeight, column.Frozen, column.Visible,
                AutoSizeMode = column.AutoSizeMode.ToString(), Style = CellStyle(column.DefaultCellStyle),
                HeaderStyle = column.HeaderCell.HasStyle ? CellStyle(column.HeaderCell.Style) : null,
                Image = ImageData(column is DataGridViewImageColumn ? ((DataGridViewImageColumn)column).Image : null)
            }).ToArray(),
            Rows = grid.Rows.Cast<DataGridViewRow>().Select(row => new
            {
                row.Height, row.MinimumHeight, row.Frozen, row.Visible,
                Style = row.HasDefaultCellStyle ? CellStyle(row.DefaultCellStyle) : null,
                Cells = row.Cells.Cast<DataGridViewCell>().Where(cell => cell.HasStyle)
                    .Select(cell => new { cell.ColumnIndex, Style = CellStyle(cell.Style) }).ToArray()
            }).ToArray()
        };
    }

    private static object CellStyle(DataGridViewCellStyle style)
    {
        return new { Font = FontData(style.Font), Padding = PaddingData(style.Padding),
            Align = style.Alignment.ToString(), Wrap = style.WrapMode.ToString(),
            BackArgb = style.BackColor.ToArgb(), ForeArgb = style.ForeColor.ToArgb() };
    }

    private static object FontData(Font font)
    {
        return font == null ? null : new { font.Name, font.Size, font.SizeInPoints, font.Height, font.GdiCharSet,
            font.GdiVerticalFont, Style = font.Style.ToString(), Unit = font.Unit.ToString() };
    }

    private static object SizeData(Size size) { return new { size.Width, size.Height }; }
    private static object RectData(Rectangle rectangle) { return new { rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height }; }
    private static object PaddingData(Padding padding) { return new { padding.Left, padding.Top, padding.Right, padding.Bottom }; }
    private static object ImageData(Image image) { return image == null ? null : new { image.Width, image.Height }; }

    private static int? ReadTextScale()
    {
        using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Accessibility"))
        {
            return key == null ? null : key.GetValue("TextScaleFactor") as int?;
        }
    }

    private static string Sha256(string path)
    {
        using (var sha = SHA256.Create())
        using (FileStream file = File.OpenRead(path))
            return BitConverter.ToString(sha.ComputeHash(file)).Replace("-", "").ToLowerInvariant();
    }

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr window, int command);
}
