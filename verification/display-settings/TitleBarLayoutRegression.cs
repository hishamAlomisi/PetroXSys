using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.Serialization;
using System.Windows.Forms;

internal static class TitleBarLayoutRegression
{
    private static Assembly product;
    private static int passed;
    private const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
    private static Type ProductType(string name) { return product.GetType("Station_System." + name, true); }
    private static object Call(string type, string method, params object[] values)
    { return ProductType(type).GetMethods(flags).Single(item => item.Name == method && item.GetParameters().Length == values.Length).Invoke(null, values); }
    private static IEnumerable<Control> All(Control root)
    { foreach (Control child in root.Controls) { yield return child; foreach (Control nested in All(child)) yield return nested; } }
    private static void Check(bool value, string context)
    { if (!value) throw new InvalidOperationException(context); passed++; }
    private static bool LocalVisible(Control control)
    { return (bool)typeof(Control).GetMethod("GetState", flags).Invoke(control, new object[] { 2 }); }
    private static string Caption(Control control)
    { return new string(control.Text.Where(character => !char.IsWhiteSpace(character) && character != 'ـ').ToArray()); }
    private static Dictionary<object, Delegate[]> Handlers(Control control)
    {
        EventHandlerList list = (EventHandlerList)typeof(Component).GetProperty("Events", flags).GetValue(control, null);
        FieldInfo head = typeof(EventHandlerList).GetFields(flags).Single(field => field.Name == "head" || field.Name == "_head");
        var result = new Dictionary<object, Delegate[]>();
        for (object node = head.GetValue(list); node != null; )
        {
            FieldInfo[] fields = node.GetType().GetFields(flags);
            object key = fields.Single(field => field.Name == "key" || field.Name == "_key").GetValue(node);
            Delegate handler = (Delegate)fields.Single(field => field.Name == "handler" || field.Name == "_handler").GetValue(node);
            if (handler != null) result[key] = handler.GetInvocationList();
            node = fields.Single(field => field.Name == "next" || field.Name == "_next").GetValue(node);
        }
        return result;
    }
    private static Form Designer(string name)
    {
        Type type = ProductType("PL." + name);
        var form = (Form)FormatterServices.GetUninitializedObject(type);
        ConstructorInfo constructor = type.BaseType.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Type.EmptyTypes, null);
        var method = new DynamicMethod("TitleBarDesignerOnly", typeof(void), new[] { typeof(object) }, type, true);
        ILGenerator generator = method.GetILGenerator();
        generator.Emit(OpCodes.Ldarg_0); generator.Emit(OpCodes.Castclass, type.BaseType);
        generator.Emit(OpCodes.Call, constructor); generator.Emit(OpCodes.Ret);
        ((Action<object>)method.CreateDelegate(typeof(Action<object>)))(form);
        type.GetMethod("InitializeComponent", flags).Invoke(form, null);
        return form;
    }
    private static void Apply(Form form, float points, bool fill)
    {
        object preferences = Call("DisplayPreferences", "CreateDefaults");
        foreach (string category in new[] { "Title", "Label", "TextBox", "ComboBox", "DateTime", "Button" })
        {
            object style = preferences.GetType().GetProperty(category).GetValue(preferences, null);
            style.GetType().GetProperty("FontSize").SetValue(style, points, null);
        }
        preferences.GetType().GetProperty("ButtonFillAvailableSpace").SetValue(preferences, fill, null);
        ProductType("PetroXDisplay").GetField("current", flags).SetValue(null, preferences);
        FieldInfo revision = ProductType("PetroXDisplay").GetField("revision", flags);
        revision.SetValue(null, (int)revision.GetValue(null) + 1);
        Call("PetroXDisplay", "Apply", form);
        form.PerformLayout(); Call("PetroXDpi", "RefreshMetrics", form); Application.DoEvents();
    }
    private static void Verify(Control header, string context)
    {
        Control[] controls = header.Controls.Cast<Control>().Where(LocalVisible).ToArray();
        foreach (Control control in controls)
        {
            Check(header.ClientRectangle.Contains(control.Bounds), context + ": contained " + control.Name + " " + control.Bounds + " in " + header.ClientRectangle);
            foreach (Control other in controls.Where(other => other != control))
                Check(!control.Bounds.IntersectsWith(other.Bounds), context + ": no overlap " + control.Name + "/" + other.Name);
            if (control is ButtonBase || control.GetType().Name == "ButtonX")
            {
                Check(control.Top == 0 && control.Bottom == header.ClientSize.Height, context + ": full-height button " + control.Name);
                Check(control.Width < header.ClientSize.Width / 3, context + ": compact button " + control.Name);
                int textWidth = (int)Call("PetroXDpi", "TextWidth", control);
                PropertyInfo imageProperty = control.GetType().GetProperty("Image");
                Image image = imageProperty == null ? null : imageProperty.GetValue(control, null) as Image;
                Check(control.Width >= textWidth + (image == null ? 0 : image.Width), context + ": full button text and image fit " + control.Name);
                if (Caption(control).Contains("جديد")) Check(control.Right == header.ClientSize.Width, context + ": new pinned right");
                if (Caption(control).Contains("خروج")) Check(control.Left == 0, context + ": exit pinned left");
            }
        }
        DateTimePicker date = controls.OfType<DateTimePicker>().SingleOrDefault();
        if (date != null)
        {
            ComboBox selector = controls.OfType<ComboBox>().Single();
            Control exit = controls.Single(control => Caption(control).Contains("خروج"));
            Check(date.IsHandleCreated && date.Text.Length >= 8, context + ": native formatted date is populated");
            int minimum = (int)Call("PetroXDpi", "MinimumInputWidth", date) + date.Padding.Horizontal;
            Check(date.Width >= minimum, context + ": date text and calendar fit " + date.Width + ">=" + minimum);
            Check(date.Width == selector.Width, context + ": date and selector have equal widths");
            Check(selector.DropDownWidth == date.Width, context + ": dropdown popup matches date width");
            Check(date.Bottom == header.ClientSize.Height && selector.Bottom == date.Bottom, context + ": date fields bottom aligned");
            Check(Math.Min(date.Left, selector.Left) >= exit.Right && Math.Min(date.Left, selector.Left) - exit.Right <= 8 * (float)Call("PetroXDpi", "get_ScaleFactor"), context + ": fields next to exit");
            Check(Math.Abs(date.Right - selector.Left) <= 8 * (float)Call("PetroXDpi", "get_ScaleFactor"), context + ": fields side by side");
        }
        Rectangle[] bounds = controls.Select(control => control.Bounds).ToArray();
        object style = header.GetType().GetProperty("Style").GetValue(header, null);
        StringAlignment alignment = (StringAlignment)style.GetType().GetProperty("LineAlignment").GetValue(style, null);
        int titleWidth = (int)Call("PetroXDpi", "TextWidth", header), titleHeight = (int)Call("PetroXDpi", "LineHeight", header.Font);
        var title = new Rectangle((header.ClientSize.Width - titleWidth) / 2, alignment == StringAlignment.Near ? header.Padding.Top : (header.ClientSize.Height - titleHeight) / 2, titleWidth, titleHeight);
        foreach (Control control in controls.Where(control => !(control is ButtonBase) && control.GetType().Name != "ButtonX"))
            Check(!title.IntersectsWith(control.Bounds), context + ": title remains clear of fields " + title + "/" + control.Bounds);
        int height = header.Height;
        for (int iteration = 0; iteration < 4; iteration++)
        { header.PerformLayout(); Call("PetroXActionLayout", "Refresh", header); }
        Check(header.Height == height && controls.Select(control => control.Bounds).SequenceEqual(bounds), context + ": repeated layout remains stable");
        Console.WriteLine(context + ": " + header.Size + "; " + string.Join("; ", controls.Select(control => control.Name + "=" + control.Bounds)));
    }
    [STAThread]
    private static int Main(string[] args)
    {
        string runtime = Path.GetFullPath(args[0]), output = Path.GetFullPath(args[1]);
        Directory.CreateDirectory(output);
        AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs eventArgs)
        { string path = Path.Combine(runtime, new AssemblyName(eventArgs.Name).Name + ".dll"); return File.Exists(path) ? Assembly.LoadFrom(path) : null; };
        try
        {
            product = Assembly.LoadFrom(args.Length > 2 ? Path.GetFullPath(args[2]) : Path.Combine(runtime, "PetroX.exe"));
            Application.EnableVisualStyles();
            Assembly.LoadFrom(Path.Combine(runtime, "dataAcess.dll")).GetType("dataAcess.BaseForm", true).GetField("BeforeDisplayLoad", flags)
                .SetValue(null, new Action<Form>(delegate { throw new InvalidOperationException("Business data loading is forbidden in layout verification."); }));
            string[] primary = { "frmDailySalse2", "frmDailySalse3", "frmReturnsMaterials" };
            string[] other = { "frmImportMaterials", "frmSpecialBuies", "frm_accounts", "frm_buy_currencies", "frm_Document_inventory", "frm_MixesTies", "frm_sell_currencies", "frm_StartsAmount", "frm_categoriesConfi" };
            foreach (int dpi in new[] { 96, 192 })
            {
                ProductType("PetroXDpi").GetField("<SystemDpi>k__BackingField", flags).SetValue(null, dpi);
                foreach (string name in dpi == 96 ? primary.Concat(other) : primary)
                using (Form form = Designer(name))
                {
                    Control header = All(form).Single(control => (bool)Call("PetroXTitleBarLayout", "IsTitleBar", control));
                    Control[] original = header.Controls.Cast<Control>().ToArray();
                    var events = original.ToDictionary(control => control, Handlers);
                    foreach (Control control in All(form)) { IntPtr nativeHandle = control.Handle; }
                    foreach (float points in primary.Contains(name) ? new[] { 9f, 14f, 18f, 9f } : new[] { 9f })
                    {
                        Apply(form, points, points != 14f);
                        Control container = header.Parent;
                        container.SuspendLayout();
                        int wideHeight = 0;
                        foreach (int width in new[] { 1920, 1100, 720, 1920 })
                        {
                            form.ClientSize = new Size(width * dpi / 96, 720 * dpi / 96);
                            form.PerformLayout();
                            header.Dock = DockStyle.None; header.Width = width * dpi / 96;
                            Call("PetroXActionLayout", "Refresh", header);
                            Check(header.Width == width * dpi / 96, name + ": title bar receives the requested verification width " + header.Width + "/" + width * dpi / 96 + "; minimum=" + header.MinimumSize + "; maximum=" + header.MaximumSize);
                            string context = name + "/dpi" + dpi + "/font" + points + "/width" + width;
                            Verify(header, context);
                            if (width == 1920)
                            {
                                if (wideHeight > 0) Check(header.Height == wideHeight, context + ": title bar shrinks again after a narrow viewport");
                                wideHeight = header.Height;
                            }
                            if (primary.Contains(name) && width == 1100 && (points == 9f || points == 18f))
                            using (var bitmap = new Bitmap(header.Width, header.Height))
                            { header.DrawToBitmap(bitmap, header.ClientRectangle); bitmap.Save(Path.Combine(output, name + "-" + dpi + "-" + points + ".png")); }
                        }
                        container.ResumeLayout(false);
                        foreach (Control control in original)
                        {
                            Check(!control.IsDisposed && All(form).Contains(control), name + ": original control retained " + control.Name);
                            if (control is DateTimePicker || control is ComboBox) Check(control.Parent == header || !primary.Contains(name), name + ": original period editor remains in title bar");
                            var current = Handlers(control);
                            Check(events[control].All(entry => current.ContainsKey(entry.Key) && entry.Value.All(handler => current[entry.Key].Contains(handler))), name + ": original event delegates retained " + control.Name);
                        }
                    }
                }
            }
            File.WriteAllText(Path.Combine(output, "result.txt"), "PASS: " + passed + " checks; databaseAccess=false; assembly=" + product.Location);
            Console.WriteLine("PASS: " + passed + " title bar layout checks; databaseAccess=false");
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }
}
