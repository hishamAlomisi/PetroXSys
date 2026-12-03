using System;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

internal static class TabLifecycleRegression
{
    private static int passed;
    private static void Check(bool ok, string name) { if (!ok) throw new Exception(name); passed++; }
    [STAThread]
    private static int Main(string[] args)
    {
        string runtime = Path.GetFullPath(args[0]);
        AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs e) {
            string path = Path.Combine(runtime, new AssemblyName(e.Name).Name + ".dll");
            return File.Exists(path) ? Assembly.LoadFrom(path) : null;
        };
        try
        {
            Application.EnableVisualStyles();
            var type = Assembly.LoadFrom(Path.Combine(runtime, "special layout.dll")).GetType("special_layout.CustomTabControl", true);
            using (var shell = new Form { IsMdiContainer = true, ShowInTaskbar = false, Opacity = 0 })
            using (var tabs = (Control)Activator.CreateInstance(type))
            {
                shell.Controls.Add(tabs);
                shell.Show();
                var add = type.GetMethod("AddPermanentTab", new[] { typeof(string), typeof(Control) });
                var addWithoutSelecting = type.GetMethod("AddPermanentTab", new[] { typeof(string), typeof(Control), typeof(bool) });
                var remove = type.GetMethod("RemovePermanentTab");
                var permanent = type.GetProperty("PermanentTab");
                var selected = type.GetProperty("SelectedTab");
                remove.Invoke(tabs, null); Check(permanent.GetValue(tabs, null) == null, "Removal is safe without a dashboard");
                var first = new Form(); object oldTab = add.Invoke(tabs, new object[] { "الإحصائية", first });
                Check(first.Parent != null && permanent.GetValue(tabs, null) == oldTab, "Dashboard content is hosted in the permanent tab");
                Check(selected.GetValue(tabs, null) == oldTab, "Dashboard is selected when opening the main workspace");
                Check(!(bool)oldTab.GetType().GetProperty("CloseButtonVisible").GetValue(oldTab, null), "Dashboard has no tab close button");
                first.Close();
                Check(!first.IsDisposed && permanent.GetValue(tabs, null) == oldTab, "An ordinary form close cannot remove the dashboard");
                remove.Invoke(tabs, null);
                Check(first.IsDisposed, "Revoking dashboard access disposes its content");
                Check(permanent.GetValue(tabs, null) == null, "Revocation clears permanent tab identity");
                var other = new Form();
                type.GetMethod("addNewTab").Invoke(tabs, new object[] { shell, "شاشة أخرى", other });
                object otherTab = selected.GetValue(tabs, null);
                var second = new Panel();
                object newTab = addWithoutSelecting.Invoke(tabs, new object[] { "الإحصائية", second, false });
                Check(!second.IsDisposed && second.Parent != null && newTab != oldTab, "Restoring access creates fresh dashboard content");
                var collection = type.GetProperty("Tabs").GetValue(tabs, null);
                var indexer = collection.GetType().GetProperty("Item", new[] { typeof(int) });
                Check(indexer.GetValue(collection, new object[] { 0 }) == newTab, "A restored dashboard is the first tab even when other screens are open");
                Check(selected.GetValue(tabs, null) == otherTab, "Restoring access preserves the active work tab");
                remove.Invoke(tabs, null);
                Check(second.IsDisposed, "Repeated revocation releases the new content");
                Check((int)collection.GetType().GetProperty("Count").GetValue(collection, null) == 1, "Revocation preserves other open screen tabs");
                remove.Invoke(tabs, null); Check((int)collection.GetType().GetProperty("Count").GetValue(collection, null) == 1, "Repeated removal preserves other tabs");
            }
            Console.WriteLine("Passed=" + passed + " Failed=0"); return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }
}
