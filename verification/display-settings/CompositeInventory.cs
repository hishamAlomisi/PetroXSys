using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Web.Script.Serialization;
using System.Windows.Forms;

internal static class CompositeInventory
{
    private const BindingFlags all = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    private static IEnumerable<Control> Tree(Control root) { yield return root; foreach (Control child in root.Controls) foreach (Control control in Tree(child)) yield return control; }
    private static bool Input(Control control) { return control is TextBoxBase || control is ComboBox || control is DateTimePicker || control is NumericUpDown; }
    private static bool Label(Control control) { return (control is Label || control.GetType().Name == "LabelX") && !string.IsNullOrWhiteSpace(control.Text) && control.Text.IndexOf('\n') < 0; }
    [STAThread]
    private static int Main(string[] args)
    {
        string runtime = Path.GetFullPath(args[0]), output = Path.GetFullPath(args[1]); Directory.CreateDirectory(output);
        AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs eventArgs)
        { string path = Path.Combine(runtime, new AssemblyName(eventArgs.Name).Name + ".dll"); return File.Exists(path) ? Assembly.LoadFrom(path) : null; };
        Assembly product = Assembly.LoadFrom(Path.Combine(runtime, "PetroX.exe"));
        Assembly data = Assembly.LoadFrom(Path.Combine(runtime, "dataAcess.dll"));
        Type helper = typeof(DisplayRegression);
        helper.GetField("product", all).SetValue(null, product); helper.GetField("runtime", all).SetValue(null, runtime); helper.GetField("output", all).SetValue(null, output);
        Type display = product.GetType("Station_System.PetroXDisplay", true);
        Type field = product.GetType("Station_System.PetroXLabeledField", true);
        Type preferences = product.GetType("Station_System.DisplayPreferences", true);
        display.GetField("current", all).SetValue(null, preferences.GetMethod("CreateDefaults", all).Invoke(null, null));
        IDictionary registry = (IDictionary)product.GetType("Station_System.PetroXDpiDesignSizes").GetField("Sizes", all).GetValue(null);
        var stacked = new List<Dictionary<string, object>>(); var unwrapped = new List<Dictionary<string, object>>();
        foreach (DictionaryEntry entry in registry)
        {
            string name = (string)entry.Key; Type type = product.GetType(name, false) ?? data.GetType(name, false);
            Form form = (Form)helper.GetMethod("RegisteredForm", all).Invoke(null, new object[] { type });
            try
            {
                var candidates = new List<Tuple<Control, Control, Dictionary<string, object>>>();
                foreach (TableLayoutPanel table in Tree(form).OfType<TableLayoutPanel>())
                    foreach (Control label in table.Controls.Cast<Control>().Where(Label))
                    {
                        int row = table.GetRow(label), column = table.GetColumn(label), span = table.GetColumnSpan(label);
                        if (row < 0 || column < 0 || table.GetRowSpan(label) != 1 || row + 1 >= table.RowCount) continue;
                        Control below = table.GetControlFromPosition(column, row + 1);
                        if (below == null || below == label || table.GetRow(below) != row + 1 || table.GetColumn(below) != column || table.GetColumnSpan(below) != span) continue;
                        Control[] children = Tree(below).Where(Input).ToArray();
                        if (children.Length == 0) continue;
                        var record = new Dictionary<string, object> { { "form", name }, { "table", table.Name }, { "label", label.Name }, { "caption", label.Text }, { "row", row }, { "column", column }, { "span", span }, { "belowControl", below.Name }, { "directInput", Input(below) }, { "inputs", children.Select(input => input.Name).ToArray() } };
                        candidates.Add(Tuple.Create(label, below, record)); stacked.Add(record);
                    }
                display.GetMethod("Apply", all).Invoke(null, new object[] { form });
                foreach (var candidate in candidates)
                    candidate.Item3["wrapped"] = candidate.Item1.Parent != null && field.IsInstanceOfType(candidate.Item1.Parent);
                foreach (Control input in Tree(form).Where(Input))
                {
                    if ((bool)display.GetMethod("Excluded", all).Invoke(null, new object[] { input }) || input.Parent != null && field.IsInstanceOfType(input.Parent)) continue;
                    unwrapped.Add(new Dictionary<string, object> { { "form", name }, { "input", input.Name }, { "type", input.GetType().Name }, { "parent", input.Parent == null ? null : input.Parent.Name }, { "siblings", input.Parent == null ? new string[0] : input.Parent.Controls.Cast<Control>().Where(Label).Select(label => label.Name + ":" + label.Text).ToArray() } });
                }
            }
            finally { try { form.Dispose(); } catch { } }
        }
        File.WriteAllText(Path.Combine(output, "stacked-field-inventory.json"), new JavaScriptSerializer().Serialize(stacked));
        File.WriteAllText(Path.Combine(output, "unwrapped-input-inventory.json"), new JavaScriptSerializer().Serialize(unwrapped));
        Console.WriteLine("Stacked candidates=" + stacked.Count + " unwrapped=" + stacked.Count(record => !(bool)record["wrapped"]) + " remaining native inputs=" + unwrapped.Count);
        return 0;
    }
}
