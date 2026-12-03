using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows.Threading;
using Wpf = System.Windows;
using WpfControls = System.Windows.Controls;
using WpfPrimitives = System.Windows.Controls.Primitives;
using Input = System.Windows.Input;
using Media = System.Windows.Media;

internal static partial class DateSelectionRegression
{
    private const BindingFlags Members = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
    private static int passed, failed;

    private static void Check(bool result, string message)
    {
        if (result) passed++;
        else { failed++; Console.Error.WriteLine(message); }
    }

    private static void Pump(Wpf.FrameworkElement target)
    {
        target.UpdateLayout();
        Dispatcher.CurrentDispatcher.Invoke(DispatcherPriority.ApplicationIdle, new Action(delegate { }));
    }

    private static IEnumerable<T> Visuals<T>(Wpf.DependencyObject parent) where T : Wpf.DependencyObject
    {
        int count = Media.VisualTreeHelper.GetChildrenCount(parent);
        for (int i = 0; i < count; i++)
        {
            Wpf.DependencyObject child = Media.VisualTreeHelper.GetChild(parent, i);
            T match = child as T;
            if (match != null) yield return match;
            foreach (T descendant in Visuals<T>(child)) yield return descendant;
        }
    }

    private static void Key(Wpf.FrameworkElement element, Input.Key key)
    {
        var source = Wpf.PresentationSource.FromVisual(element);
        if (source == null) throw new InvalidOperationException("Cannot exercise an unloaded date input.");
        var args = new Input.KeyEventArgs(Input.Keyboard.PrimaryDevice, source, Environment.TickCount, key)
            { RoutedEvent = Input.Keyboard.PreviewKeyDownEvent };
        element.RaiseEvent(args);
        Pump(element);
    }

    private static void GoToNextMonth(WpfControls.Calendar calendar)
    {
        var next = Visuals<WpfControls.Button>(calendar).Single(button => button.Name == "PART_NextButton");
        next.RaiseEvent(new Wpf.RoutedEventArgs(WpfPrimitives.ButtonBase.ClickEvent, next));
        Pump(calendar);
    }

    private static void PickDay(WpfControls.Calendar calendar, DateTime target)
    {
        var day = Visuals<WpfPrimitives.CalendarDayButton>(calendar)
            .Single(button => button.DataContext is DateTime && ((DateTime)button.DataContext).Date == target);
        var down = new Input.MouseButtonEventArgs(Input.Mouse.PrimaryDevice, Environment.TickCount, Input.MouseButton.Left)
            { RoutedEvent = Input.Mouse.MouseDownEvent, Source = day };
        day.RaiseEvent(down);
        var up = new Input.MouseButtonEventArgs(Input.Mouse.PrimaryDevice, Environment.TickCount, Input.MouseButton.Left)
            { RoutedEvent = Input.Mouse.MouseUpEvent, Source = day };
        day.RaiseEvent(up);
        Pump(calendar);
    }

    private static void WpfSelection(Assembly data, string culture, bool dayFirst)
    {
        Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo(culture);
        Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo(culture);
        Type selectorType = data.GetType("dataAcess.Presentation.DateSelector", true);
        var selector = (WpfControls.Control)Activator.CreateInstance(selectorType);
        PropertyInfo value = selectorType.GetProperty("Value");
        selectorType.GetProperty("DayFirst").SetValue(selector, dayFirst, null);
        string format = dayFirst ? "dd/MM/yyyy" : "yyyy/MM/dd";
        DateTime before = new DateTime(2026, 12, 29), first = new DateTime(2027, 1, 1);
        value.SetValue(selector, before, null);
        int changes = 0;
        selectorType.GetEvent("ValueChanged").AddEventHandler(selector, new EventHandler(delegate { changes++; }));

        var container = new WpfControls.Grid { Margin = new Wpf.Thickness(8) };
        container.Resources.MergedDictionaries.Add((Wpf.ResourceDictionary)Wpf.Application.LoadComponent(
            new Uri("/dataAcess;component/dataAcess/Presentation/RecordStyles.xaml", UriKind.Relative)));
        selector.Width = 180;
        selector.Height = 34;
        container.Children.Add(selector);
        var owner = new Wpf.Window { Width = 300, Height = 180, Content = container, ShowInTaskbar = false, ShowActivated = false,
            WindowStartupLocation = Wpf.WindowStartupLocation.Manual, Left = -10000, Top = -10000, Opacity = 0,
            Language = System.Windows.Markup.XmlLanguage.GetLanguage(culture),
            FlowDirection = culture == "ar-SA" ? Wpf.FlowDirection.RightToLeft : Wpf.FlowDirection.LeftToRight };
        string context = "WPF " + culture + " " + format;
        try
        {
            owner.Show();
            Pump(container);
            selector.ApplyTemplate();
            var editor = (WpfControls.TextBox)selector.Template.FindName("DateText", selector);
            var popup = (WpfPrimitives.Popup)selector.Template.FindName("Popup", selector);
            var calendar = (WpfControls.Calendar)selector.Template.FindName("Calendar", selector);
            Key(editor, Input.Key.F4);
            Check(popup.IsOpen && calendar.DisplayDate.Date == before && calendar.SelectedDate == before,
                context + ": F4 opens on the committed Gregorian date");
            PickDay(calendar, first);
            Check(!popup.IsOpen && (DateTime)value.GetValue(selector, null) == first &&
                editor.Text == first.ToString(format, CultureInfo.InvariantCulture) && changes == 1,
                context + ": choosing the adjacent January day commits precisely January 1 once (value "
                + ((DateTime)value.GetValue(selector, null)).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ", text " + editor.Text +
                ", changes " + changes + ", popup " + popup.IsOpen + ")");

            if (popup.IsOpen) Key(calendar, Input.Key.Escape);
            value.SetValue(selector, first, null);
            int baseline = changes;
            Key(editor, Input.Key.F4);
            GoToNextMonth(calendar);
            Check(calendar.DisplayDate.Year == 2027 && calendar.DisplayDate.Month == 2 &&
                (DateTime)value.GetValue(selector, null) == first,
                context + ": next-month navigation does not commit a date");
            Key(calendar, Input.Key.Escape);
            Check(!popup.IsOpen && (DateTime)value.GetValue(selector, null) == first && changes == baseline,
                context + ": Escape cancels calendar navigation without changing the committed value");

            Key(editor, Input.Key.F4);
            GoToNextMonth(calendar);
            PickDay(calendar, new DateTime(2027, 2, 15));
            var february = new DateTime(2027, 2, 15);
            Check(!popup.IsOpen && (DateTime)value.GetValue(selector, null) == february && changes == baseline + 1,
                context + ": day clicked after navigating to February remains February 15");

            if (popup.IsOpen) Key(calendar, Input.Key.Escape);
            value.SetValue(selector, february, null);
            baseline = changes;
            editor.Text = dayFirst ? "٢٩/٠٢/٢٠٢٨" : "٢٠٢٨/٠٢/٢٩";
            Key(editor, Input.Key.F4);
            DateTime leap = new DateTime(2028, 2, 29);
            Check(popup.IsOpen && calendar.DisplayDate.Date == leap && calendar.SelectedDate == leap &&
                (DateTime)value.GetValue(selector, null) == leap && changes == baseline + 1,
                context + ": F4 commits a typed Arabic-digit leap day before opening the matching month (value "
                + ((DateTime)value.GetValue(selector, null)).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ", popup month "
                + calendar.DisplayDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ")");
            if (popup.IsOpen) Key(calendar, Input.Key.Escape);
            value.SetValue(selector, leap, null);
            baseline = changes;
            editor.Text = dayFirst ? "٣١/٠٢/٢٠٢٨" : "٢٠٢٨/٠٢/٣١";
            Key(editor, Input.Key.Enter);
            Check((DateTime)value.GetValue(selector, null) == leap && changes == baseline,
                context + ": Enter does not commit an invalid typed day");
            Key(editor, Input.Key.Escape);
            Check(editor.Text == leap.ToString(format, CultureInfo.InvariantCulture),
                context + ": Escape restores the last valid invariant text");
            Key(editor, Input.Key.F4);
            Key(calendar, Input.Key.Enter);
            Check(!popup.IsOpen && (DateTime)value.GetValue(selector, null) == leap && changes == baseline,
                context + ": confirming the current day does not raise a duplicate ValueChanged");
        }
        finally { owner.Close(); }
    }

    [STAThread]
    private static int Main(string[] args)
    {
        string runtime = Path.GetFullPath(args[0]), output = Path.GetFullPath(args[1]);
        Directory.CreateDirectory(output);
        AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs e)
        {
            string path = Path.Combine(runtime, new AssemblyName(e.Name).Name + ".dll");
            return File.Exists(path) ? Assembly.LoadFrom(path) : null;
        };
        try
        {
            Assembly data = Assembly.LoadFrom(Path.Combine(runtime, "dataAcess.dll"));
            foreach (string culture in new[] { "en-US", "ar-SA" })
                foreach (bool dayFirst in new[] { false, true }) WpfSelection(data, culture, dayFirst);
            if (!args.Contains("--wpf-only")) NativeSelection(data, Assembly.LoadFrom(Path.Combine(runtime, "PetroX.exe")));
        }
        catch (Exception error) { failed++; Console.Error.WriteLine(error); }
        string summary = "Passed=" + passed + " Failed=" + failed + " DatabaseAccess=false";
        File.WriteAllText(Path.Combine(output, "date-selection-results.txt"), summary);
        Console.WriteLine(summary);
        return failed == 0 ? 0 : 1;
    }

}
