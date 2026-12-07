using System;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Threading;

namespace dataAcess.Presentation
{
    public sealed class RecordStyleResources : ResourceDictionary
    {
        private static readonly ConditionalWeakTable<Dispatcher, ResourceDictionary> dictionaries =
            new ConditionalWeakTable<Dispatcher, ResourceDictionary>();

        public RecordStyleResources()
        {
            InputFocus.Install();
            // Each view owns its resource scope. The base styles and templates can be
            // reused by all views on the same WPF dispatcher.
            MergedDictionaries.Add(dictionaries.GetValue(Dispatcher.CurrentDispatcher, _ =>
            {
                using var timing = FormOpeningTiming.Measure("RecordStyles load");
                return (ResourceDictionary)Application.LoadComponent(
                    new Uri("/dataAcess;component/dataAcess/Presentation/RecordStyles.xaml", UriKind.Relative));
            }));
        }
    }
}
