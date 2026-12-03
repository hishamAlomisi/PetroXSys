using System;
using System.Windows;

namespace PetroX.AmanatPreview
{
    internal static class Program
    {
        [STAThread]
        public static void Main()
        {
            var application = new Application();
            application.Run(new PreviewWindow());
        }
    }
}
