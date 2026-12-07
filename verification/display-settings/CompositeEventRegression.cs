using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Web.Script.Serialization;
using System.Windows.Forms;

internal static class CompositeEventRegression
{
    private static Assembly product;
    private static string runtime, output;
    private static int passed;
    private static readonly BindingFlags all = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    private static Type ProductType(string name) { return product.GetType("Station_System." + name, true); }
    private static object Call(Type type, string name, params object[] args)
    { return type.GetMethods(all).Single(method => method.Name == name && method.GetParameters().Length == args.Length).Invoke(null, args); }
    private static void Check(bool value, string name) { if (!value) throw new Exception(name); passed++; }
    private static object Defaults() { return Call(ProductType("DisplayPreferences"), "CreateDefaults"); }
    private static IEnumerable<Control> Tree(Control root) { yield return root; foreach (Control child in root.Controls) foreach (Control node in Tree(child)) yield return node; }
    private static bool Field(Control input)
    {
        for (Control ancestor = input.Parent; ancestor != null; ancestor = ancestor.Parent)
            if (ProductType("PetroXLabeledField").IsInstanceOfType(ancestor)) return true;
        return false;
    }
    private static Dictionary<object, Delegate[]> Handlers(Control control)
    {
        EventHandlerList list = (EventHandlerList)typeof(Component).GetProperty("Events", all).GetValue(control, null);
        FieldInfo head = typeof(EventHandlerList).GetFields(all).Single(field => field.Name == "head" || field.Name == "_head");
        var result = new Dictionary<object, Delegate[]>();
        for (object node = head.GetValue(list); node != null; )
        {
            Type type = node.GetType();
            FieldInfo key = type.GetFields(all).Single(field => field.Name == "key" || field.Name == "_key");
            FieldInfo handler = type.GetFields(all).Single(field => field.Name == "handler" || field.Name == "_handler");
            FieldInfo next = type.GetFields(all).Single(field => field.Name == "next" || field.Name == "_next");
            Delegate invocation = (Delegate)handler.GetValue(node);
            if (invocation != null) result[key.GetValue(node)] = invocation.GetInvocationList();
            node = next.GetValue(node);
        }
        return result;
    }
    private static bool Retains(Dictionary<object, Delegate[]> before, Dictionary<object, Delegate[]> after)
    { return before.All(entry => after.ContainsKey(entry.Key) && entry.Value.All(handler => after[entry.Key].Contains(handler))); }
    private static void Use(object preferences)
    {
        ProductType("PetroXDisplay").GetField("current", all).SetValue(null, preferences);
        FieldInfo revision = ProductType("PetroXDisplay").GetField("revision", all);
        revision.SetValue(null, (int)revision.GetValue(null) + 1);
    }
    private sealed class Model : INotifyPropertyChanged
    {
        private string text = "bound-before";
        public string Text { get { return text; } set { text = value; if (PropertyChanged != null) PropertyChanged(this, new PropertyChangedEventArgs("Text")); } }
        public event PropertyChangedEventHandler PropertyChanged;
    }
    private static void SyntheticEvents()
    {
        using (var form = new Form { ClientSize = new Size(650, 290), ShowInTaskbar = false, Opacity = 0, RightToLeft = RightToLeft.Yes })
        using (var panel = new Panel { Dock = DockStyle.Fill, Size = new Size(650, 290), RightToLeft = RightToLeft.Yes })
        {
            var text = new TextBox { Name = "testText", Text = "before", AutoSize = false, TabIndex = 1, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            var combo = new ComboBox { Name = "testCombo", DropDownStyle = ComboBoxStyle.DropDownList, TabIndex = 2 };
            combo.Items.AddRange(new object[] { "first", "second" }); combo.SelectedIndex = 0;
            var date = new DateTimePicker { Name = "testDate", Value = new DateTime(2026, 11, 22), TabIndex = 3 };
            var numeric = new NumericUpDown { Name = "testNumeric", Value = 5, TabIndex = 4 };
            var label = new Label { Name = "testTextLabel", Text = "الاسم", AutoSize = false };
            Control[] inputs = { text, combo, date, numeric };
            Label[] labels = { label, new Label { Name = "testComboLabel", Text = "الدور" }, new Label { Name = "testDateLabel", Text = "التاريخ" }, new Label { Name = "testNumericLabel", Text = "المبلغ" } };
            int[] tabOrder = inputs.Select(input => input.TabIndex).ToArray();
            object tag = new object(); text.Tag = tag;
            for (int index = 0; index < inputs.Length; index++)
            {
                inputs[index].SetBounds(15, 12 + index * 42, 440, 30); labels[index].SetBounds(455, 12 + index * 42, 160, 30);
                panel.Controls.Add(inputs[index]); panel.Controls.Add(labels[index]);
            }
            form.Controls.Add(panel);
            int changed = 0, selection = 0, dateChanged = 0, numericChanged = 0, validating = 0, clicks = 0, keys = 0, enter = 0, leave = 0;
            text.TextChanged += delegate { changed++; }; combo.SelectedIndexChanged += delegate { selection++; };
            date.ValueChanged += delegate { dateChanged++; }; numeric.ValueChanged += delegate { numericChanged++; };
            text.Validating += delegate(object sender, CancelEventArgs args) { validating++; args.Cancel = false; };
            text.Click += delegate { clicks++; }; text.KeyDown += delegate { keys++; };
            text.Enter += delegate { enter++; }; text.Leave += delegate { leave++; };
            var model = new Model();
            var source = new BindingSource { DataSource = model };
            Binding binding = text.DataBindings.Add("Text", source, "Text", true, DataSourceUpdateMode.OnPropertyChanged);
            form.Show(); Application.DoEvents();
            BindingManagerBase manager = binding.BindingManagerBase;
            Dictionary<Control, Dictionary<object, Delegate[]>> handlers = inputs.Concat<Control>(labels).ToDictionary(control => control, Handlers);
            Call(ProductType("PetroXDisplay"), "Apply", form); Application.DoEvents();
            Check(inputs.All(Field) && labels.All(Field), "All four existing native input variants and captions are adopted by composites: " +
                string.Join(", ", inputs.Concat<Control>(labels).Select(control => control.Name + "=" + control.Parent.GetType().Name)));
            Check(inputs.Select((input, index) => input.TabIndex == tabOrder[index]).All(value => value), "Native leaf TabIndex values remain unchanged");
            Check(ReferenceEquals(text.Tag, tag), "Native Tag remains available to business event handlers");
            Check(inputs.All(input => Tree(form).Contains(input)) && labels.All(caption => Tree(form).Contains(caption)), "Original native references remain reachable");
            Check(handlers.All(entry => Retains(entry.Value, Handlers(entry.Key))), "Every preexisting event delegate remains wired after adoption");
            Check(text.DataBindings.Cast<Binding>().Contains(binding) && ReferenceEquals(binding.BindingManagerBase, manager) && ReferenceEquals(binding.DataSource, source), "Original binding and binding manager survive adoption");
            changed = selection = dateChanged = numericChanged = 0;
            text.Text = "after"; combo.SelectedIndex = 1; date.Value = date.Value.AddDays(1); numeric.Value = 7;
            Check(changed == 1 && selection == 1 && dateChanged == 1 && numericChanged == 1, "Original change events fire once on original controls");
            Check(model.Text == "after", "Native text binding still writes to the original data source");
            model.Text = "model-after"; binding.ReadValue(); Check(text.Text == "model-after", "Original binding still reads model changes");
            validating = clicks = keys = 0;
            typeof(Control).GetMethod("OnValidating", all).Invoke(text, new object[] { new CancelEventArgs() });
            typeof(Control).GetMethod("OnClick", all).Invoke(text, new object[] { EventArgs.Empty });
            typeof(Control).GetMethod("OnKeyDown", all).Invoke(text, new object[] { new KeyEventArgs(Keys.Tab) });
            Check(validating == 1 && clicks == 1 && keys == 1, "Original validating, click and Tab key handlers remain functional");
            enter = leave = 0; combo.Focus(); text.Focus(); Application.DoEvents(); validating = 0; combo.Focus(); Application.DoEvents();
            Check(enter >= 1 && leave >= 1, "Original focus Enter and Leave events remain functional");
            Check(validating == 1, "Leaving the original editor through its composite invokes validation once");
            Control[] wrappers = inputs.Select(input => input.Parent).ToArray();
            Call(ProductType("PetroXDisplay"), "Apply", form); Application.DoEvents();
            Check(inputs.Select((input, index) => ReferenceEquals(input.Parent, wrappers[index])).All(value => value), "Repeated display refresh retains the same composite and native controls");
            Check(wrappers.Select((wrapper, index) => wrapper.TabIndex == tabOrder[index]).All(value => value), "Composite TabIndex follows the original native field order");
            Control[] rows = wrappers.OrderBy(wrapper => wrapper.Top).ToArray();
            Check(rows.Take(rows.Length - 1).Select((wrapper, index) => wrapper.Bottom < rows[index + 1].Top).All(value => value), "Each composite row has a visible external gap from the next row");
            using (var fieldBitmap = new Bitmap(wrappers[0].Width, wrappers[0].Height))
            {
                wrappers[0].DrawToBitmap(fieldBitmap, new Rectangle(Point.Empty, wrappers[0].Size));
                int border = Convert.ToInt32(ProductType("DisplayPreferences").GetProperty("FieldBorderArgb").GetValue(ProductType("PetroXDisplay").GetProperty("Current", all).GetValue(null, null), null));
                Check(Enumerable.Range(1, fieldBitmap.Width - 2).All(x => fieldBitmap.GetPixel(x, 0).ToArgb() == border), "One continuous outer field frame contains its label and native input");
            }
            using (var panelBitmap = new Bitmap(panel.Width, panel.Height))
            {
                panel.DrawToBitmap(panelBitmap, new Rectangle(Point.Empty, panel.Size));
                Check(panelBitmap.GetPixel(rows[0].Left + 3, rows[0].Bottom).ToArgb() == panel.BackColor.ToArgb(), "Field row gap is painted with the parent background");
            }
            using (var bitmap = new Bitmap(form.Width, form.Height)) { form.DrawToBitmap(bitmap, new Rectangle(Point.Empty, form.Size)); bitmap.Save(Path.Combine(output, "composite-events.png")); }
            source.Dispose(); form.Close();
        }
    }
    private static void Registry(string selectedName = null, bool originalEventsOnly = false)
    {
        Type helper = typeof(DisplayRegression);
        helper.GetField("product", all).SetValue(null, product); helper.GetField("runtime", all).SetValue(null, runtime); helper.GetField("output", all).SetValue(null, output);
        Assembly data = Assembly.LoadFrom(Path.Combine(runtime, "dataAcess.dll"));
        IDictionary registry = (IDictionary)ProductType("PetroXDpiDesignSizes").GetField("Sizes", all).GetValue(null);
        string[] menuNames = originalEventsOnly ? File.ReadAllLines(Path.Combine(output,"active-menu-types.txt")).Select(name=>name.Substring(name.LastIndexOf('.')+1)).ToArray() : null;
        var records = new List<Dictionary<string, object>>(); int forms = 0, controls = 0, delegates = 0, bindingCount = 0, wrappers = 0;
        foreach (DictionaryEntry entry in registry)
        {
            string name = (string)entry.Key; Console.WriteLine("Events " + name);
            if (selectedName != null && name != selectedName) continue;
            if (menuNames != null && !menuNames.Contains(name.Substring(name.LastIndexOf('.')+1))) continue;
            Type type = product.GetType(name, false) ?? data.GetType(name, false);
            Form form = (Form)helper.GetMethod("RegisteredForm", all).Invoke(null, new object[] { type });
            try
            {
                Control[] original = Tree(form).ToArray();
                var before = original.ToDictionary(control => control, Handlers);
                var bindings = original.ToDictionary(control => control, control => control.DataBindings.Cast<Binding>().ToArray());
                Control nestedNumeric = name == "Station_System.PL.frm_TanksSetup" ? original.Single(control => control.Name == "numAvailable") : null;
                Control nestedAction = name == "Station_System.PL.frm_TanksSetup" ? original.Single(control => control.Name == "btnFetchStock") : null;
                Control nestedHost = nestedNumeric == null ? null : nestedNumeric.Parent;
                Control actionHost = nestedAction == null ? null : nestedAction.Parent;
                Control[] associated = original.Where(control => (bool)Call(ProductType("PetroXCompactFields"), "IsAssociatedLabel", control)).ToArray();
                Call(ProductType("PetroXDisplay"), "Apply", form);
                Control[] final = Tree(form).ToArray();
                Check(original.All(control => final.Contains(control) && !control.IsDisposed), name + ": every original control remains reachable");
                Check(before.All(pair => Retains(pair.Value, Handlers(pair.Key))), name + ": every original control event delegate survives migration");
                Check(bindings.All(pair => pair.Value.All(binding => pair.Key.DataBindings.Cast<Binding>().Contains(binding))), name + ": original DataBinding objects survive migration");
                if (originalEventsOnly)
                    Check(!final.Where(control=>control is Label || control.GetType().Name=="LabelX").Any(control=>control.Text=="cmbTime" || control.Text=="cmbShowType"),name+": programming identifiers are never substituted for original Arabic captions");
                if (!originalEventsOnly)
                {
                    Check(associated.All(Field), name + ": every previously associated caption is hosted by a reusable field");
                    Control[] remaining = final.Where(control => (bool)Call(ProductType("PetroXCompactFields"), "IsAssociatedLabel", control) && !Field(control)).ToArray();
                    Check(remaining.Length == 0, name + ": no associated caption remains outside a reusable field: " + string.Join(",", remaining.Select(control => control.Name)));
                }
                if (nestedNumeric != null && !originalEventsOnly)
                {
                    Check(Field(nestedNumeric), "Real TanksSetup available quantity uses a reusable field ancestor");
                    Check(ReferenceEquals(nestedNumeric.Parent, nestedHost) && ReferenceEquals(nestedAction.Parent, actionHost) && ReferenceEquals(nestedHost, actionHost),
                        "Real TanksSetup native available numeric, stock action and editor host retain exact references and original parent relationships");
                    Check(Retains(before[nestedAction], Handlers(nestedAction)), "Real TanksSetup stock action retains all original click delegates without invoking database work");
                    // The real form overrides OnShown to start database work.
                    // After compatibility assertions, render its existing content
                    // in an ordinary QA shell that has no business lifecycle.
                    using (var preview = new Form { Text = form.Text, ClientSize = form.ClientSize, RightToLeft = form.RightToLeft, RightToLeftLayout = form.RightToLeftLayout, ShowInTaskbar = false, Opacity = 0, BackColor = form.BackColor })
                    {
                        foreach (Control root in form.Controls.Cast<Control>().ToArray()) preview.Controls.Add(root);
                        preview.Show(); Application.DoEvents(); preview.PerformLayout(); Application.DoEvents();
                        nestedAction.Visible = true; nestedAction.Enabled = true; nestedNumeric.Enabled = true;
                        nestedHost.PerformLayout(); preview.PerformLayout(); Application.DoEvents();
                        Console.WriteLine("Tanks QA host=" + nestedHost.Bounds + " numeric=" + nestedNumeric.Bounds + " action=" + nestedAction.Bounds + " actionVisible=" + nestedAction.Visible + " actionText=" + nestedAction.Text);
                        using (var buttonBitmap = new Bitmap(nestedAction.Width, nestedAction.Height)) { nestedAction.DrawToBitmap(buttonBitmap, new Rectangle(Point.Empty, nestedAction.Size)); buttonBitmap.Save(Path.Combine(output, "tanks-stock-action.png")); }
                        using (var bitmap = new Bitmap(preview.Width, preview.Height)) { preview.DrawToBitmap(bitmap, new Rectangle(Point.Empty, preview.Size)); bitmap.Save(Path.Combine(output, "composite-tanks-setup.png")); }
                        Control quantityField = nestedHost.Parent;
                        using (var bitmap = new Bitmap(quantityField.Width, quantityField.Height)) { quantityField.DrawToBitmap(bitmap, new Rectangle(Point.Empty, quantityField.Size)); bitmap.Save(Path.Combine(output, "composite-tanks-available-field.png")); }
                        preview.Close();
                    }
                }
                int formWrappers = final.Count(control => ProductType("PetroXLabeledField").IsInstanceOfType(control));
                int formDelegates = before.Values.SelectMany(value => value.Values).Sum(value => value.Length);
                int formBindings = bindings.Values.Sum(value => value.Length);
                records.Add(new Dictionary<string, object> { { "form", name }, { "originalControls", original.Length }, { "originalDelegates", formDelegates }, { "dataBindings", formBindings }, { "associatedCaptions", associated.Length }, { "composites", formWrappers }, { "passed", true } });
                forms++; controls += original.Length; delegates += formDelegates; bindingCount += formBindings; wrappers += formWrappers;
            }
            finally
            {
                // Constructor bypass deliberately omits database/runtime state.
                // Existing disposal may assume that state; keep the audit result
                // without invoking any database initialization to satisfy it.
                try { form.Dispose(); }
                catch (Exception error) { Console.WriteLine("Constructor-bypass dispose note: " + error.Message); }
            }
        }
        int expected = menuNames == null ? (selectedName == null ? 107 : 1) : registry.Keys.Cast<string>().Count(name=>menuNames.Contains(name.Substring(name.LastIndexOf('.')+1)));
        Check(forms == expected, "Selected registered designer forms audited without invoking database loading events");
        File.WriteAllText(Path.Combine(output, "composite-events-registry.json"), new JavaScriptSerializer().Serialize(new Dictionary<string, object> { { "passed", true }, { "forms", forms }, { "originalControls", controls }, { "originalDelegates", delegates }, { "dataBindings", bindingCount }, { "composites", wrappers }, { "databaseAccess", false }, { "records", records } }));
    }
    private static void NestedHostEvents()
    {
        object preferences = Defaults();
        object style = preferences.GetType().GetProperty("TextBox").GetValue(preferences, null);
        style.GetType().GetProperty("PaddingTop").SetValue(style, 5, null);
        style.GetType().GetProperty("PaddingBottom").SetValue(style, 7, null);
        style.GetType().GetProperty("PaddingLeft").SetValue(style, 9, null);
        style.GetType().GetProperty("PaddingRight").SetValue(style, 11, null);
        Use(preferences);
        using (var form = new Form { ClientSize = new Size(540, 150), ShowInTaskbar = false, Opacity = 0 })
        using (var table = new TableLayoutPanel { Name = "outer", Dock = DockStyle.Top, Height = 100, ColumnCount = 1, RowCount = 2, RightToLeft = RightToLeft.Yes })
        using (var host = new TableLayoutPanel { Name = "numericActionHost", Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, RightToLeft = RightToLeft.Yes })
        {
            var label = new Label { Name = "quantityLabel", Text = "الكمية المتوفرة (لتر)", Dock = DockStyle.Fill };
            var numeric = new NumericUpDown { Name = "nestedNumeric", Value = 4, Dock = DockStyle.Fill };
            var action = new Button { Name = "fetchButton", Text = "جلب", Dock = DockStyle.Fill };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); table.RowStyles.Add(new RowStyle(SizeType.Absolute, 30)); table.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            host.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); host.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60));
            host.Controls.Add(numeric, 0, 0); host.Controls.Add(action, 1, 0); table.Controls.Add(label, 0, 0); table.Controls.Add(host, 0, 1); form.Controls.Add(table);
            int values = 0, clicks = 0; numeric.ValueChanged += delegate { values++; }; action.Click += delegate { clicks++; };
            var originalEvents = new Control[] { label, numeric, action, host }.ToDictionary(control => control, Handlers);
            form.Show(); Application.DoEvents(); Call(ProductType("PetroXDisplay"), "Apply", form); Application.DoEvents();
            Check(Field(label) && Field(numeric), "Stacked caption with numeric/action host uses a reusable field");
            Check(ReferenceEquals(numeric.Parent, host) && ReferenceEquals(action.Parent, host), "Nested native numeric and action keep their original editor-host parent");
            Check(originalEvents.All(entry => Retains(entry.Value, Handlers(entry.Key))), "Nested numeric/action host preserves every original event delegate");
            values = clicks = 0; numeric.Value = 13; action.PerformClick();
            Check(values == 1 && clicks == 1, "Nested native value and action click events still fire once");
            Check(numeric.ClientSize == numeric.Size, "Composite-ancestor numeric padding is reserved by its host without a second native inset");
            using (var bitmap = new Bitmap(form.Width, form.Height)) { form.DrawToBitmap(bitmap, new Rectangle(Point.Empty, form.Size)); bitmap.Save(Path.Combine(output, "composite-nested-host.png")); }
            form.Close();
        }
        Use(Defaults());
    }
    private static void EditableComboFocus()
    {
        Assembly dotNetBar = Assembly.LoadFrom(Path.Combine(runtime, "DevComponents.DotNetBar2.dll"));
        using (var form = new Form { ClientSize = new Size(530, 120), ShowInTaskbar = false, Opacity = 0 })
        using (var panel = new Panel { Dock = DockStyle.Fill, Size = new Size(530, 120), RightToLeft = RightToLeft.Yes })
        {
            var combo = (ComboBox)Activator.CreateInstance(dotNetBar.GetType("DevComponents.DotNetBar.Controls.ComboBoxEx", true));
            combo.Name = "editableCombo"; combo.SetBounds(12, 12, 370, 28); combo.DropDownStyle = ComboBoxStyle.DropDown;
            var label = new Label { Name = "editableCaption", Text = "الحساب", Bounds = new Rectangle(382, 12, 120, 28) };
            panel.Controls.Add(combo); panel.Controls.Add(label); form.Controls.Add(panel);
            form.Show(); Application.DoEvents(); Call(ProductType("PetroXDisplay"), "Apply", form); Application.DoEvents();
            combo.Text = ""; combo.Focus(); Application.DoEvents();
            combo.BackColor = Color.LightSkyBlue; Application.DoEvents();
            Check(Field(combo) && combo.Focused, "Migrated editable DotNetBar combo remains focusable");
            using (var bitmap = new Bitmap(combo.Width, combo.Height))
            {
                combo.DrawToBitmap(bitmap, new Rectangle(Point.Empty, combo.Size));
                Check(bitmap.GetPixel(combo.Width / 2, combo.Height / 2).ToArgb() == combo.BackColor.ToArgb(),
                    "Editable composite combo keeps one input/focus background instead of an inset white edit box");
                bitmap.Save(Path.Combine(output, "composite-editable-combo-focus.png"));
            }
            form.Close();
        }
    }
    [STAThread]
    private static int Main(string[] args)
    {
        try
        {
            runtime = Path.GetFullPath(args[0]); output = Path.GetFullPath(args[1]); Directory.CreateDirectory(output);
            AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs eventArgs)
            { string path = Path.Combine(runtime, new AssemblyName(eventArgs.Name).Name + ".dll"); return File.Exists(path) ? Assembly.LoadFrom(path) : null; };
            product = Assembly.LoadFrom(Path.Combine(runtime, "PetroX.exe"));
            Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false);
            Call(ProductType("PetroXDpi"), "InitializeApplication"); Use(Defaults());
            if (args.Length > 2 && args[2] == "registry-only") Registry(null,true);
            else if (args.Length > 2 && args[2] == "tanks-preview") Registry("Station_System.PL.frm_TanksSetup");
            else { SyntheticEvents(); NestedHostEvents(); EditableComboFocus(); Registry(); }
            File.WriteAllText(Path.Combine(output, "composite-events-results.txt"), "Passed=" + passed + " Failed=0");
            Console.WriteLine("Passed=" + passed + " Failed=0"); return 0;
        }
        catch (Exception error) { Console.WriteLine(error); File.WriteAllText(Path.Combine(output, "failure.txt"), error.ToString()); return 1; }
    }
}
